@echo off
setlocal EnableExtensions DisableDelayedExpansion
set "MF_ORIGINAL_CODEPAGE="
for /f "tokens=2 delims=:" %%C in ('chcp') do for %%P in (%%C) do set "MF_ORIGINAL_CODEPAGE=%%P"
chcp 65001 >nul
call :MF_BUILD
set "MF_SCRIPT_EXIT=%ERRORLEVEL%"
if defined MF_ORIGINAL_CODEPAGE chcp %MF_ORIGINAL_CODEPAGE% >nul
endlocal & exit /b %MF_SCRIPT_EXIT%

:MF_BUILD
rem 한국어 주석을 읽기 전에 UTF-8 코드페이지로 전환하고 종료할 때 기존 코드페이지를 복원합니다.
rem 스크립트 위치로 경로를 계산하여 호출한 폴더와 관계없이 같은 빌드 폴더를 사용합니다.
for %%I in ("%~dp0.") do set "MF_NATIVE_SOURCE=%%~fI"
for %%I in ("%~dp0..") do set "MF_WORKSPACE_ROOT=%%~fI"
if not defined VSROOT set "VSROOT=C:\Program Files\Microsoft Visual Studio\18\Professional"
if not defined CUDA_TOOLKIT_ROOT set "CUDA_TOOLKIT_ROOT=%MF_WORKSPACE_ROOT%\build\cuda-toolchain\cuda-13.2"
for %%I in ("%CUDA_TOOLKIT_ROOT%\.") do set "CUDA_TOOLKIT_ROOT=%%~fI"

set "MF_VSDEVCMD=%VSROOT%\Common7\Tools\VsDevCmd.bat"
set "MF_CMAKE_EXE=%VSROOT%\Common7\IDE\CommonExtensions\Microsoft\CMake\CMake\bin\cmake.exe"
set "MF_NINJA_EXE=%VSROOT%\Common7\IDE\CommonExtensions\Microsoft\CMake\Ninja\ninja.exe"
set "MF_NVCC_EXE=%CUDA_TOOLKIT_ROOT%\bin\nvcc.exe"
set "MF_BUILD_DIR=%MF_WORKSPACE_ROOT%\build\cuda-native-vs2026-14.50"

if not exist "%MF_VSDEVCMD%" (
    echo [ERROR] Visual Studio 2026 developer environment was not found: "%MF_VSDEVCMD%"
    exit /b 1
)
if not exist "%MF_CMAKE_EXE%" (
    echo [ERROR] Install the Visual Studio CMake tools: "%MF_CMAKE_EXE%"
    exit /b 1
)
if not exist "%MF_NINJA_EXE%" (
    echo [ERROR] Visual Studio Ninja was not found: "%MF_NINJA_EXE%"
    exit /b 1
)
if not exist "%MF_NVCC_EXE%" (
    echo [ERROR] CUDA Toolkit 13.2.2 was not found: "%MF_NVCC_EXE%"
    exit /b 1
)

rem 최신 14.52에서 발생한 CUDA 컴파일러 충돌을 피하도록 VS 2026의 14.50 도구셋을 선택합니다.
call "%MF_VSDEVCMD%" -no_logo -arch=x64 -host_arch=x64 -vcvars_ver=14.50
set "MF_VS_ENV_EXIT=%ERRORLEVEL%"
chcp 65001 >nul
if not "%MF_VS_ENV_EXIT%"=="0" (
    echo [ERROR] Visual Studio developer environment initialization failed.
    exit /b %MF_VS_ENV_EXIT%
)

rem 요청한 도구셋이 없거나 다른 버전으로 대체되면 빌드를 중단합니다.
if not defined VCToolsVersion (
    echo [ERROR] MSVC 14.50 was not selected. Install the VS 2026 MSVC 14.50 x64 build tools.
    exit /b 1
)
if not "%VCToolsVersion:~0,5%"=="14.50" (
    echo [ERROR] MSVC 14.50 is required. Selected version: "%VCToolsVersion%"
    exit /b 1
)
if not defined VCToolsInstallDir (
    echo [ERROR] The MSVC 14.50 tools directory was not initialized.
    exit /b 1
)
for %%I in ("%VCToolsInstallDir%bin\Hostx64\x64\cl.exe") do set "MF_EXPECTED_HOST_COMPILER=%%~fI"
if not exist "%MF_EXPECTED_HOST_COMPILER%" (
    echo [ERROR] MSVC 14.50 x64 compiler was not found: "%MF_EXPECTED_HOST_COMPILER%"
    exit /b 1
)
set "MF_HOST_COMPILER="
for /f "delims=" %%I in ('where cl.exe 2^>nul') do if not defined MF_HOST_COMPILER set "MF_HOST_COMPILER=%%~fI"
if not defined MF_HOST_COMPILER (
    echo [ERROR] MSVC cl.exe was not found. Install the VS 2026 MSVC 14.50 x64 build tools.
    exit /b 1
)
if /i not "%MF_HOST_COMPILER%"=="%MF_EXPECTED_HOST_COMPILER%" (
    echo [ERROR] The active compiler does not match the selected MSVC 14.50 x64 compiler.
    echo [ERROR] Active compiler: "%MF_HOST_COMPILER%"
    exit /b 1
)

rem CMake의 컴파일러 식별 단계부터 UTF-8을 적용하며 기존 옵션과 호출자 환경은 보존합니다.
set "_CL_=%_CL_% /utf-8"

rem 기존 드라이버에서 새 PTX의 즉석 컴파일에 의존하지 않도록 SM 120 기계코드만 만듭니다.
rem 줄 연결 문자에 의존하지 않도록 구성 명령은 한 줄로 기록합니다.
"%MF_CMAKE_EXE%" -S "%MF_NATIVE_SOURCE%" -B "%MF_BUILD_DIR%" -G Ninja "-DCMAKE_BUILD_TYPE=Release" "-DCMAKE_TRY_COMPILE_CONFIGURATION=Release" "-DCMAKE_CXX_COMPILER=%MF_HOST_COMPILER%" "-DCMAKE_CUDA_HOST_COMPILER=%MF_HOST_COMPILER%" "-DCMAKE_CUDA_COMPILER=%MF_NVCC_EXE%" "-DCUDAToolkit_ROOT=%CUDA_TOOLKIT_ROOT%" "-DCMAKE_CUDA_ARCHITECTURES=120-real" "-DCMAKE_MAKE_PROGRAM=%MF_NINJA_EXE%"
set "MF_CONFIGURE_EXIT=%ERRORLEVEL%"
if not "%MF_CONFIGURE_EXIT%"=="0" (
    echo [ERROR] CMake configuration failed.
    exit /b %MF_CONFIGURE_EXIT%
)

rem 네이티브 DLL만 빌드하며 검사 프로그램 실행이나 검색 성능 시험은 수행하지 않습니다.
"%MF_CMAKE_EXE%" --build "%MF_BUILD_DIR%" --config Release
set "MF_BUILD_EXIT=%ERRORLEVEL%"
if not "%MF_BUILD_EXIT%"=="0" (
    echo [ERROR] Native CUDA build failed.
    exit /b %MF_BUILD_EXIT%
)

echo [OK] Native CUDA DLL build completed.
echo [OUTPUT] "%MF_WORKSPACE_ROOT%\artifacts\x64\Drv.OpenCv.Cuda.Native.dll"
exit /b 0
