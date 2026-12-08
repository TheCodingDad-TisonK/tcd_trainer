@echo off
setlocal
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "tests\smoke_test.ps1"
exit /b %ERRORLEVEL%
