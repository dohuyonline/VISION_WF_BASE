#include "model_finder_cuda.h"
#include <cuda_runtime.h>
#include <algorithm>
#include <climits>
#include <cmath>
#include <cstddef>
#include <cstdint>
#include <cstdio>
#include <cstring>
#include <memory>
#include <mutex>
#include <new>

namespace
{
    constexpr double ScoreMargin = 1e-9;
    constexpr double RemainingFeatureMaximum = 1.000001;
    constexpr double MinimumPosition = static_cast<double>(INT_MIN) + 2.0;
    constexpr double MaximumPosition = static_cast<double>(INT_MAX) - 2.0;
    // 수치 상태 뒤의 여유 공간으로 double 점수 배열의 정렬을 유지합니다.
    constexpr std::size_t ResultHeaderBytes = sizeof(double);
    constexpr std::size_t MaximumResultBytes = ResultHeaderBytes
        + MF_CUDA_MAX_POSITIONS * (sizeof(double) + sizeof(int));
    static_assert(sizeof(int) <= ResultHeaderBytes, "Candidate result header must contain numeric status.");

    struct Feature
    {
        double x, y, gx, gy;
    };
    static_assert(sizeof(Feature) == sizeof(double) * 4, "Feature ABI layout must be four doubles.");
    static_assert(sizeof(int2) == sizeof(int) * 2, "Position ABI layout must be two ints.");

    __device__ __forceinline__ double ClampScore(double value)
    {
        return fmax(0.0, fmin(1.0, value));
    }

    __device__ __forceinline__ bool SafePosition(double value)
    {
        return isfinite(value) && value >= MinimumPosition && value <= MaximumPosition;
    }

    // 후보 하나를 스레드 하나가 맡고 특징은 CPU와 같은 순서로 누적합니다.
    // CUDA의 빠른 수학 옵션과 곱셈 덧셈 융합은 빌드 설정에서 사용하지 않습니다.
    __global__ void ScoreCandidates(
        const float* gradientX, const float* gradientY, int width, int height, int offsetX, int offsetY,
        const Feature* features, int featureCount, const int2* positions, int positionCount,
        int proposalCount, double proposalCutoff, double fullCutoff, double retainedCutoff,
        double* scores, int* statuses, int* invalidNumericInput)
    {
        const int candidate = static_cast<int>(blockIdx.x * blockDim.x + threadIdx.x);
        if (candidate >= positionCount) return;
        scores[candidate] = -1.0;
        statuses[candidate] = MF_CUDA_ELIGIBLE;
        const int2 center = positions[candidate];
        const double proposalThreshold = proposalCutoff * proposalCount;
        const double fullThreshold = fullCutoff * featureCount;
        const bool hasRetainedCutoff = retainedCutoff >= 0.0;
        const double retainedThreshold = retainedCutoff * featureCount;
        const double proposalMargin = ScoreMargin * proposalCount;
        const double fullMargin = ScoreMargin * featureCount;
        double sum = 0.0;

        for (int i = 0; i < featureCount; ++i)
        {
            const Feature feature = features[i];
            const double positionX = static_cast<double>(center.x) + feature.x;
            const double positionY = static_cast<double>(center.y) + feature.y;
            if (!SafePosition(positionX) || !SafePosition(positionY))
            {
                atomicExch(invalidNumericInput, 1);
                return;
            }
            // 정수 중심을 더한 뒤 짝수 쪽 반올림을 하여 Math.Round와 순서를 맞춥니다.
            const int pixelX = __double2int_rn(positionX);
            const int pixelY = __double2int_rn(positionY);
            double best = 0.0;
            for (int dy = -1; dy <= 1; ++dy)
            {
                const long long mapY = static_cast<long long>(pixelY) + dy - offsetY;
                if (mapY < 0 || mapY >= height) continue;
                const double yDistance = static_cast<double>(pixelY + dy) - positionY;
                const double ySquared = yDistance * yDistance;
                for (int dx = -1; dx <= 1; ++dx)
                {
                    const long long mapX = static_cast<long long>(pixelX) + dx - offsetX;
                    if (mapX < 0 || mapX >= width) continue;
                    const double xDistance = static_cast<double>(pixelX + dx) - positionX;
                    const double xSquared = xDistance * xDistance;
                    const double weight = fmax(0.0, 1.0 - 0.15 * (xSquared + ySquared));
                    const int index = static_cast<int>(mapY) * width + static_cast<int>(mapX);
                    const double xValue = feature.gx * static_cast<double>(gradientX[index]);
                    const double yValue = feature.gy * static_cast<double>(gradientY[index]);
                    const double value = (xValue + yValue) * weight;
                    if (!isfinite(value))
                    {
                        atomicExch(invalidNumericInput, 1);
                        return;
                    }
                    if (value > best) best = value;
                }
            }
            sum += best;
            if (!isfinite(sum))
            {
                atomicExch(invalidNumericInput, 1);
                return;
            }

            // 경계 근처의 후보는 GPU가 탈락시키지 않고 CPU의 최종 재채점으로 넘깁니다.
            if (i < proposalCount && proposalCutoff > 0.0)
            {
                const double possibleProposal = sum + (proposalCount - i - 1) * RemainingFeatureMaximum;
                if (possibleProposal + proposalMargin < proposalThreshold
                    || (i == proposalCount - 1 && ClampScore(sum / proposalCount) + ScoreMargin < proposalCutoff))
                {
                    statuses[candidate] = MF_CUDA_PROPOSAL_SCORE;
                    return;
                }
            }

            const int remaining = featureCount - i - 1;
            const double possibleSum = sum + remaining * RemainingFeatureMaximum;
            if (possibleSum + fullMargin < fullThreshold)
            {
                statuses[candidate] = MF_CUDA_COARSE_SCORE;
                return;
            }
            if (hasRetainedCutoff && remaining > 0 && possibleSum + fullMargin < retainedThreshold)
            {
                statuses[candidate] = MF_CUDA_CANDIDATE_SCORE_BOUND;
                return;
            }
        }

        const double score = ClampScore(sum / featureCount);
        scores[candidate] = score;
        if (score + ScoreMargin < fullCutoff) statuses[candidate] = MF_CUDA_COARSE_SCORE;
        else if (hasRetainedCutoff && score + ScoreMargin < retainedCutoff)
            statuses[candidate] = MF_CUDA_CANDIDATE_SCORE_BOUND;
    }

