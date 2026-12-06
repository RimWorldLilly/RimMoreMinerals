@echo off
setlocal
cd /d "%~dp0"

rem Paths are relative to this Build.bat file (the mod root).
set "GAME_ROOT=..\.."
set "HARMONY_PATH=%GAME_ROOT%\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"

if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (
    echo ERROR: RimWorld 1.7 Assembly-CSharp.dll was not found:
    echo        "%GAME_ROOT%\Assembly-CSharp.dll"
    exit /b 1
)

if not exist "%GAME_ROOT%\UnityStubs.dll" (
    echo ERROR: RimWorld 1.7 UnityStubs.dll was not found:
    echo        "%GAME_ROOT%\UnityStubs.dll"
    exit /b 1
)

if not exist "%HARMONY_PATH%" (
    echo ERROR: Harmony 3.0 for RimWorld 1.7 was not found:
    echo        "%HARMONY_PATH%"
    exit /b 1
)

if not exist "Source\MineraisEMeteoros.csproj" (
    echo ERROR: Source\MineraisEMeteoros.csproj was not found.
    exit /b 1
)

rem The project computes its own paths from MSBuildProjectDirectory.
rem Do not pass the relative GAME_ROOT/HARMONY_PATH variables as MSBuild properties.
dotnet build "Source\MineraisEMeteoros.csproj" --configuration Release --nologo
if errorlevel 1 (
    echo.
    echo Build failed.
    exit /b 1
)

echo.
echo Build succeeded: Assemblies\MineraisEMeteoros.dll
exit /b 0
