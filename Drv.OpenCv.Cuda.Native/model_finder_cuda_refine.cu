#include "model_finder_cuda.h"
#include <cuda_runtime.h>
#include <algorithm>
#include <chrono>
#include <climits>
#include <cmath>
#include <cstddef>
#include <cstdio>
#include <cstring>
#include <memory>
#include <mutex>
#include <new>
#include <vector>

namespace
{
    constexpr std::size_t MaximumDeviceBytes = 1536ULL * 1024ULL * 1024ULL;
    constexpr std::size_t MaximumPinnedGrayBytes = 128ULL * 1024ULL * 1024ULL;
    // 타일 수와 수치 상태를 앞에 두고 double 점수의 정렬을 유지합니다.
    constexpr std::size_t ResultHeaderBytes = sizeof(double);
    constexpr std::size_t MaximumResultBytes = ResultHeaderBytes + MF_CUDA_REFINE_MAX_QUERIES * sizeof(double);
    static_assert(sizeof(int) * 2 == ResultHeaderBytes, "Refinement result header must contain two ints.");
    constexpr double MinimumPosition = static_cast<double>(INT_MIN) + 2.0;
    constexpr double MaximumPosition = static_cast<double>(INT_MAX) - 2.0;
    constexpr int Threads = MF_CUDA_REFINE_MAX_QUERY_FEATURES;
    constexpr int TileSize = MF_CUDA_REFINE_TILE_SIZE;
    constexpr int BlurTileSize = TileSize + 2;
    constexpr int GrayTileSize = TileSize + 4;
    constexpr std::size_t GrayTilePixels = static_cast<std::size_t>(GrayTileSize) * GrayTileSize;
    constexpr int TimingValueCount = MF_CUDA_REFINE_TIMING_VALUE_COUNT;
    constexpr int TimingEventCount = 6;
    using HostClock = std::chrono::steady_clock;

    struct RefineFeature
    {
        double x, y, gx, gy;
    };
    static_assert(sizeof(RefineFeature) == 4 * sizeof(double), "Feature layout must be four doubles.");
    static_assert(sizeof(double2) == 2 * sizeof(double), "Center layout must be two doubles.");

    __host__ __device__ __forceinline__ int Reflect101(int value, int length)
    {
        // 작은 영상이나 마지막 타일의 여유 공간에도 반복 반사를 적용합니다.
        if (length <= 1) return 0;
        if (value >= 0 && value < length) return value;
        const int period = 2 * (length - 1);
        int reflected = value % period;
        if (reflected < 0) reflected += period;
        return reflected < length ? reflected : period - reflected;
    }

    __device__ __forceinline__ bool ValidPosition(double value)
    {
        return isfinite(value) && value >= MinimumPosition && value <= MaximumPosition;
    }

    __device__ __forceinline__ int GrayAt(const unsigned char* image, int x, int y, int width, int height)
    {
        return image[Reflect101(y, height) * width + Reflect101(x, width)];
    }

    __global__ void MarkRequiredTiles(const RefineFeature* features, const double2* centers,
        const int* offsets, const int* counts, int width, int height, int tileColumns, int tileCount,
        const unsigned char* validTiles, unsigned int* requestedTiles, int* tileList,
        int* newTileCount, int* numericStatus)
    {
        const int query = static_cast<int>(blockIdx.x), featureIndex = static_cast<int>(threadIdx.x);
        if (featureIndex >= counts[query]) return;
        const RefineFeature feature = features[offsets[query] + featureIndex];
        const double2 center = centers[query];
        const double positionX = center.x + feature.x, positionY = center.y + feature.y;
        if (!ValidPosition(positionX) || !ValidPosition(positionY))
        {
            atomicExch(numericStatus, 1);
            return;
        }
        const int pixelX = __double2int_rn(positionX), pixelY = __double2int_rn(positionY);
        for (int dy = -1; dy <= 1; ++dy)
        {
            const int y = pixelY + dy;
            if (y < 0 || y >= height) continue;
            for (int dx = -1; dx <= 1; ++dx)
            {
                const int x = pixelX + dx;
                if (x < 0 || x >= width) continue;
                const int tile = (y / TileSize) * tileColumns + x / TileSize;
                if (validTiles[tile] != 0 || atomicCAS(requestedTiles + tile, 0U, 1U) != 0U) continue;
                const int slot = atomicAdd(newTileCount, 1);
                if (slot >= tileCount) { atomicExch(numericStatus, 1); continue; }
                tileList[slot] = tile;
            }
        }
    }

    __global__ void BuildGradientTiles(const unsigned char* gray, const unsigned char* packedGray,
        float* gradientX, float* gradientY,
        int width, int height, int tileColumns, unsigned char* validTiles,
        const int* tileList, const int* newTileCount, const int* numericStatus)
    {
        __shared__ int failed;
        __shared__ unsigned char grayTile[GrayTileSize * GrayTileSize];
        __shared__ unsigned char blurredTile[BlurTileSize * BlurTileSize];
        if (threadIdx.x == 0) failed = *numericStatus;
        __syncthreads();
        if (failed != 0) return;
        const int count = *newTileCount;
        for (int slot = static_cast<int>(blockIdx.x); slot < count; slot += static_cast<int>(gridDim.x))
        {
            const int tile = tileList[slot];
            const int left = (tile % tileColumns) * TileSize, top = (tile / tileColumns) * TileSize;
            const int tileWidth = width - left < TileSize ? width - left : TileSize;
            const int tileHeight = height - top < TileSize ? height - top : TileSize;
            // Gaussian과 Sobel에 필요한 두 픽셀 여유 공간까지 한 번만 읽습니다.
            for (int local = static_cast<int>(threadIdx.x); local < GrayTileSize * GrayTileSize; local += static_cast<int>(blockDim.x))
                grayTile[local] = packedGray != nullptr
                    ? packedGray[static_cast<std::size_t>(slot) * GrayTilePixels + local]
                    : static_cast<unsigned char>(GrayAt(gray,
                        left + local % GrayTileSize - 2, top + local / GrayTileSize - 2, width, height));
            __syncthreads();

            for (int local = static_cast<int>(threadIdx.x); local < BlurTileSize * BlurTileSize; local += static_cast<int>(blockDim.x))
            {
                const int localX = local % BlurTileSize, localY = local / BlurTileSize;
                if (localX >= tileWidth + 2 || localY >= tileHeight + 2) continue;
                // Sobel은 블러 영상 경계를 먼저 반사합니다. 그 반사 위치의 Gaussian을 계산합니다.
                const int centerX = Reflect101(left + localX - 1, width) - left + 2;
                const int centerY = Reflect101(top + localY - 1, height) - top + 2;
                const int index = centerY * GrayTileSize + centerX;
                const int upper = grayTile[index - GrayTileSize - 1] + 2 * grayTile[index - GrayTileSize]
                    + grayTile[index - GrayTileSize + 1];
                const int middle = grayTile[index - 1] + 2 * grayTile[index] + grayTile[index + 1];
                const int lower = grayTile[index + GrayTileSize - 1] + 2 * grayTile[index + GrayTileSize]
                    + grayTile[index + GrayTileSize + 1];
                blurredTile[local] = static_cast<unsigned char>((upper + 2 * middle + lower + 8) >> 4);
            }
            __syncthreads();

            for (int local = static_cast<int>(threadIdx.x); local < TileSize * TileSize; local += static_cast<int>(blockDim.x))
            {
                const int x = left + local % TileSize, y = top + local / TileSize;
                if (x >= width || y >= height) continue;
                const int center = (local / TileSize + 1) * BlurTileSize + local % TileSize + 1;
                const int a = blurredTile[center - BlurTileSize - 1];
                const int b = blurredTile[center - BlurTileSize];
                const int c = blurredTile[center - BlurTileSize + 1];
                const int d = blurredTile[center - 1];
                const int f = blurredTile[center + 1];
                const int g = blurredTile[center + BlurTileSize - 1];
                const int h = blurredTile[center + BlurTileSize];
                const int i = blurredTile[center + BlurTileSize + 1];
                const float gx = static_cast<float>((c - a) + 2 * (f - d) + (i - g));
                const float gy = static_cast<float>((g - a) + 2 * (h - b) + (i - c));
                // CPU와 같이 float 곱셈·덧셈을 마친 다음 double 제곱근과 나눗셈을 수행합니다.
                const float squared = __fadd_rn(__fmul_rn(gx, gx), __fmul_rn(gy, gy));
                const double denominator = fmax(20.0, sqrt(static_cast<double>(squared)));
                const int index = y * width + x;
                gradientX[index] = static_cast<float>(static_cast<double>(gx) / denominator);
                gradientY[index] = static_cast<float>(static_cast<double>(gy) / denominator);
            }
            __syncthreads();
            if (threadIdx.x == 0) validTiles[tile] = 1;
            __syncthreads();
        }
    }