    struct FeatureCacheEntry
    {
        // 해시는 검색을 줄이는 용도이며 재사용 전에는 저장된 특징 전체를 다시 비교합니다.
        std::unique_ptr<double[]> hostValues;
        Feature* deviceValues = nullptr;
        std::uint64_t hash = 0, lastUsed = 0;
        int featureCount = 0;
        double minX = 0.0, maxX = 0.0, minY = 0.0, maxY = 0.0;
        bool ready = false;
    };

    struct Context
    {
        std::mutex mutex;
        int device = -1;
        cudaStream_t stream = nullptr;
        float* gradientX = nullptr;
        float* gradientY = nullptr;
        std::size_t gradientCapacity = 0;
        int width = 0, height = 0, offsetX = 0, offsetY = 0;
        // 현재 특징 포인터는 캐시 항목의 장치 메모리를 참조하며 별도로 해제하지 않습니다.
        Feature* features = nullptr;
        FeatureCacheEntry featureCache[MF_CUDA_MAX_CACHED_POSES];
        std::uint64_t featureCacheClock = 0;
        int featureCount = 0;
        double minFeatureX = 0.0, maxFeatureX = 0.0, minFeatureY = 0.0, maxFeatureY = 0.0;
        int2* positions = nullptr;
        unsigned char* deviceResults = nullptr;
        unsigned char* hostResults = nullptr;
        bool resultsPinned = false;
        std::unique_ptr<unsigned char[]> pageableResults;
        bool gradientReady = false, featuresReady = false, faulted = false;

