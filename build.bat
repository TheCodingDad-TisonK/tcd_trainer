@echo off
setlocal EnableExtensions EnableDelayedExpansion
cd /d "%~dp0"

set "PROJECT=src\mc5_tainerv2\mc5_tainerv2.csproj"
set "BUILDDIR=%~dp0build\plugin"
set "DISTDIR=%~dp0dist\mc5_tainerv2"

echo [1/4] Checking prerequisites...
where dotnet >nul 2>&1
if errorlevel 1 (
  echo [ERROR] dotnet SDK was not found on PATH. Install .NET SDK 8.0 and retry.
  exit /b 1
)
if not exist "%PROJECT%" (
  echo [ERROR] Project not found: %PROJECT%
  exit /b 1
)

echo [2/4] Cleaning previous output...
if exist "%BUILDDIR%" rmdir /s /q "%BUILDDIR%"
if exist "%DISTDIR%" rmdir /s /q "%DISTDIR%"
mkdir "%BUILDDIR%" 2>nul
mkdir "%DISTDIR%" 2>nul

echo [3/4] Restoring and building Release (win-x64)...
dotnet restore "%PROJECT%" -p:RuntimeIdentifier=win-x64
if errorlevel 1 (
  echo [ERROR] NuGet restore failed.
  exit /b 1
)
dotnet build "%PROJECT%" -c Release -r win-x64 --self-contained false -o "%BUILDDIR%" --no-restore
if errorlevel 1 (
  echo [ERROR] Build failed.
  exit /b 1
)

echo [4/4] Copying plugin output to %DISTDIR%
for %%F in ("%BUILDDIR%\*.dll") do copy /Y "%%F" "%DISTDIR%\" >nul
for %%F in ("%BUILDDIR%\*.exe") do copy /Y "%%F" "%DISTDIR%\" >nul
for %%F in ("%BUILDDIR%\*.json") do copy /Y "%%F" "%DISTDIR%\" >nul
if exist "artifacts\trainer-artwork.png" copy /Y "artifacts\trainer-artwork.png" "%DISTDIR%\" >nul

echo.
echo Done. Plugin output: %DISTDIR%
echo.
endlocal