    __global__ void ScoreRefinement(const RefineFeature* features, const double2* centers,
        const int* offsets, const int* counts, const float* gradientX, const float* gradientY,
        const unsigned char* validTiles, int width, int height, int tileColumns,
        double* scores, int* numericStatus)
    {
        __shared__ double featureScores[Threads];
        __shared__ int failedBeforeScore;
        const int query = static_cast<int>(blockIdx.x), featureIndex = static_cast<int>(threadIdx.x);
        if (threadIdx.x == 0) failedBeforeScore = *numericStatus;
        __syncthreads();
        if (failedBeforeScore != 0)
        {
            if (threadIdx.x == 0) scores[query] = 0.0;
            return;
        }
        const int count = counts[query];
        double best = 0.0;
        if (featureIndex < count)
        {
            const RefineFeature feature = features[offsets[query] + featureIndex];
            const double2 center = centers[query];
            const double positionX = center.x + feature.x, positionY = center.y + feature.y;
            if (!ValidPosition(positionX) || !ValidPosition(positionY)) atomicExch(numericStatus, 1);
            else
            {
                const int pixelX = __double2int_rn(positionX), pixelY = __double2int_rn(positionY);
                for (int dy = -1; dy <= 1; ++dy)
                {
                    const int y = pixelY + dy;
                    if (y < 0 || y >= height) continue;
                    const double ddy = static_cast<double>(y) - positionY;
                    const double ySquared = ddy * ddy;
                    for (int dx = -1; dx <= 1; ++dx)
                    {
                        const int x = pixelX + dx;
                        if (x < 0 || x >= width) continue;
                        const int tile = (y / TileSize) * tileColumns + x / TileSize;
                        if (validTiles[tile] == 0) { atomicExch(numericStatus, 1); continue; }
                        const double ddx = static_cast<double>(x) - positionX;
                        const double xSquared = ddx * ddx;
                        const double weight = fmax(0.0, 1.0 - 0.15 * (xSquared + ySquared));
                        const int index = y * width + x;
                        const double xValue = feature.gx * static_cast<double>(gradientX[index]);
                        const double yValue = feature.gy * static_cast<double>(gradientY[index]);
                        const double value = (xValue + yValue) * weight;
                        if (!isfinite(value)) { atomicExch(numericStatus, 1); continue; }
                        if (value > best) best = value;
                    }
                }
            }
        }
        featureScores[featureIndex] = best;
        __syncthreads();
        if (threadIdx.x == 0)
        {
            // CPU 특징 순서대로 누적하여 부동소수점 덧셈 순서를 유지합니다.
            double sum = 0.0;
            for (int i = 0; i < count; ++i) sum += featureScores[i];
            if (!isfinite(sum)) { atomicExch(numericStatus, 1); scores[query] = 0.0; }
            else scores[query] = fmax(0.0, fmin(1.0, sum / count));
        }
    }

    template <typename T>
    struct DeviceBuffer
    {
        T* data = nullptr;
        std::size_t capacity = 0;
    };

    template <typename T>
    void ReleaseBuffer(DeviceBuffer<T>& buffer) noexcept
    {
        if (buffer.data != nullptr) cudaFree(buffer.data);
    }

    struct RefineContext
    {
        std::mutex mutex;
        int device = -1;
        cudaStream_t stream = nullptr;
        DeviceBuffer<unsigned char> gray, packedGray, validTiles;
        DeviceBuffer<unsigned int> requestedTiles;
        DeviceBuffer<float> gradientX, gradientY;
        DeviceBuffer<int> tileList, offsets, counts;
        DeviceBuffer<RefineFeature> features;
        DeviceBuffer<double2> centers;
        DeviceBuffer<unsigned char> results;
        unsigned char* pinnedGray = nullptr;
        std::size_t pinnedGrayCapacity = 0;
        bool grayPinDisabled = false;
        std::unique_ptr<unsigned char[]> pageableGray;
        std::size_t pageableGrayCapacity = 0;
        unsigned char* hostResults = nullptr;
        bool resultsPinned = false;
        std::unique_ptr<unsigned char[]> pageableResults;
        std::size_t allocatedBytes = 0;
        int width = 0, height = 0, tileColumns = 0, tileCount = 0;
        bool imageReady = false, sparseImage = false, faulted = false;
        // 호스트 캐시는 GPU에서 실제 생성이 끝난 타일만 유효 상태로 기록합니다.
        std::vector<unsigned char> hostValidTiles;
        std::vector<unsigned int> hostTileRequests;
        std::vector<int> hostTileList;
        unsigned int hostRequestGeneration = 0;
        const unsigned char* sparseSource = nullptr;
        int sparseStride = 0;
        cudaEvent_t timingEvents[TimingEventCount] = {};
        bool timingEventsReady = false;
        double lastTimings[TimingValueCount] = {};

        ~RefineContext() noexcept
        {
            // 해제와 일반 호출을 동시에 실행하지 않는 것은 호출자의 책임입니다.
            if (device < 0 || cudaSetDevice(device) != cudaSuccess) return;
            if (stream != nullptr) cudaStreamSynchronize(stream);
            ReleaseBuffer(gray); ReleaseBuffer(packedGray); ReleaseBuffer(validTiles);
            ReleaseBuffer(requestedTiles); ReleaseBuffer(gradientX); ReleaseBuffer(gradientY);
            ReleaseBuffer(tileList);
            ReleaseBuffer(offsets); ReleaseBuffer(counts); ReleaseBuffer(features);
            ReleaseBuffer(centers); ReleaseBuffer(results);
            if (pinnedGray != nullptr) cudaFreeHost(pinnedGray);
            if (resultsPinned && hostResults != nullptr) cudaFreeHost(hostResults);
            for (cudaEvent_t event : timingEvents)
                if (event != nullptr) cudaEventDestroy(event);
            if (stream != nullptr) cudaStreamDestroy(stream);
        }
    };

