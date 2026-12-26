@echo off
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Tools\Validate-Mod.ps1"
exit /b %ERRORLEVEL%