        ~Context() noexcept
        {
            // 호출자가 진행 중인 호출과 destroy를 겹치지 않도록 보장해야 합니다.
            // 장치를 선택할 수 없는 오류에서는 다른 장치의 컨텍스트를 건드리지 않습니다.
            if (device < 0 || cudaSetDevice(device) != cudaSuccess) return;
            if (stream != nullptr) cudaStreamSynchronize(stream);
            if (gradientX != nullptr) cudaFree(gradientX);
            if (gradientY != nullptr) cudaFree(gradientY);
            for (FeatureCacheEntry& entry : featureCache)
                if (entry.deviceValues != nullptr) cudaFree(entry.deviceValues);
            if (positions != nullptr) cudaFree(positions);
            if (deviceResults != nullptr) cudaFree(deviceResults);
            if (resultsPinned && hostResults != nullptr) cudaFreeHost(hostResults);
            if (stream != nullptr) cudaStreamDestroy(stream);
        }
    };

    void ActivateFeatures(Context& context, FeatureCacheEntry& entry) noexcept
    {
        // 매우 긴 실행에서도 사용 순서 카운터가 넘쳐 잘못된 비교를 하지 않도록 초기화합니다.
        if (++context.featureCacheClock == 0)
        {
            for (FeatureCacheEntry& cached : context.featureCache) cached.lastUsed = 0;
            context.featureCacheClock = 1;
        }
        entry.lastUsed = context.featureCacheClock;
        context.features = entry.deviceValues;
        context.featureCount = entry.featureCount;
        context.minFeatureX = entry.minX; context.maxFeatureX = entry.maxX;
        context.minFeatureY = entry.minY; context.maxFeatureY = entry.maxY;
        context.featuresReady = true;
    }

    bool ValidTextBuffer(char* buffer, int capacity) noexcept
    {
        return capacity >= 0 && (capacity == 0 || buffer != nullptr);
    }

    void CopyText(char* buffer, int capacity, const char* text) noexcept
    {
        if (buffer != nullptr && capacity > 0)
        {
            std::snprintf(buffer, static_cast<std::size_t>(capacity), "%s", text != nullptr ? text : "");
            buffer[capacity - 1] = '\0';
        }
    }

    int Fail(char* error, int capacity, int code, const char* message) noexcept
    {
        CopyText(error, capacity, message);
        return code;
    }

    void Quiesce(Context& context) noexcept
    {
        if (context.device >= 0 && cudaSetDevice(context.device) == cudaSuccess && context.stream != nullptr)
            cudaStreamSynchronize(context.stream);
    }

    int CudaFailure(Context& context, cudaError_t result, const char* operation, char* error, int capacity) noexcept
    {
        context.faulted = true;
        Quiesce(context);
        if (error != nullptr && capacity > 0)
        {
            std::snprintf(error, static_cast<std::size_t>(capacity), "%s: %s (%d)",
                operation, cudaGetErrorString(result), static_cast<int>(result));
            error[capacity - 1] = '\0';
        }
        return result == cudaErrorMemoryAllocation ? MF_CUDA_OUT_OF_MEMORY : MF_CUDA_RUNTIME_ERROR;
    }

    // C++ 예외를 ABI 밖으로 전달하지 않고 호출별 장치 선택과 직렬화를 수행합니다.
    template <typename Work>
    int WithContext(void* handle, char* error, int capacity, Work work) noexcept
    {
        if (!ValidTextBuffer(error, capacity)) return MF_CUDA_INVALID_ARGUMENT;
        CopyText(error, capacity, "");
        if (handle == nullptr) return Fail(error, capacity, MF_CUDA_INVALID_ARGUMENT, "Context is null.");
        Context& context = *static_cast<Context*>(handle);
        try
        {
            std::lock_guard<std::mutex> lock(context.mutex);
            try
            {
                if (context.faulted)
                    return Fail(error, capacity, MF_CUDA_INVALID_STATE, "CUDA context is faulted; destroy and recreate it.");
                const cudaError_t selected = cudaSetDevice(context.device);
                if (selected != cudaSuccess) return CudaFailure(context, selected, "cudaSetDevice", error, capacity);
                return work(context);
            }
            catch (const std::bad_alloc&)
            {
                context.faulted = true;
                Quiesce(context);
                return Fail(error, capacity, MF_CUDA_OUT_OF_MEMORY, "Native memory allocation failed.");
            }
            catch (...)
            {
                context.faulted = true;
                Quiesce(context);
                return Fail(error, capacity, MF_CUDA_INTERNAL_ERROR, "Unexpected native exception.");
            }
        }
        catch (...)
        {
            return Fail(error, capacity, MF_CUDA_INTERNAL_ERROR, "Could not enter the native context.");
        }
    }