    double MillisecondsSince(HostClock::time_point started) noexcept
    {
        return std::chrono::duration<double, std::milli>(HostClock::now() - started).count();
    }

    void PrepareTimingEvents(RefineContext& context) noexcept
    {
        // 계측 자원은 한 번만 만들며 계측 실패 때문에 검색 기능을 중단하지 않습니다.
        for (int i = 0; i < TimingEventCount; ++i)
        {
            if (cudaEventCreateWithFlags(&context.timingEvents[i], cudaEventDefault) == cudaSuccess) continue;
            for (cudaEvent_t& event : context.timingEvents)
            {
                if (event != nullptr) cudaEventDestroy(event);
                event = nullptr;
            }
            cudaGetLastError();
            return;
        }
        context.timingEventsReady = true;
    }

    struct CallTimings
    {
        RefineContext& context;
        HostClock::time_point entered, preparationStarted;
        bool preparationComplete = false, eventsValid;

        CallTimings(RefineContext& owner, int operation, HostClock::time_point functionEntered) noexcept
            : context(owner), entered(functionEntered), preparationStarted(HostClock::now()), eventsValid(owner.timingEventsReady)
        {
            std::fill_n(context.lastTimings, TimingValueCount, 0.0);
            context.lastTimings[0] = operation;
        }

        ~CallTimings() noexcept
        {
            if (!preparationComplete) FinishPreparation();
            // 함수 진입부터 작업 완료까지이며 mutex 해제와 최종 반환 직전의 짧은 구간은 제외합니다.
            context.lastTimings[8] = MillisecondsSince(entered);
        }

        void FinishPreparation() noexcept
        {
            context.lastTimings[6] = MillisecondsSince(preparationStarted);
            preparationComplete = true;
        }

        void DisableEvents() noexcept
        {
            eventsValid = false;
            context.timingEventsReady = false;
            // 본 계산의 커널 실행과 최종 동기화 오류는 호출부에서 별도로 확인합니다.
            cudaGetLastError();
        }

        void Record(int index) noexcept
        {
            if (eventsValid && cudaEventRecord(context.timingEvents[index], context.stream) != cudaSuccess) DisableEvents();
        }

        void ReadEvents(int segmentCount) noexcept
        {
            if (!eventsValid) return;
            double elapsed[TimingEventCount - 1] = {};
            for (int i = 0; i < segmentCount; ++i)
            {
                float value = 0.0f;
                if (cudaEventElapsedTime(&value, context.timingEvents[i], context.timingEvents[i + 1]) != cudaSuccess
                    || !std::isfinite(value) || value < 0.0f)
                {
                    DisableEvents();
                    return;
                }
                elapsed[i] = value;
            }
            for (int i = 0; i < segmentCount; ++i) context.lastTimings[i + 1] = elapsed[i];
            context.lastTimings[9] = 1.0;
        }
    };

    bool ValidTextBuffer(char* buffer, int capacity) noexcept
    {
        return capacity >= 0 && (capacity == 0 || buffer != nullptr);
    }

    void CopyText(char* buffer, int capacity, const char* value) noexcept
    {
        if (buffer != nullptr && capacity > 0)
        {
            std::snprintf(buffer, static_cast<std::size_t>(capacity), "%s", value != nullptr ? value : "");
            buffer[capacity - 1] = '\0';
        }
    }

    int Fail(char* error, int capacity, int code, const char* message) noexcept
    {
        CopyText(error, capacity, message);
        return code;
    }

    void Quiesce(RefineContext& context) noexcept
    {
        if (context.device >= 0 && cudaSetDevice(context.device) == cudaSuccess && context.stream != nullptr)
            cudaStreamSynchronize(context.stream);
    }

    int CudaFailure(RefineContext& context, cudaError_t result, const char* operation, char* error, int capacity) noexcept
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

    template <typename Work>
    int WithContext(void* handle, char* error, int capacity, Work work) noexcept
    {
        if (!ValidTextBuffer(error, capacity)) return MF_CUDA_INVALID_ARGUMENT;
        CopyText(error, capacity, "");
        if (handle == nullptr) return Fail(error, capacity, MF_CUDA_INVALID_ARGUMENT, "Refinement context is null.");
        RefineContext& context = *static_cast<RefineContext*>(handle);
        try
        {
            std::lock_guard<std::mutex> lock(context.mutex);
            try
            {
                if (context.faulted)
                    return Fail(error, capacity, MF_CUDA_INVALID_STATE, "Refinement context is faulted; destroy and recreate it.");
                const cudaError_t selected = cudaSetDevice(context.device);
                if (selected != cudaSuccess) return CudaFailure(context, selected, "Select refinement device", error, capacity);
                return work(context);
            }
            catch (const std::bad_alloc&)
            {
                context.faulted = true; Quiesce(context);
                return Fail(error, capacity, MF_CUDA_OUT_OF_MEMORY, "Refinement native allocation failed.");
            }
            catch (...)
            {
                context.faulted = true; Quiesce(context);
                return Fail(error, capacity, MF_CUDA_INTERNAL_ERROR, "Unexpected refinement exception.");
            }
        }
        catch (...)
        {
            return Fail(error, capacity, MF_CUDA_INTERNAL_ERROR, "Could not enter the refinement context.");
        }
    }

    template <typename T>
    int Reserve(RefineContext& context, DeviceBuffer<T>& buffer, std::size_t count,
        const char* operation, char* error, int capacity)
    {
        if (count <= buffer.capacity) return MF_CUDA_SUCCESS;
        const std::size_t previousBytes = buffer.capacity * sizeof(T);
        // 영상 형태와 배치 크기가 바뀌어도 보관된 모든 버퍼의 합계를 기준으로 제한합니다.
        if (count > (MaximumDeviceBytes - (context.allocatedBytes - previousBytes)) / sizeof(T))
            return Fail(error, capacity, MF_CUDA_OUT_OF_MEMORY, "Refinement device buffer limit is 1536 MiB.");
        if (buffer.data != nullptr)
        {
            const cudaError_t released = cudaFree(buffer.data);
            if (released != cudaSuccess) return CudaFailure(context, released, "Release refinement buffer", error, capacity);
            buffer.data = nullptr; buffer.capacity = 0;
            context.allocatedBytes -= previousBytes;
        }
        const cudaError_t allocated = cudaMalloc(reinterpret_cast<void**>(&buffer.data), count * sizeof(T));
        if (allocated != cudaSuccess) return CudaFailure(context, allocated, operation, error, capacity);
        buffer.capacity = count;
        context.allocatedBytes += count * sizeof(T);
        return MF_CUDA_SUCCESS;
    }

