@echo off
set "TASK_NAME=AsusBatteryWidget"
set "EXE_PATH=%~dp0AsusBatteryWidget.exe"

echo ----------------------------------------------------
echo Setting up ASUS Battery Widget Startup Task...
echo ----------------------------------------------------

:: Check for admin privileges
net session >nul 2>&1
if %errorLevel% neq 0 (
    echo ERROR: Please run this script as ADMINISTRATOR.
    pause
    exit /b 1
)

if not exist "%EXE_PATH%" (
    echo ERROR: AsusBatteryWidget.exe not found in this directory.
    echo Please build the project first using build.bat.
    pause
    exit /b 1
)

echo Registering task in Task Scheduler...

:: Create the task
:: /sc ONLOGON : Run at logon
:: /rl HIGHEST : Run with administrator privileges
:: /tr ... : Path to the executable with /startup flag
:: /f : Force overwrite
schtasks /create /tn "%TASK_NAME%" /tr "'%EXE_PATH%' /startup" /sc ONLOGON /rl HIGHEST /f

if %errorlevel% equ 0 (
    echo.
    echo SUCCESS: Task registered.
    
    echo Fine-tuning settings (Allowing run on battery)...
    :: Power settings cannot be set easily via schtasks /create, so we use powershell to tweak them
    powershell -Command "$task = Get-ScheduledTask -TaskName '%TASK_NAME%'; $settings = $task.Settings; $settings.DisallowStartIfOnBatteries = $false; $settings.StopIfGoingOnBatteries = $false; $settings.ExecutionTimeLimit = 'PT0S'; Set-ScheduledTask -TaskName '%TASK_NAME%' -Settings $settings" >nul 2>&1

    echo.
    echo [Testing now...]
    schtasks /run /tn "%TASK_NAME%"
    echo Check your system tray (bottom right).
) else (
    echo.
    echo ERROR: Failed to create task.
)
echo.
pause
