#pragma once

#if !defined(_WIN32) || !defined(_WIN64)
#error This backend requires Windows x64.
#endif

#if defined(MF_CUDA_EXPORTS)
#define MF_CUDA_API __declspec(dllexport)
#else
#define MF_CUDA_API __declspec(dllimport)
#endif
#define MF_CUDA_CALL __cdecl

#ifdef __cplusplus
#define MF_CUDA_NOEXCEPT noexcept
extern "C" {
#else
#define MF_CUDA_NOEXCEPT
#endif

enum MfCudaLimits
{
    MF_CUDA_MAX_FEATURES = 256,
    MF_CUDA_MAX_POSITIONS = 4096,
    MF_CUDA_MAX_GRADIENT_PIXELS = 8388608,
    MF_CUDA_MAX_CACHED_POSES = 128
};

enum MfCudaResult
{
    MF_CUDA_SUCCESS = 0,
    MF_CUDA_INVALID_ARGUMENT = 1,
    MF_CUDA_UNAVAILABLE = 2,
    MF_CUDA_OUT_OF_MEMORY = 3,
    MF_CUDA_RUNTIME_ERROR = 4,
    MF_CUDA_INVALID_STATE = 5,
    MF_CUDA_INTERNAL_ERROR = 6
};

enum MfCudaScoreStatus
{
    MF_CUDA_ELIGIBLE = 0,
    MF_CUDA_PROPOSAL_SCORE = 1,
    MF_CUDA_COARSE_SCORE = 2,
    MF_CUDA_CANDIDATE_SCORE_BOUND = 3
};

enum MfCudaRefineLimits
{
    MF_CUDA_REFINE_MAX_GRAY_PIXELS = 134217728,
    MF_CUDA_REFINE_MAX_QUERIES = 4096,
    MF_CUDA_REFINE_MAX_FEATURES = 1048576,
    MF_CUDA_REFINE_MAX_QUERY_FEATURES = 256,
    MF_CUDA_REFINE_TILE_SIZE = 32,
    MF_CUDA_REFINE_TIMING_VALUE_COUNT = 10
};

MF_CUDA_API int MF_CUDA_CALL mf_cuda_abi_version(void) MF_CUDA_NOEXCEPT;
MF_CUDA_API int MF_CUDA_CALL mf_cuda_create(
    void** context, char* deviceName, int deviceCapacity, char* error, int errorCapacity) MF_CUDA_NOEXCEPT;
MF_CUDA_API void MF_CUDA_CALL mf_cuda_destroy(void* context) MF_CUDA_NOEXCEPT;
MF_CUDA_API int MF_CUDA_CALL mf_cuda_upload_gradient(
    void* context, const float* gx, const float* gy, int width, int height, int offsetX, int offsetY,
    char* error, int errorCapacity) MF_CUDA_NOEXCEPT;
MF_CUDA_API int MF_CUDA_CALL mf_cuda_prepare_features(
    void* context, const double* xyGxGy, int featureCount, char* error, int errorCapacity) MF_CUDA_NOEXCEPT;
// ABI 1의 선택 확장입니다. 성공 시 cacheHit은 기존 장치 특징 재사용이면 1, 새 전송이면 0입니다.
MF_CUDA_API int MF_CUDA_CALL mf_cuda_prepare_features_cached(
    void* context, const double* xyGxGy, int featureCount, int* cacheHit,
    char* error, int errorCapacity) MF_CUDA_NOEXCEPT;
MF_CUDA_API int MF_CUDA_CALL mf_cuda_score(
    void* context, const int* xy, int positionCount, int proposalCount, double proposalCutoff,
    double fullCutoff, double retainedCutoff, double* scores, int* statuses,
    char* error, int errorCapacity) MF_CUDA_NOEXCEPT;

// 정밀화는 별도 컨텍스트를 사용하는 ABI 1의 선택 확장이며 기존 초기 검색과 독립적입니다.
MF_CUDA_API int MF_CUDA_CALL mf_cuda_refine_create(
    void** context, char* deviceName, int deviceCapacity, char* error, int errorCapacity) MF_CUDA_NOEXCEPT;
MF_CUDA_API void MF_CUDA_CALL mf_cuda_refine_destroy(void* context) MF_CUDA_NOEXCEPT;
MF_CUDA_API int MF_CUDA_CALL mf_cuda_refine_upload_gray(
    void* context, const unsigned char* gray, int width, int height, int stride,
    char* error, int errorCapacity) MF_CUDA_NOEXCEPT;
// offsets는 특징 묶음 인덱스이며 newTiles는 이번 호출에서 생성한 타일 수 한 개를 받습니다.
MF_CUDA_API int MF_CUDA_CALL mf_cuda_refine_score(
    void* context, const double* xyGxGy, int featureCount, const double* centerXY,
    const int* featureOffsets, const int* featureCounts, int queryCount, double* scores,
    int* newTiles, char* error, int errorCapacity) MF_CUDA_NOEXCEPT;
// ABI 1의 선택 확장입니다. 영상/ROI/레벨 또는 픽셀 내용이 바뀔 때마다 begin을 호출합니다.
// 전체 회색조 영상은 전송하지 않고 영상 크기와 타일 캐시만 초기화합니다.
MF_CUDA_API int MF_CUDA_CALL mf_cuda_refine_begin_sparse_gray(
    void* context, int width, int height, char* error, int errorCapacity) MF_CUDA_NOEXCEPT;
// begin 이후 같은 영상 메모리와 stride를 유지하며 호출 완료까지 입력 메모리를 유효하게 보관합니다.
// 필요한 32x32 기울기 타일마다 필터 여백을 포함한 36x36 회색조 픽셀만 전송합니다.
// uploadedPixels는 이번 성공 호출의 실제 회색조 전송 픽셀 수이며 여백/타일 간 중복을 포함합니다.
// 기존 전체 영상 upload/score와 혼용하지 않습니다. 실패하면 기존 CPU 대체 경로를 사용합니다.
MF_CUDA_API int MF_CUDA_CALL mf_cuda_refine_score_sparse_gray(
    void* context, const unsigned char* gray, int stride, const double* xyGxGy, int featureCount,
    const double* centerXY, const int* featureOffsets, const int* featureCounts, int queryCount,
    double* scores, int* newTiles, long long* uploadedPixels, char* error, int errorCapacity) MF_CUDA_NOEXCEPT;
// 최근 upload/score의 진단값 10개를 반환합니다. 조회 실패는 검색 성공 여부와 별개입니다.
MF_CUDA_API int MF_CUDA_CALL mf_cuda_refine_last_timings(
    void* context, double* values, int valueCount, char* error, int errorCapacity) MF_CUDA_NOEXCEPT;

#ifdef __cplusplus
}
#endif