    int ReserveGrayStaging(RefineContext& context, std::size_t bytes, char* error, int capacity)
    {
        if (context.grayPinDisabled || bytes <= context.pinnedGrayCapacity) return MF_CUDA_SUCCESS;
        if (bytes > MaximumPinnedGrayBytes)
            return Fail(error, capacity, MF_CUDA_INVALID_ARGUMENT, "Refinement gray staging exceeds the host memory limit.");
        // 작은 단계부터 올라가더라도 필요한 경우에만 늘리며, 다음 검색에서는 그대로 재사용합니다.
        std::size_t nextCapacity = 1024ULL * 1024ULL;
        while (nextCapacity < bytes) nextCapacity *= 2;
        nextCapacity = std::min(nextCapacity, MaximumPinnedGrayBytes);
        // 확대 중에도 두 버퍼가 겹쳐 호스트 상한을 넘지 않도록 먼저 기존 버퍼를 해제합니다.
        if (context.pinnedGray != nullptr)
        {
            const cudaError_t released = cudaFreeHost(context.pinnedGray);
            if (released != cudaSuccess) return CudaFailure(context, released, "Release refinement gray staging", error, capacity);
            context.pinnedGray = nullptr;
            context.pinnedGrayCapacity = 0;
        }
        unsigned char* allocated = nullptr;
        const cudaError_t result = cudaHostAlloc(reinterpret_cast<void**>(&allocated), nextCapacity, cudaHostAllocDefault);
        if (result == cudaErrorMemoryAllocation)
        {
            // 고정 호스트 메모리 부족은 최적화만 포기하고 기존 영상 전송으로 계속 처리합니다.
            cudaGetLastError();
            context.grayPinDisabled = true;
            return MF_CUDA_SUCCESS;
        }
        if (result != cudaSuccess) return CudaFailure(context, result, "Allocate refinement gray staging", error, capacity);
        context.pinnedGray = allocated;
        context.pinnedGrayCapacity = nextCapacity;
        return MF_CUDA_SUCCESS;
    }

    int ReserveHostResults(RefineContext& context, char* error, int capacity)
    {
        if (context.hostResults != nullptr) return MF_CUDA_SUCCESS;
        unsigned char* allocated = nullptr;
        const cudaError_t result = cudaHostAlloc(reinterpret_cast<void**>(&allocated), MaximumResultBytes, cudaHostAllocDefault);
        if (result == cudaErrorMemoryAllocation)
        {
            cudaGetLastError();
            context.pageableResults.reset(new unsigned char[MaximumResultBytes]);
            context.hostResults = context.pageableResults.get();
            return MF_CUDA_SUCCESS;
        }
        if (result != cudaSuccess) return CudaFailure(context, result, "Allocate refinement host results", error, capacity);
        context.hostResults = allocated;
        context.resultsPinned = true;
        return MF_CUDA_SUCCESS;
    }

    int ReserveImage(RefineContext& context, std::size_t pixels, std::size_t tiles, char* error, int capacity,
        bool fullGray = true)
    {
        int result = MF_CUDA_SUCCESS;
        if (fullGray)
        {
            result = Reserve(context, context.gray, pixels, "Allocate refinement gray", error, capacity);
            if (result != MF_CUDA_SUCCESS) return result;
        }
        result = Reserve(context, context.gradientX, pixels, "Allocate refinement gradient X", error, capacity);
        if (result != MF_CUDA_SUCCESS) return result;
        result = Reserve(context, context.gradientY, pixels, "Allocate refinement gradient Y", error, capacity);
        if (result != MF_CUDA_SUCCESS) return result;
        result = Reserve(context, context.validTiles, tiles, "Allocate refinement valid tiles", error, capacity);
        if (result != MF_CUDA_SUCCESS) return result;
        if (fullGray)
        {
            result = Reserve(context, context.requestedTiles, tiles, "Allocate refinement requested tiles", error, capacity);
            if (result != MF_CUDA_SUCCESS) return result;
        }
        return Reserve(context, context.tileList, tiles, "Allocate refinement tile list", error, capacity);
    }

    int ReserveQueries(RefineContext& context, int featureCount, int queryCount, char* error, int capacity)
    {
        int result = Reserve(context, context.features, static_cast<std::size_t>(featureCount), "Allocate refinement features", error, capacity);
        if (result != MF_CUDA_SUCCESS) return result;
        result = Reserve(context, context.centers, static_cast<std::size_t>(queryCount), "Allocate refinement centers", error, capacity);
        if (result != MF_CUDA_SUCCESS) return result;
        result = Reserve(context, context.offsets, static_cast<std::size_t>(queryCount), "Allocate refinement offsets", error, capacity);
        if (result != MF_CUDA_SUCCESS) return result;
        result = Reserve(context, context.counts, static_cast<std::size_t>(queryCount), "Allocate refinement counts", error, capacity);
        if (result != MF_CUDA_SUCCESS) return result;
        result = Reserve(context, context.results, MaximumResultBytes, "Allocate refinement results", error, capacity);
        if (result != MF_CUDA_SUCCESS) return result;
        return ReserveHostResults(context, error, capacity);
    }

    bool SafeHostPosition(double value) noexcept
    {
        return std::isfinite(value) && value >= MinimumPosition && value <= MaximumPosition;
    }

    int RoundHostPosition(double value) noexcept
    {
        // 현재 스레드의 반올림 모드와 무관하게 Math.Round 및 __double2int_rn과 맞춥니다.
        const double floorValue = std::floor(value);
        int rounded = static_cast<int>(floorValue);
        const double fraction = value - floorValue;
        if (fraction > 0.5 || (fraction == 0.5 && rounded % 2 != 0)) ++rounded;
        return rounded;
    }

    int CollectSparseTiles(RefineContext& context, const double* xyGxGy, const double* centerXY,
        const int* featureOffsets, const int* featureCounts, int queryCount, char* error, int capacity)
    {
        context.hostTileList.clear();
        if (++context.hostRequestGeneration == 0)
        {
            std::fill(context.hostTileRequests.begin(), context.hostTileRequests.end(), 0U);
            context.hostRequestGeneration = 1;
        }
        const std::size_t maximumTiles = MaximumPinnedGrayBytes / GrayTilePixels;
        for (int query = 0; query < queryCount; ++query)
        {
            const double x = centerXY[query * 2], y = centerXY[query * 2 + 1];
            const int offset = featureOffsets[query], count = featureCounts[query];
            for (int index = offset; index < offset + count; ++index)
            {
                const int pixelX = RoundHostPosition(x + xyGxGy[index * 4]);
                const int pixelY = RoundHostPosition(y + xyGxGy[index * 4 + 1]);
                const int minX = std::max(0, pixelX - 1), maxX = std::min(context.width - 1, pixelX + 1);
                const int minY = std::max(0, pixelY - 1), maxY = std::min(context.height - 1, pixelY + 1);
                if (minX > maxX || minY > maxY) continue;
                // 3x3 이웃이 걸치는 타일 범위만 열거하여 같은 타일을 아홉 번 조회하지 않습니다.
                for (int row = minY / TileSize; row <= maxY / TileSize; ++row)
                for (int column = minX / TileSize; column <= maxX / TileSize; ++column)
                {
                    const int tile = row * context.tileColumns + column;
                    if (context.hostValidTiles[tile] != 0
                        || context.hostTileRequests[tile] == context.hostRequestGeneration) continue;
                    if (context.hostTileList.size() >= maximumTiles)
                        return Fail(error, capacity, MF_CUDA_OUT_OF_MEMORY, "Refinement sparse gray tile buffer limit is 128 MiB.");
                    context.hostTileRequests[tile] = context.hostRequestGeneration;
                    context.hostTileList.push_back(tile);
                }
            }
        }
        return MF_CUDA_SUCCESS;
    }

