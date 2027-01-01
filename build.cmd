@echo off
setlocal
cd /d "%~dp0"
set "compiler=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%compiler%" (
    echo Requires 64-bit Windows and .NET Framework 4.x
    exit /b 1
)
if not exist build mkdir build
set "opts=/nologo /unsafe /optimize /platform:x64 /codepage:65001 /warnaserror"
"%compiler%" %opts% /out:build\Checks.exe /main:Checks src\*.cs tests\Checks.cs || exit /b 1
build\Checks.exe || exit /b 1
"%compiler%" %opts% /target:winexe /win32icon:assets\Fishing.ico /out:build\NieR-Fishing.exe src\*.cs || exit /b 1
echo Built build\NieR-Fishing.exe