    int ReserveGradient(Context& context, std::size_t pixels, char* error, int capacity)
    {
        if (pixels <= context.gradientCapacity) return MF_CUDA_SUCCESS;
        context.gradientCapacity = 0;
        if (context.gradientX != nullptr)
        {
            const cudaError_t released = cudaFree(context.gradientX);
            if (released != cudaSuccess) return CudaFailure(context, released, "cudaFree gradient X", error, capacity);
            context.gradientX = nullptr;
        }
        if (context.gradientY != nullptr)
        {
            const cudaError_t released = cudaFree(context.gradientY);
            if (released != cudaSuccess) return CudaFailure(context, released, "cudaFree gradient Y", error, capacity);
            context.gradientY = nullptr;
        }
        cudaError_t result = cudaMalloc(reinterpret_cast<void**>(&context.gradientX), pixels * sizeof(float));
        if (result != cudaSuccess) return CudaFailure(context, result, "cudaMalloc gradient X", error, capacity);
        result = cudaMalloc(reinterpret_cast<void**>(&context.gradientY), pixels * sizeof(float));
        if (result != cudaSuccess) return CudaFailure(context, result, "cudaMalloc gradient Y", error, capacity);
        context.gradientCapacity = pixels;
        return MF_CUDA_SUCCESS;
    }

    int ReserveBatch(Context& context, char* error, int capacity)
    {
        if (context.hostResults != nullptr) return MF_CUDA_SUCCESS;
        // 배치 상한만큼 한 번 확보하여 후보 묶음마다 메모리를 다시 할당하지 않습니다.
        cudaError_t result = cudaMalloc(reinterpret_cast<void**>(&context.positions), MF_CUDA_MAX_POSITIONS * sizeof(int2));
        if (result != cudaSuccess) return CudaFailure(context, result, "cudaMalloc positions", error, capacity);
        result = cudaMalloc(reinterpret_cast<void**>(&context.deviceResults), MaximumResultBytes);
        if (result != cudaSuccess) return CudaFailure(context, result, "cudaMalloc candidate results", error, capacity);
        unsigned char* allocated = nullptr;
        result = cudaHostAlloc(reinterpret_cast<void**>(&allocated), MaximumResultBytes, cudaHostAllocDefault);
        if (result == cudaErrorMemoryAllocation)
        {
            // 고정 메모리가 부족해도 한 번의 결과 전송은 일반 호스트 버퍼로 유지합니다.
            cudaGetLastError();
            context.pageableResults.reset(new unsigned char[MaximumResultBytes]);
            context.hostResults = context.pageableResults.get();
            return MF_CUDA_SUCCESS;
        }
        if (result != cudaSuccess) return CudaFailure(context, result, "cudaHostAlloc candidate results", error, capacity);
        context.hostResults = allocated;
        context.resultsPinned = true;
        return MF_CUDA_SUCCESS;
    }

    bool ValidCutoff(double value) noexcept
    {
        return std::isfinite(value) && value >= 0.0 && value <= 1.0;
    }

    bool SafeHostPosition(double value) noexcept
    {
        return std::isfinite(value) && value >= MinimumPosition && value <= MaximumPosition;
    }
}

int MF_CUDA_CALL mf_cuda_abi_version(void) noexcept
{
    return 1;
}