    int PrepareSparseGray(RefineContext& context, const unsigned char* gray, int stride,
        std::size_t bytes, const unsigned char*& packed, char* error, int capacity)
    {
        packed = nullptr;
        if (bytes == 0) return MF_CUDA_SUCCESS;
        if (bytes > MaximumPinnedGrayBytes)
            return Fail(error, capacity, MF_CUDA_OUT_OF_MEMORY, "Refinement sparse gray staging exceeds 128 MiB.");
        int result = ReserveGrayStaging(context, bytes, error, capacity);
        if (result != MF_CUDA_SUCCESS) return result;
        result = Reserve(context, context.packedGray, bytes, "Allocate refinement sparse gray tiles", error, capacity);
        if (result != MF_CUDA_SUCCESS) return result;
        if (context.pinnedGray == nullptr && context.pageableGrayCapacity < bytes)
        {
            // 고정 메모리를 사용할 수 없어도 필요한 타일만 모아 일반 메모리에서 전송합니다.
            context.pageableGray.reset();
            context.pageableGrayCapacity = 0;
            context.pageableGray.reset(new unsigned char[bytes]);
            context.pageableGrayCapacity = bytes;
        }
        unsigned char* destination = context.pinnedGray != nullptr ? context.pinnedGray : context.pageableGray.get();
        for (std::size_t slot = 0; slot < context.hostTileList.size(); ++slot)
        {
            const int tile = context.hostTileList[slot];
            const int left = (tile % context.tileColumns) * TileSize;
            const int top = (tile / context.tileColumns) * TileSize;
            unsigned char* patch = destination + slot * GrayTilePixels;
            const bool contiguousRow = left >= 2 && left + GrayTileSize - 2 <= context.width;
            int reflectedX[GrayTileSize];
            if (!contiguousRow)
                for (int column = 0; column < GrayTileSize; ++column)
                    reflectedX[column] = Reflect101(left + column - 2, context.width);
            for (int row = 0; row < GrayTileSize; ++row)
            {
                const int sourceY = Reflect101(top + row - 2, context.height);
                const unsigned char* sourceRow = gray + static_cast<std::size_t>(sourceY) * stride;
                unsigned char* targetRow = patch + row * GrayTileSize;
                if (contiguousRow) std::memcpy(targetRow, sourceRow + left - 2, GrayTileSize);
                else
                    for (int column = 0; column < GrayTileSize; ++column)
                        targetRow[column] = sourceRow[reflectedX[column]];
            }
        }
        packed = destination;
        return MF_CUDA_SUCCESS;
    }
}

int MF_CUDA_CALL mf_cuda_refine_create(void** output, char* deviceName, int deviceCapacity,
    char* error, int errorCapacity) noexcept
{
    if (!ValidTextBuffer(error, errorCapacity)) return MF_CUDA_INVALID_ARGUMENT;
    CopyText(error, errorCapacity, "");
    if (output == nullptr) return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Refinement context output is null.");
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
            std::snprintf(detail, sizeof(detail), "Get refinement devices: %s", cudaGetErrorString(last));
            return Fail(error, errorCapacity, MF_CUDA_UNAVAILABLE, detail);
        }
        if (count < 1) return Fail(error, errorCapacity, MF_CUDA_UNAVAILABLE, "No CUDA device is available for refinement.");
        std::unique_ptr<RefineContext> context(new RefineContext());
        for (int device = 0; device < count; ++device)
        {
            cudaDeviceProp properties = {};
            last = cudaGetDeviceProperties(&properties, device);
            if (last != cudaSuccess) { cudaGetLastError(); continue; }
            int mode = cudaComputeModeDefault;
            last = cudaDeviceGetAttribute(&mode, cudaDevAttrComputeMode, device);
            if (last != cudaSuccess) { cudaGetLastError(); continue; }
            if (mode == cudaComputeModeProhibited || properties.major < 2) continue;
            last = cudaSetDevice(device);
            if (last != cudaSuccess) { cudaGetLastError(); continue; }
            cudaFuncAttributes attributes = {};
            last = cudaFuncGetAttributes(&attributes, ScoreRefinement);
            if (last != cudaSuccess) { cudaGetLastError(); continue; }
            cudaStream_t stream = nullptr;
            last = cudaStreamCreateWithFlags(&stream, cudaStreamNonBlocking);
            if (last != cudaSuccess) { cudaGetLastError(); continue; }
            // 런타임의 장치 기본 컨텍스트는 공유하되 작업 stream과 버퍼는 별도로 소유합니다.
            context->device = device; context->stream = stream;
            PrepareTimingEvents(*context);
            CopyText(deviceName, deviceCapacity, properties.name);
            *output = context.release();
            return MF_CUDA_SUCCESS;
        }
        char detail[256] = {};
        std::snprintf(detail, sizeof(detail), "No compatible refinement device: %s", cudaGetErrorString(last));
        return Fail(error, errorCapacity, MF_CUDA_UNAVAILABLE, detail);
    }
    catch (const std::bad_alloc&)
    {
        return Fail(error, errorCapacity, MF_CUDA_OUT_OF_MEMORY, "Refinement context allocation failed.");
    }
    catch (...)
    {
        return Fail(error, errorCapacity, MF_CUDA_INTERNAL_ERROR, "Unexpected exception creating refinement context.");
    }
}

void MF_CUDA_CALL mf_cuda_refine_destroy(void* handle) noexcept
{
    try { delete static_cast<RefineContext*>(handle); }
    catch (...) {}
}

