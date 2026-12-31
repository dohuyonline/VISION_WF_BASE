cmake_minimum_required(VERSION 3.24)

# 기본 대상은 RTX 50 계열의 SM 120이며 필요하면 구성 시 아키텍처 목록을 지정합니다.
if(NOT DEFINED CMAKE_CUDA_ARCHITECTURES)
    set(CMAKE_CUDA_ARCHITECTURES 120 CACHE STRING "CUDA 대상 아키텍처")
endif()
project(ModelFinderCudaNative LANGUAGES CXX CUDA)

if(NOT WIN32 OR NOT CMAKE_SIZEOF_VOID_P EQUAL 8)
    message(FATAL_ERROR "Drv.OpenCv.Cuda.Native requires Windows x64.")
endif()
if(NOT MSVC OR NOT CMAKE_CUDA_COMPILER_ID STREQUAL "NVIDIA")
    message(FATAL_ERROR "Use a supported MSVC host compiler and NVIDIA CUDA Toolkit.")
endif()
# 중첩 분기에서 잘못된 값을 만들 수 있는 컴파일러 결함이 수정된 버전부터 허용합니다.
if(CMAKE_CUDA_COMPILER_VERSION VERSION_LESS "13.2.86")
    message(FATAL_ERROR "CUDA Toolkit 13.2 Update 2 (nvcc 13.2.86) or newer is required.")
endif()

set(MF_CUDA_OUTPUT_DIRECTORY "${CMAKE_CURRENT_SOURCE_DIR}/../artifacts/x64" CACHE PATH "네이티브 DLL 출력 폴더")
add_library(Drv.OpenCv.Cuda.Native SHARED model_finder_cuda.cu model_finder_cuda_refine.cu model_finder_cuda.h)
target_compile_definitions(Drv.OpenCv.Cuda.Native PRIVATE MF_CUDA_EXPORTS NOMINMAX WIN32_LEAN_AND_MEAN)
target_compile_options(Drv.OpenCv.Cuda.Native PRIVATE
    "$<$<COMPILE_LANGUAGE:CUDA>:--fmad=false;--prec-div=true;--prec-sqrt=true;-Xcompiler=/fp:precise;-Xcompiler=/utf-8>")
set_target_properties(Drv.OpenCv.Cuda.Native PROPERTIES
    PREFIX ""
    OUTPUT_NAME "Drv.OpenCv.Cuda.Native"
    CXX_STANDARD 17
    CXX_STANDARD_REQUIRED ON
    CXX_EXTENSIONS OFF
    CUDA_STANDARD 17
    CUDA_STANDARD_REQUIRED ON
    CUDA_EXTENSIONS OFF
    CUDA_ARCHITECTURES "${CMAKE_CUDA_ARCHITECTURES}"
    CUDA_RUNTIME_LIBRARY Static
    CUDA_SEPARABLE_COMPILATION OFF
    MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>"
    RUNTIME_OUTPUT_DIRECTORY "${MF_CUDA_OUTPUT_DIRECTORY}"
    LIBRARY_OUTPUT_DIRECTORY "${MF_CUDA_OUTPUT_DIRECTORY}"
    ARCHIVE_OUTPUT_DIRECTORY "${CMAKE_CURRENT_BINARY_DIR}/lib")

# Visual Studio 구성별 하위 폴더를 붙이지 않아 관리 프로젝트의 선택적 복사 위치와 맞춥니다.
foreach(configuration DEBUG RELEASE RELWITHDEBINFO MINSIZEREL)
    set_target_properties(Drv.OpenCv.Cuda.Native PROPERTIES
        RUNTIME_OUTPUT_DIRECTORY_${configuration} "${MF_CUDA_OUTPUT_DIRECTORY}"
        LIBRARY_OUTPUT_DIRECTORY_${configuration} "${MF_CUDA_OUTPUT_DIRECTORY}")
endforeach()

# cmake --install의 --prefix로 실행 파일 폴더나 배포 준비 폴더를 지정할 수 있습니다.
install(TARGETS Drv.OpenCv.Cuda.Native RUNTIME DESTINATION ".")