int MF_CUDA_CALL mf_cuda_create(void** output, char* deviceName, int deviceCapacity, char* error, int errorCapacity) noexcept
{
    if (!ValidTextBuffer(error, errorCapacity)) return MF_CUDA_INVALID_ARGUMENT;
    CopyText(error, errorCapacity, "");
    if (output == nullptr) return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Context output is null.");
    *output = nullptr;
    if (!ValidTextBuffer(deviceName, deviceCapacity))
        return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Device name buffer is invalid.");
    CopyText(deviceName, deviceCapacity, "");
    try
    {
        int count = 0;
        cudaError_t last = cudaGetDeviceCount(&count);
        if (last != cudaSuccess)
        {
            char detail[256] = {};
            std::snprintf(detail, sizeof(detail), "cudaGetDeviceCount: %s", cudaGetErrorString(last));
            return Fail(error, errorCapacity, MF_CUDA_UNAVAILABLE, detail);
        }
        if (count < 1) return Fail(error, errorCapacity, MF_CUDA_UNAVAILABLE, "No CUDA device is available.");
        std::unique_ptr<Context> context(new Context());
        for (int device = 0; device < count; ++device)
        {
            cudaDeviceProp properties = {};
            last = cudaGetDeviceProperties(&properties, device);
            if (last != cudaSuccess) { cudaGetLastError(); continue; }
            // CUDA 13에서는 장치 속성 구조체 대신 개별 속성 조회로 계산 모드를 확인합니다.
            int computeMode = cudaComputeModeDefault;
            last = cudaDeviceGetAttribute(&computeMode, cudaDevAttrComputeMode, device);
            if (last != cudaSuccess) { cudaGetLastError(); continue; }
            if (computeMode == cudaComputeModeProhibited || properties.major < 2) continue;
            last = cudaSetDevice(device);
            if (last != cudaSuccess) { cudaGetLastError(); continue; }
            cudaFuncAttributes attributes = {};
            last = cudaFuncGetAttributes(&attributes, ScoreCandidates);
            if (last != cudaSuccess) { cudaGetLastError(); continue; }
            cudaStream_t stream = nullptr;
            last = cudaStreamCreateWithFlags(&stream, cudaStreamNonBlocking);
            if (last != cudaSuccess) { cudaGetLastError(); continue; }
            context->device = device;
            context->stream = stream;
            CopyText(deviceName, deviceCapacity, properties.name);
            *output = context.release();
            return MF_CUDA_SUCCESS;
        }
        char detail[256] = {};
        std::snprintf(detail, sizeof(detail), "No compatible CUDA device could be initialized: %s", cudaGetErrorString(last));
        return Fail(error, errorCapacity, MF_CUDA_UNAVAILABLE, detail);
    }
    catch (const std::bad_alloc&)
    {
        return Fail(error, errorCapacity, MF_CUDA_OUT_OF_MEMORY, "Native context allocation failed.");
    }
    catch (...)
    {
        return Fail(error, errorCapacity, MF_CUDA_INTERNAL_ERROR, "Unexpected exception while creating CUDA context.");
    }
}

void MF_CUDA_CALL mf_cuda_destroy(void* handle) noexcept
{
    // NULL도 허용하며 C++ 예외가 관리 코드 경계를 넘어가지 않도록 합니다.
    try { delete static_cast<Context*>(handle); }
    catch (...) {}
}

