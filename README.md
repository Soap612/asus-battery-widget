# 🔋 ASUS Battery Widget

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Platform: Windows](https://img.shields.io/badge/Platform-Windows-blue.svg)](https://www.microsoft.com/windows)

A lightweight, open-source Windows utility for ASUS laptops that allows you to quickly toggle battery charge limits directly from your system tray. Extend your battery's lifespan with "Battery Care Mode" or get a full charge when you need it with a single click.

---

## ✨ Features

- **🚀 Quick Access**: Toggle battery limits (80% vs 100%) from a modern, glassmorphism-inspired widget.
- **🛡️ Battery Health**: Easily enable "Battery Care Mode" to limit charging to 80%, reducing wear and extending the long-term health of your battery.
- **⚡ Instant Full Charge**: Switch to 100% capacity instantly when you know you'll be away from a charger.
- **🎨 Modern UI**: Beautifully designed interface with rounded corners, subtle animations, and dark mode support.
- **📊 Tray Integration**: Live status icon in the system tray shows your current charging limit at a glance.
- **🧊 Lightweight**: Zero-dependency C# application that uses minimal system resources.

## 🛠️ How it Works

ASUS laptops expose battery management features through **WMI (Windows Management Instrumentation)**. This tool interacts with the `AsusAtkWmi_WMNB` class to get and set the `DSTS` and `DEVS` values associated with battery health charging.

> [!IMPORTANT]
> Because it modifies system-level hardware settings via WMI, this application **requires Administrator privileges** to function correctly.

## 📥 Installation

1. **Download** the latest release or clone this repository.
2. **Move** the folder to a permanent location (e.g., `C:\Program Files\AsusBatteryWidget`).
3. **Right-click** `setup_startup_task.bat` and select **Run as Administrator**.
   - This will create a scheduled task to launch the widget automatically at logon with the required privileges.
4. The widget will appear in your system tray.

## 🏗️ Building from Source

No heavy IDE required! You can build the project using the included `build.bat` script, which uses the standard C# compiler (`csc.exe`) included with Windows.

1. Open the project folder.
2. Run `build.bat`.
3. The executable `AsusBatteryWidget.exe` will be generated in the root directory.

### Requirements
- Windows 10/11 (ASUS Laptop)
- .NET Framework 4.0 or higher
- ASUS System Control Interface (Standard on most ASUS laptops)

## 🤝 Contributing

Contributions are welcome! Whether it's reporting a bug, suggesting a feature, or submitting a pull request, your help is appreciated.

1. Fork the Project.
2. Create your Feature Branch (`git checkout -b feature/AmazingFeature`).
3. Commit your Changes (`git commit -m 'Add some AmazingFeature'`).
4. Push to the Branch (`git push origin feature/AmazingFeature`).
5. Open a Pull Request.

## 📜 License

Distributed under the **MIT License**. See `LICENSE` for more information.

---
*Disclaimer: This is an unofficial tool and is not affiliated with ASUSTeK Computer Inc. Use at your own risk.*
