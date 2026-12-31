rem echo OFF
rem set /p YN=Do you want to back up to a compressed file(Y)?
rem if /i "%YN%" NEQ "Y" exit

@echo off
setlocal enabledelayedexpansion

rem 날짜 정보를 가져오기
::for /f "tokens=2 delims==" %%I in ('"wmic os get localdatetime /value"') do set "datetime=%%I"
::echo %datetime%

rem yyyy-mm-dd 형식으로 날짜를 출력
::set "year=!datetime:~2,2!"
::set "month=!datetime:~4,2!"
::set "day=!datetime:~6,2!"

::echo %year%%month%%day%

chcp 65001 > nul

:: PowerShell을 이용해 YYYYMMDD 포맷으로 날짜를 바로 변환해 가져옵니다.
for /f %%a in ('powershell -Command "Get-Date -Format 'yyyyMMdd'"') do (
    set YYMMDD=%%a
)

echo 추출된 날짜: %YYMMDD%

::SET YYMMDD=%year%%month%%day%

SET HH=%TIME:~0,2%
SET mm=%TIME:~3,2%
SET ss=%TIME:~6,2%
SET HHmmss=%HH%%mm%%ss%

rem %YYMMDD%
FOR /L %%i IN (0,1,9) DO (	CALL :_CHECK_HH_LENGTH %%i )

SET PROJECT_NAME=VISION
SET TARGET_DIR=.
SET OUT_DIR=..\\
SET FILE_NAME=%PROJECT_NAME%_%YYMMDD%_%HH%H_%COMPUTERNAME%

TITLE %FILE_NAME%
SET MAX=10

SET ZIP_FILE_NAME=%OUT_DIR%%FILE_NAME%_1
FOR /L %%i IN (1,1,2) DO (	CALL :_CHECK_NAME %%i )

@PAUSE
EXIT

:_CHECK_HH_LENGTH
if %HH%== %~1 SET HH=0%~1
EXIT /b 

:_CHECK_NAME
SET ZIP_FILE_NAME=%OUT_DIR%%FILE_NAME%_%~1
IF NOT EXIST %ZIP_FILE_NAME%.zip GOTO _START_SAVE
EXIT /b  

:_START_SAVE
ECHO BACKUP START... %ZIP_FILE_NAME%
"%~dp0zip.exe" -r -e %ZIP_FILE_NAME%.zip %TARGET_DIR% -x DLL/* -x bin/* -x */bin/* -x */obj/* 
rem @pause
EXIT
EXIT /b  