int MF_CUDA_CALL mf_cuda_upload_gradient(void* handle, const float* gx, const float* gy,
    int width, int height, int offsetX, int offsetY, char* error, int errorCapacity) noexcept
{
    return WithContext(handle, error, errorCapacity, [&](Context& context) -> int
    {
        const long long pixels = static_cast<long long>(width) * height;
        if (gx == nullptr || gy == nullptr || width <= 0 || height <= 0
            || pixels > MF_CUDA_MAX_GRADIENT_PIXELS || pixels <= 0 || offsetX < 0 || offsetY < 0
            || static_cast<long long>(offsetX) + width > INT_MAX - 2LL
            || static_cast<long long>(offsetY) + height > INT_MAX - 2LL)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Gradient dimensions, offsets or pointers are invalid.");
        for (long long i = 0; i < pixels; ++i)
            if (!std::isfinite(gx[i]) || !std::isfinite(gy[i]))
                return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Gradient contains a non-finite value.");

        context.gradientReady = false;
        const int reserved = ReserveGradient(context, static_cast<std::size_t>(pixels), error, errorCapacity);
        if (reserved != MF_CUDA_SUCCESS) return reserved;
        const std::size_t bytes = static_cast<std::size_t>(pixels) * sizeof(float);
        cudaError_t result = cudaMemcpyAsync(context.gradientX, gx, bytes, cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload gradient X", error, errorCapacity);
        result = cudaMemcpyAsync(context.gradientY, gy, bytes, cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload gradient Y", error, errorCapacity);
        result = cudaStreamSynchronize(context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Synchronize gradient upload", error, errorCapacity);
        context.width = width; context.height = height;
        context.offsetX = offsetX; context.offsetY = offsetY;
        context.gradientReady = true;
        return MF_CUDA_SUCCESS;
    });
}

int MF_CUDA_CALL mf_cuda_prepare_features(void* handle, const double* xyGxGy, int featureCount,
    char* error, int errorCapacity) noexcept
{
    // 기존 연결 함수를 사용하는 호출자도 같은 캐시를 사용하며 ABI와 반환 규약은 유지합니다.
    int cacheHit = 0;
    return mf_cuda_prepare_features_cached(handle, xyGxGy, featureCount, &cacheHit, error, errorCapacity);
}

int MF_CUDA_CALL mf_cuda_prepare_features_cached(void* handle, const double* xyGxGy, int featureCount,
    int* cacheHit, char* error, int errorCapacity) noexcept
{
    if (cacheHit != nullptr) *cacheHit = 0;
    return WithContext(handle, error, errorCapacity, [&](Context& context) -> int
    {
        if (xyGxGy == nullptr || cacheHit == nullptr || featureCount < 1 || featureCount > MF_CUDA_MAX_FEATURES)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Feature count, pointer or cache result is invalid.");
        const std::size_t valueCount = static_cast<std::size_t>(featureCount) * 4;
        const std::size_t bytes = valueCount * sizeof(double);
        std::uint64_t hash = 14695981039346656037ULL;
        hash = (hash ^ static_cast<std::uint64_t>(featureCount)) * 1099511628211ULL;
        for (std::size_t i = 0; i < valueCount; ++i)
        {
            if (!std::isfinite(xyGxGy[i]))
                return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Feature contains a non-finite value.");
            std::uint64_t bits = 0;
            std::memcpy(&bits, xyGxGy + i, sizeof(bits));
            hash = (hash ^ bits) * 1099511628211ULL;
        }

        for (FeatureCacheEntry& entry : context.featureCache)
        {
            if (entry.ready && entry.featureCount == featureCount && entry.hash == hash
                && entry.hostValues
                && std::memcmp(entry.hostValues.get(), xyGxGy, bytes) == 0)
            {
                // 이전 호출은 반환 전에 동기화를 마쳤으므로 캐시 적중에는 전송과 대기가 없습니다.
                ActivateFeatures(context, entry);
                *cacheHit = 1;
                return MF_CUDA_SUCCESS;
            }
        }

        // 컨텍스트당 자세 개수를 제한하고 가장 오래 사용하지 않은 항목부터 교체합니다.
        FeatureCacheEntry* replacement = &context.featureCache[0];
        for (FeatureCacheEntry& entry : context.featureCache)
        {
            if (!entry.ready) { replacement = &entry; break; }
            if (entry.lastUsed < replacement->lastUsed) replacement = &entry;
        }
        FeatureCacheEntry& entry = *replacement;
        context.featuresReady = false;
        entry.ready = false;
        if (!entry.hostValues) entry.hostValues.reset(new double[MF_CUDA_MAX_FEATURES * 4]);
        std::memcpy(entry.hostValues.get(), xyGxGy, bytes);
        double minX = xyGxGy[0], maxX = xyGxGy[0], minY = xyGxGy[1], maxY = xyGxGy[1];
        for (int i = 1; i < featureCount; ++i)
        {
            minX = std::min(minX, xyGxGy[i * 4]); maxX = std::max(maxX, xyGxGy[i * 4]);
            minY = std::min(minY, xyGxGy[i * 4 + 1]); maxY = std::max(maxY, xyGxGy[i * 4 + 1]);
        }
        if (entry.deviceValues == nullptr)
        {
            const cudaError_t allocated = cudaMalloc(reinterpret_cast<void**>(&entry.deviceValues), MF_CUDA_MAX_FEATURES * sizeof(Feature));
            if (allocated != cudaSuccess) return CudaFailure(context, allocated, "cudaMalloc features", error, errorCapacity);
        }
        cudaError_t result = cudaMemcpyAsync(entry.deviceValues, entry.hostValues.get(), bytes,
            cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload features", error, errorCapacity);
        result = cudaStreamSynchronize(context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Synchronize feature upload", error, errorCapacity);
        entry.featureCount = featureCount;
        entry.hash = hash;
        entry.minX = minX; entry.maxX = maxX; entry.minY = minY; entry.maxY = maxY;
        entry.ready = true;
        ActivateFeatures(context, entry);
        return MF_CUDA_SUCCESS;
    });
}

int MF_CUDA_CALL mf_cuda_score(void* handle, const int* xy, int positionCount, int proposalCount,
    double proposalCutoff, double fullCutoff, double retainedCutoff, double* scores, int* statuses,
    char* error, int errorCapacity) noexcept
{
    return WithContext(handle, error, errorCapacity, [&](Context& context) -> int
    {
        if (!context.gradientReady || !context.featuresReady)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_STATE, "Upload gradients and prepare features before scoring.");
        if (positionCount < 0 || positionCount > MF_CUDA_MAX_POSITIONS || proposalCount < 1 || proposalCount > context.featureCount
            || !ValidCutoff(proposalCutoff) || !ValidCutoff(fullCutoff)
            || !(retainedCutoff == -1.0 || ValidCutoff(retainedCutoff))
            || (positionCount > 0 && (xy == nullptr || scores == nullptr || statuses == nullptr)))
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Score count, cutoff or buffer is invalid.");
        if (positionCount == 0) return MF_CUDA_SUCCESS;
        for (int i = 0; i < positionCount; ++i)
        {
            const double x = xy[i * 2], y = xy[i * 2 + 1];
            if (!SafeHostPosition(x + context.minFeatureX) || !SafeHostPosition(x + context.maxFeatureX)
                || !SafeHostPosition(y + context.minFeatureY) || !SafeHostPosition(y + context.maxFeatureY))
                return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Rounded feature coordinates exceed the supported integer range.");
        }
        const int reserved = ReserveBatch(context, error, errorCapacity);
        if (reserved != MF_CUDA_SUCCESS) return reserved;
        const std::size_t scoreBytes = static_cast<std::size_t>(positionCount) * sizeof(double);
        const std::size_t statusBytes = static_cast<std::size_t>(positionCount) * sizeof(int);
        int* deviceNumericStatus = reinterpret_cast<int*>(context.deviceResults);
        double* deviceScores = reinterpret_cast<double*>(context.deviceResults + ResultHeaderBytes);
        int* deviceStatuses = reinterpret_cast<int*>(context.deviceResults + ResultHeaderBytes + scoreBytes);
        cudaError_t result = cudaMemcpyAsync(context.positions, xy, static_cast<std::size_t>(positionCount) * sizeof(int2),
            cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload positions", error, errorCapacity);
        result = cudaMemsetAsync(context.deviceResults, 0, ResultHeaderBytes, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Reset numeric status", error, errorCapacity);
        constexpr int threads = 128;
        const int blocks = (positionCount + threads - 1) / threads;
        ScoreCandidates<<<blocks, threads, 0, context.stream>>>(
            context.gradientX, context.gradientY, context.width, context.height, context.offsetX, context.offsetY,
            context.features, context.featureCount, context.positions, positionCount, proposalCount,
            proposalCutoff, fullCutoff, retainedCutoff, deviceScores, deviceStatuses, deviceNumericStatus);
        result = cudaGetLastError();
        if (result != cudaSuccess) return CudaFailure(context, result, "Launch score kernel", error, errorCapacity);
        // 이번 배치의 점수와 상태를 연속 배치하여 실제 후보 수만큼만 한 번에 회수합니다.
        result = cudaMemcpyAsync(context.hostResults, context.deviceResults, ResultHeaderBytes + scoreBytes + statusBytes,
            cudaMemcpyDeviceToHost, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Read candidate results", error, errorCapacity);
        result = cudaStreamSynchronize(context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Synchronize score kernel", error, errorCapacity);
        int invalidNumericInput = 0;
        std::memcpy(&invalidNumericInput, context.hostResults, sizeof(int));
        if (invalidNumericInput != 0)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Score arithmetic contains an invalid or out-of-range value.");
        std::memcpy(scores, context.hostResults + ResultHeaderBytes, scoreBytes);
        std::memcpy(statuses, context.hostResults + ResultHeaderBytes + scoreBytes, statusBytes);
        return MF_CUDA_SUCCESS;
    });
}