int MF_CUDA_CALL mf_cuda_refine_upload_gray(void* handle, const unsigned char* gray,
    int width, int height, int stride, char* error, int errorCapacity) noexcept
{
    const HostClock::time_point entered = HostClock::now();
    return WithContext(handle, error, errorCapacity, [&](RefineContext& context) -> int
    {
        CallTimings timings(context, 1, entered);
        const long long pixels = static_cast<long long>(width) * height;
        if (gray == nullptr || width <= 0 || height <= 0 || stride < width
            || pixels <= 0 || pixels > MF_CUDA_REFINE_MAX_GRAY_PIXELS)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Refinement gray dimensions, stride or pointer are invalid.");
        const int tileColumns = (width + TileSize - 1) / TileSize;
        const int tileRows = (height + TileSize - 1) / TileSize;
        const long long tiles = static_cast<long long>(tileColumns) * tileRows;
        if (tiles <= 0 || tiles > INT_MAX)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Refinement tile dimensions are invalid.");
        context.imageReady = false;
        context.sparseImage = false;
        context.sparseSource = nullptr;
        context.sparseStride = 0;
        context.hostValidTiles.clear();
        context.hostTileRequests.clear();
        context.hostTileList.clear();
        const int reserved = ReserveImage(context, static_cast<std::size_t>(pixels), static_cast<std::size_t>(tiles), error, errorCapacity);
        if (reserved != MF_CUDA_SUCCESS) return reserved;
        const std::size_t imageBytes = static_cast<std::size_t>(pixels);
        const int staged = ReserveGrayStaging(context, imageBytes, error, errorCapacity);
        if (staged != MF_CUDA_SUCCESS) return staged;
        const unsigned char* transferSource = gray;
        bool contiguousTransfer = stride == width;
        if (context.pinnedGray != nullptr)
        {
            // 고정 버퍼로 옮기는 CPU 복사 비용도 입력 검사·버퍼 준비 시간에 포함합니다.
            if (stride == width) std::memcpy(context.pinnedGray, gray, imageBytes);
            else
                for (int row = 0; row < height; ++row)
                    std::memcpy(context.pinnedGray + static_cast<std::size_t>(row) * width,
                        gray + static_cast<std::size_t>(row) * stride, static_cast<std::size_t>(width));
            transferSource = context.pinnedGray;
            contiguousTransfer = true;
        }
        timings.FinishPreparation();
        timings.Record(0);
        cudaError_t result = contiguousTransfer
            ? cudaMemcpyAsync(context.gray.data, transferSource, imageBytes, cudaMemcpyHostToDevice, context.stream)
            : cudaMemcpy2DAsync(context.gray.data, static_cast<std::size_t>(width), transferSource,
                static_cast<std::size_t>(stride), static_cast<std::size_t>(width), static_cast<std::size_t>(height),
                cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload refinement gray", error, errorCapacity);
        timings.Record(1);
        // 새 영상에는 기존 기울기를 사용하지 않습니다. 블러는 실제 요청 타일에서만 만듭니다.
        result = cudaMemsetAsync(context.validTiles.data, 0, static_cast<std::size_t>(tiles), context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Reset refinement valid tiles", error, errorCapacity);
        result = cudaMemsetAsync(context.requestedTiles.data, 0, static_cast<std::size_t>(tiles) * sizeof(unsigned int), context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Reset refinement requested tiles", error, errorCapacity);
        timings.Record(2);
        const HostClock::time_point waitStarted = HostClock::now();
        result = cudaStreamSynchronize(context.stream);
        context.lastTimings[7] = MillisecondsSince(waitStarted);
        if (result != cudaSuccess) return CudaFailure(context, result, "Synchronize refinement gray", error, errorCapacity);
        timings.ReadEvents(2);
        context.width = width; context.height = height;
        context.tileColumns = tileColumns; context.tileCount = static_cast<int>(tiles);
        context.imageReady = true;
        return MF_CUDA_SUCCESS;
    });
}

int MF_CUDA_CALL mf_cuda_refine_begin_sparse_gray(void* handle, int width, int height,
    char* error, int errorCapacity) noexcept
{
    const HostClock::time_point entered = HostClock::now();
    return WithContext(handle, error, errorCapacity, [&](RefineContext& context) -> int
    {
        CallTimings timings(context, 1, entered);
        const long long pixels = static_cast<long long>(width) * height;
        if (width <= 0 || height <= 0 || pixels <= 0 || pixels > MF_CUDA_REFINE_MAX_GRAY_PIXELS)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Sparse refinement gray dimensions are invalid.");
        const int tileColumns = (width + TileSize - 1) / TileSize;
        const int tileRows = (height + TileSize - 1) / TileSize;
        const long long tiles = static_cast<long long>(tileColumns) * tileRows;
        if (tiles <= 0 || tiles > INT_MAX)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Sparse refinement tile dimensions are invalid.");

        // 영상 크기가 같아도 새 프레임의 기울기를 혼동하지 않도록 매번 무효화합니다.
        context.imageReady = false;
        context.sparseImage = false;
        context.sparseSource = nullptr;
        context.sparseStride = 0;
        context.hostTileList.clear();
        context.hostRequestGeneration = 0;
        const int reserved = ReserveImage(context, static_cast<std::size_t>(pixels),
            static_cast<std::size_t>(tiles), error, errorCapacity, false);
        if (reserved != MF_CUDA_SUCCESS) return reserved;
        context.hostValidTiles.assign(static_cast<std::size_t>(tiles), 0);
        context.hostTileRequests.assign(static_cast<std::size_t>(tiles), 0U);
        timings.FinishPreparation();
        // 영상 전송 이벤트 구간은 비어 있으며 실제 픽셀 전송은 score 호출에서만 수행합니다.
        timings.Record(0);
        timings.Record(1);
        cudaError_t result = cudaMemsetAsync(context.validTiles.data, 0, static_cast<std::size_t>(tiles), context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Reset sparse refinement valid tiles", error, errorCapacity);
        timings.Record(2);
        const HostClock::time_point waitStarted = HostClock::now();
        result = cudaStreamSynchronize(context.stream);
        context.lastTimings[7] = MillisecondsSince(waitStarted);
        if (result != cudaSuccess) return CudaFailure(context, result, "Synchronize sparse refinement image", error, errorCapacity);
        timings.ReadEvents(2);
        context.width = width; context.height = height;
        context.tileColumns = tileColumns; context.tileCount = static_cast<int>(tiles);
        context.sparseImage = true;
        context.imageReady = true;
        return MF_CUDA_SUCCESS;
    });
}

int MF_CUDA_CALL mf_cuda_refine_score_sparse_gray(void* handle, const unsigned char* gray, int stride,
    const double* xyGxGy, int featureCount, const double* centerXY, const int* featureOffsets,
    const int* featureCounts, int queryCount, double* scores, int* newTiles,
    long long* uploadedPixels, char* error, int errorCapacity) noexcept
{
    const HostClock::time_point entered = HostClock::now();
    if (newTiles != nullptr) *newTiles = 0;
    if (uploadedPixels != nullptr) *uploadedPixels = 0;
    return WithContext(handle, error, errorCapacity, [&](RefineContext& context) -> int
    {
        CallTimings timings(context, 2, entered);
        if (!context.imageReady || !context.sparseImage)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_STATE, "Begin sparse refinement gray before sparse scoring.");
        if (gray == nullptr || stride < context.width || xyGxGy == nullptr || centerXY == nullptr
            || featureOffsets == nullptr || featureCounts == nullptr || scores == nullptr
            || newTiles == nullptr || uploadedPixels == nullptr || featureCount < 1
            || featureCount > MF_CUDA_REFINE_MAX_FEATURES || queryCount < 1 || queryCount > MF_CUDA_REFINE_MAX_QUERIES)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Sparse refinement pointers, stride or counts are invalid.");
        if (context.sparseSource != nullptr && (context.sparseSource != gray || context.sparseStride != stride))
            return Fail(error, errorCapacity, MF_CUDA_INVALID_STATE, "Begin sparse refinement again when the gray buffer changes.");
        for (int i = 0; i < featureCount * 4; ++i)
            if (!std::isfinite(xyGxGy[i]))
                return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Sparse refinement feature contains a non-finite value.");
        for (int query = 0; query < queryCount; ++query)
        {
            const int offset = featureOffsets[query], count = featureCounts[query];
            const double x = centerXY[query * 2], y = centerXY[query * 2 + 1];
            if (count < 1 || count > MF_CUDA_REFINE_MAX_QUERY_FEATURES || offset < 0 || offset > featureCount - count
                || !std::isfinite(x) || !std::isfinite(y))
                return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Sparse refinement query range or center is invalid.");
            for (int i = offset; i < offset + count; ++i)
                if (!SafeHostPosition(x + xyGxGy[i * 4]) || !SafeHostPosition(y + xyGxGy[i * 4 + 1]))
                    return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Rounded sparse refinement coordinates exceed integer bounds.");
        }
        int reserved = CollectSparseTiles(context, xyGxGy, centerXY, featureOffsets, featureCounts,
            queryCount, error, errorCapacity);
        if (reserved != MF_CUDA_SUCCESS) return reserved;
        reserved = ReserveQueries(context, featureCount, queryCount, error, errorCapacity);
        if (reserved != MF_CUDA_SUCCESS) return reserved;
        const std::size_t grayBytes = context.hostTileList.size() * GrayTilePixels;
        const unsigned char* packed = nullptr;
        reserved = PrepareSparseGray(context, gray, stride, grayBytes, packed, error, errorCapacity);
        if (reserved != MF_CUDA_SUCCESS) return reserved;
        const int pendingTiles = static_cast<int>(context.hostTileList.size());
        int* deviceTileCount = reinterpret_cast<int*>(context.results.data);
        int* deviceNumericStatus = deviceTileCount + 1;
        double* deviceScores = reinterpret_cast<double*>(context.results.data + ResultHeaderBytes);
        const std::size_t scoreBytes = static_cast<std::size_t>(queryCount) * sizeof(double);
        const int clearStatus = 0;
        std::memcpy(context.hostResults, &pendingTiles, sizeof(int));
        std::memcpy(context.hostResults + sizeof(int), &clearStatus, sizeof(int));
        timings.FinishPreparation();
        timings.Record(0);

        cudaError_t result;
        if (pendingTiles > 0)
        {
            result = cudaMemcpyAsync(context.packedGray.data, packed, grayBytes, cudaMemcpyHostToDevice, context.stream);
            if (result != cudaSuccess) return CudaFailure(context, result, "Upload sparse refinement gray tiles", error, errorCapacity);
            result = cudaMemcpyAsync(context.tileList.data, context.hostTileList.data(),
                context.hostTileList.size() * sizeof(int), cudaMemcpyHostToDevice, context.stream);
            if (result != cudaSuccess) return CudaFailure(context, result, "Upload sparse refinement tile list", error, errorCapacity);
        }
        result = cudaMemcpyAsync(context.features.data, xyGxGy,
            static_cast<std::size_t>(featureCount) * sizeof(RefineFeature), cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload sparse refinement features", error, errorCapacity);
        result = cudaMemcpyAsync(context.centers.data, centerXY,
            static_cast<std::size_t>(queryCount) * sizeof(double2), cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload sparse refinement centers", error, errorCapacity);
        result = cudaMemcpyAsync(context.offsets.data, featureOffsets,
            static_cast<std::size_t>(queryCount) * sizeof(int), cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload sparse refinement offsets", error, errorCapacity);
        result = cudaMemcpyAsync(context.counts.data, featureCounts,
            static_cast<std::size_t>(queryCount) * sizeof(int), cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload sparse refinement counts", error, errorCapacity);
        timings.Record(1);
        // 호스트가 고른 타일 수와 오류 상태를 함께 초기화하므로 목록 회수를 위한 왕복이 없습니다.
        result = cudaMemcpyAsync(context.results.data, context.hostResults, ResultHeaderBytes,
            cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Initialize sparse refinement result header", error, errorCapacity);
        timings.Record(2);
        if (pendingTiles > 0)
        {
            const int tileBlocks = std::min(pendingTiles, 1024);
            BuildGradientTiles<<<tileBlocks, Threads, 0, context.stream>>>(nullptr, context.packedGray.data,
                context.gradientX.data, context.gradientY.data, context.width, context.height, context.tileColumns,
                context.validTiles.data, context.tileList.data, deviceTileCount, deviceNumericStatus);
            result = cudaGetLastError();
            if (result != cudaSuccess) return CudaFailure(context, result, "Build sparse refinement gradient tiles", error, errorCapacity);
        }
        timings.Record(3);
        ScoreRefinement<<<queryCount, Threads, 0, context.stream>>>(context.features.data, context.centers.data,
            context.offsets.data, context.counts.data, context.gradientX.data, context.gradientY.data,
            context.validTiles.data, context.width, context.height, context.tileColumns, deviceScores, deviceNumericStatus);
        result = cudaGetLastError();
        if (result != cudaSuccess) return CudaFailure(context, result, "Score sparse refinement queries", error, errorCapacity);
        timings.Record(4);
        result = cudaMemcpyAsync(context.hostResults, context.results.data, ResultHeaderBytes + scoreBytes,
            cudaMemcpyDeviceToHost, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Read sparse refinement results", error, errorCapacity);
        timings.Record(5);
        const HostClock::time_point waitStarted = HostClock::now();
        result = cudaStreamSynchronize(context.stream);
        context.lastTimings[7] = MillisecondsSince(waitStarted);
        if (result != cudaSuccess) return CudaFailure(context, result, "Synchronize sparse refinement score", error, errorCapacity);
        int createdTiles = 0, numericStatus = 0;
        std::memcpy(&createdTiles, context.hostResults, sizeof(int));
        std::memcpy(&numericStatus, context.hostResults + sizeof(int), sizeof(int));
        if (numericStatus != 0 || createdTiles != pendingTiles)
        {
            context.faulted = true;
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Sparse refinement arithmetic or tile status is invalid.");
        }
        timings.ReadEvents(5);
        // 전체 배치 성공 뒤에만 재사용을 허용합니다. 실패한 중간 결과는 호스트 캐시에 남기지 않습니다.
        for (int tile : context.hostTileList) context.hostValidTiles[tile] = 1;
        context.sparseSource = gray;
        context.sparseStride = stride;
        std::memcpy(scores, context.hostResults + ResultHeaderBytes, scoreBytes);
        *newTiles = createdTiles;
        *uploadedPixels = static_cast<long long>(grayBytes);
        return MF_CUDA_SUCCESS;
    });
}

int MF_CUDA_CALL mf_cuda_refine_score(void* handle, const double* xyGxGy, int featureCount,
    const double* centerXY, const int* featureOffsets, const int* featureCounts, int queryCount,
    double* scores, int* newTiles, char* error, int errorCapacity) noexcept
{
    const HostClock::time_point entered = HostClock::now();
    if (newTiles != nullptr) *newTiles = 0;
    return WithContext(handle, error, errorCapacity, [&](RefineContext& context) -> int
    {
        CallTimings timings(context, 2, entered);
        if (!context.imageReady || context.sparseImage)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_STATE, "Upload refinement gray before scoring.");
        if (xyGxGy == nullptr || centerXY == nullptr || featureOffsets == nullptr || featureCounts == nullptr
            || scores == nullptr || newTiles == nullptr || featureCount < 1 || featureCount > MF_CUDA_REFINE_MAX_FEATURES
            || queryCount < 1 || queryCount > MF_CUDA_REFINE_MAX_QUERIES)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Refinement counts or pointers are invalid.");
        for (int i = 0; i < featureCount * 4; ++i)
            if (!std::isfinite(xyGxGy[i]))
                return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Refinement feature contains a non-finite value.");
        for (int query = 0; query < queryCount; ++query)
        {
            const int offset = featureOffsets[query], count = featureCounts[query];
            const double x = centerXY[query * 2], y = centerXY[query * 2 + 1];
            if (count < 1 || count > MF_CUDA_REFINE_MAX_QUERY_FEATURES || offset < 0 || offset > featureCount - count
                || !std::isfinite(x) || !std::isfinite(y))
                return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Refinement query range or center is invalid.");
            for (int i = offset; i < offset + count; ++i)
                if (!SafeHostPosition(x + xyGxGy[i * 4]) || !SafeHostPosition(y + xyGxGy[i * 4 + 1]))
                    return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Rounded refinement coordinates exceed integer bounds.");
        }
        const int reserved = ReserveQueries(context, featureCount, queryCount, error, errorCapacity);
        if (reserved != MF_CUDA_SUCCESS) return reserved;
        int* deviceTileCount = reinterpret_cast<int*>(context.results.data);
        int* deviceNumericStatus = deviceTileCount + 1;
        double* deviceScores = reinterpret_cast<double*>(context.results.data + ResultHeaderBytes);
        const std::size_t scoreBytes = static_cast<std::size_t>(queryCount) * sizeof(double);
        timings.FinishPreparation();
        timings.Record(0);
        cudaError_t result = cudaMemcpyAsync(context.features.data, xyGxGy,
            static_cast<std::size_t>(featureCount) * sizeof(RefineFeature), cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload refinement features", error, errorCapacity);
        result = cudaMemcpyAsync(context.centers.data, centerXY, static_cast<std::size_t>(queryCount) * sizeof(double2), cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload refinement centers", error, errorCapacity);
        result = cudaMemcpyAsync(context.offsets.data, featureOffsets, static_cast<std::size_t>(queryCount) * sizeof(int), cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload refinement offsets", error, errorCapacity);
        result = cudaMemcpyAsync(context.counts.data, featureCounts, static_cast<std::size_t>(queryCount) * sizeof(int), cudaMemcpyHostToDevice, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Upload refinement counts", error, errorCapacity);
        timings.Record(1);
        result = cudaMemsetAsync(context.results.data, 0, ResultHeaderBytes, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Reset refinement result header", error, errorCapacity);

        MarkRequiredTiles<<<queryCount, Threads, 0, context.stream>>>(context.features.data, context.centers.data,
            context.offsets.data, context.counts.data, context.width, context.height, context.tileColumns, context.tileCount,
            context.validTiles.data, context.requestedTiles.data, context.tileList.data, deviceTileCount, deviceNumericStatus);
        result = cudaGetLastError();
        if (result != cudaSuccess) return CudaFailure(context, result, "Mark refinement tiles", error, errorCapacity);
        timings.Record(2);
        const int tileBlocks = std::min(context.tileCount, 1024);
        BuildGradientTiles<<<tileBlocks, Threads, 0, context.stream>>>(context.gray.data, nullptr, context.gradientX.data,
            context.gradientY.data, context.width, context.height, context.tileColumns, context.validTiles.data,
            context.tileList.data, deviceTileCount, deviceNumericStatus);
        result = cudaGetLastError();
        if (result != cudaSuccess) return CudaFailure(context, result, "Build refinement gradient tiles", error, errorCapacity);
        timings.Record(3);
        ScoreRefinement<<<queryCount, Threads, 0, context.stream>>>(context.features.data, context.centers.data,
            context.offsets.data, context.counts.data, context.gradientX.data, context.gradientY.data,
            context.validTiles.data, context.width, context.height, context.tileColumns, deviceScores, deviceNumericStatus);
        result = cudaGetLastError();
        if (result != cudaSuccess) return CudaFailure(context, result, "Score refinement queries", error, errorCapacity);
        timings.Record(4);

        // 점수·타일 수·수치 상태를 한 번에 회수하고 완료 후 호출자의 출력으로 복사합니다.
        result = cudaMemcpyAsync(context.hostResults, context.results.data, ResultHeaderBytes + scoreBytes,
            cudaMemcpyDeviceToHost, context.stream);
        if (result != cudaSuccess) return CudaFailure(context, result, "Read refinement results", error, errorCapacity);
        timings.Record(5);
        const HostClock::time_point waitStarted = HostClock::now();
        result = cudaStreamSynchronize(context.stream);
        context.lastTimings[7] = MillisecondsSince(waitStarted);
        if (result != cudaSuccess) return CudaFailure(context, result, "Synchronize refinement score", error, errorCapacity);
        int createdTiles = 0, numericStatus = 0;
        std::memcpy(&createdTiles, context.hostResults, sizeof(int));
        std::memcpy(&numericStatus, context.hostResults + sizeof(int), sizeof(int));
        if (numericStatus != 0 || createdTiles < 0 || createdTiles > context.tileCount)
        {
            context.faulted = true;
            return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Refinement arithmetic or tile status is invalid.");
        }
        timings.ReadEvents(5);
        std::memcpy(scores, context.hostResults + ResultHeaderBytes, scoreBytes);
        *newTiles = createdTiles;
        return MF_CUDA_SUCCESS;
    });
}

int MF_CUDA_CALL mf_cuda_refine_last_timings(void* handle, double* values, int valueCount,
    char* error, int errorCapacity) noexcept
{
    if (!ValidTextBuffer(error, errorCapacity)) return MF_CUDA_INVALID_ARGUMENT;
    CopyText(error, errorCapacity, "");
    if (handle == nullptr || values == nullptr || valueCount < TimingValueCount)
        return Fail(error, errorCapacity, MF_CUDA_INVALID_ARGUMENT, "Refinement timing buffer requires at least 10 doubles.");
    RefineContext& context = *static_cast<RefineContext*>(handle);
    try
    {
        std::lock_guard<std::mutex> lock(context.mutex);
        // 진단 조회 오류는 장치 컨텍스트를 실패 상태로 바꾸지 않습니다.
        const cudaError_t selected = cudaSetDevice(context.device);
        if (selected != cudaSuccess)
            return Fail(error, errorCapacity, MF_CUDA_RUNTIME_ERROR, "Could not select device for refinement timing query.");
        if (context.lastTimings[0] == 0.0)
            return Fail(error, errorCapacity, MF_CUDA_INVALID_STATE, "No refinement operation timing is available.");
        std::copy_n(context.lastTimings, TimingValueCount, values);
        return MF_CUDA_SUCCESS;
    }
    catch (...)
    {
        return Fail(error, errorCapacity, MF_CUDA_INTERNAL_ERROR, "Could not read refinement timings.");
    }
}
