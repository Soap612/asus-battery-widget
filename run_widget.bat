@echo off
:: Move to the directory where this script is located
pushd "%~dp0"

:: Start the widget
start "" "AsusBatteryWidget.exe"

:: Return to previous directory
popd
