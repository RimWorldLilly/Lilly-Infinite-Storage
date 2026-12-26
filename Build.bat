@echo off
setlocal
cd /d "%~dp0"

where dotnet >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK 10 or newer is required.
    exit /b 1
)

for /f "tokens=1 delims=." %%V in ('dotnet --version') do set "SDK_MAJOR=%%V"
if not defined SDK_MAJOR (
    echo ERROR: Could not determine the installed .NET SDK version.
    exit /b 1
)
if %SDK_MAJOR% LSS 10 (
    echo ERROR: .NET SDK 10 or newer is required.
    exit /b 1
)

rem Paths are relative to this mod root.
set "GAME_ROOT=..\.."
set "HARMONY_PATH=%GAME_ROOT%\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"

if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (
    echo ERROR: Could not find "%GAME_ROOT%\Assembly-CSharp.dll".
    exit /b 1
)
if not exist "%GAME_ROOT%\UnityStubs.dll" (
    echo ERROR: Could not find "%GAME_ROOT%\UnityStubs.dll".
    exit /b 1
)
if not exist "%HARMONY_PATH%" (
    echo ERROR: Could not find "%HARMONY_PATH%".
    exit /b 1
)

dotnet build "Source\Mod.csproj" --configuration Release --nologo
set "BUILD_EXIT_CODE=%ERRORLEVEL%"
if "%BUILD_EXIT_CODE%"=="0" (
    if not exist "Assemblies\Lilly.InfiniteStorage.dll" (
        echo ERROR: Build succeeded but the expected DLL was not created.
        set "BUILD_EXIT_CODE=1"
    ) else (
        echo.
        echo Build succeeded: "Assemblies\Lilly.InfiniteStorage.dll"
    )
)

if not "%BUILD_EXIT_CODE%"=="0" echo Build failed with exit code %BUILD_EXIT_CODE%.
exit /b %BUILD_EXIT_CODE%
