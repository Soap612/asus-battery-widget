@echo off
set CSC_PATH=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC_PATH%" (
    echo Error: Visual C# Compiler not found at %CSC_PATH%
    pause
    exit /b 1
)

echo Compiling AsusBatteryWidget...
"%CSC_PATH%" /target:winexe /out:AsusBatteryWidget.exe /win32manifest:app.manifest /r:System.dll,System.Drawing.dll,System.Windows.Forms.dll,System.Management.dll Program.cs

if %errorlevel% equ 0 (
    echo Build successful: AsusBatteryWidget.exe
) else (
    echo Build failed!
)
pause
