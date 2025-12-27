<p align="center">
  <img src="snapzone.png" alt="SnapZone Logo" width="400"/>
</p>

<h1 align="center">SnapZone</h1>

<p align="center">
  <b>A fast, resizable overlay screenshot tool for Windows 11</b>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/platform-Windows%2011-blue?style=flat-square" alt="Platform"/>
  <img src="https://img.shields.io/badge/.NET-8.0-purple?style=flat-square" alt=".NET"/>
  <img src="https://img.shields.io/badge/license-MIT-green?style=flat-square" alt="License"/>
</p>

---

## ✨ Features

| Feature | Description |
|---------|-------------|
| 🔲 **Resizable Overlay** | Transparent window with visible border - resize from any edge or corner |
| ⌨️ **Global Hotkey** | Capture instantly with `Ctrl+Shift+S` (customizable) |
| 🎨 **Customizable Border** | 6 color presets + adjustable thickness (1-8px) |
| 📁 **Auto-Save** | Screenshots saved with timestamps to your chosen folder |
| 📋 **Clipboard Support** | Optional copy to clipboard on capture |
| ⚡ **Always On Top** | Overlay stays visible over all windows |
| 💾 **Persistent Settings** | Your preferences are saved automatically |
| 📐 **DPI Aware** | Works correctly on high-DPI displays (125%, 150%, etc.) |

---

## 🚀 Quick Start

### Download & Install
1. Download the latest release from [Releases](../../releases)
2. Run `SnapZoneSetup.exe`
3. Follow the installation wizard

### Or Build from Source
```powershell
git clone https://github.com/yourusername/snapzone.git
cd snapzone
dotnet run
```

---

## 📖 How to Use

### Taking a Screenshot
1. **Launch SnapZone** → Overlay window appears
2. **Position & Resize** → Drag the title bar to move, drag edges/corners to resize
3. **Capture** → Press `Ctrl+Shift+S` (or your custom hotkey)
4. **Done!** → Screenshot saved with a visual flash confirmation

### Changing Settings
Click the **⚙ gear icon** in the title bar to access:

| Setting | Options |
|---------|---------|
| **Capture Shortcut** | Click the field and press your new key combination |
| **Border Color** | Choose from 6 preset colors |
| **Border Thickness** | Adjust slider (1-8 pixels) |
| **Save Location** | Click "Browse" to change folder |
| **Copy to Clipboard** | Toggle on/off |
| **Capture Flash** | Toggle visual feedback on/off |

---

## ⌨️ Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+Shift+S` | Capture screenshot (default, customizable) |
| Double-click title bar | Reset window to default size |

---

## 📁 File Locations

| Item | Location |
|------|----------|
| **Screenshots** | `Pictures\Screenshots\` (default, customizable) |
| **Settings** | `%AppData%\SnapZone\config.json` |

### Screenshot Naming
Files are automatically named with timestamps:
```
Screenshot_2025-12-27_13-30-45.png
Screenshot_2025-12-27_13-30-48.png
```

---

## 🛠️ Building from Source

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows 10/11

### Build Commands
```powershell
# Debug build
dotnet build

# Release build
dotnet build -c Release

# Run
dotnet run

# Publish self-contained executable
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./publish
```

---

## 📦 Project Structure

```
SnapZone/
├── App.xaml                  # Application entry
├── MainWindow.xaml           # UI layout (overlay + settings)
├── MainWindow.xaml.cs        # Main application logic
├── Models/
│   └── AppSettings.cs        # Settings data model
├── Services/
│   ├── SettingsService.cs    # JSON settings persistence
│   └── ScreenCaptureService.cs # Screen capture engine
├── Helpers/
│   ├── HotkeyService.cs      # Global hotkey registration
│   └── DpiHelper.cs          # DPI-aware coordinate conversion
└── Resources/
    └── icon.ico              # Application icon
```

---

## 🔧 Technical Details

| Component | Technology |
|-----------|------------|
| Framework | WPF (.NET 8) |
| Capture API | GDI+ `CopyFromScreen` |
| Hotkeys | Win32 `RegisterHotKey` |
| Settings | System.Text.Json |
| DPI Handling | Per-Monitor DPI Awareness v2 |

---

## ❓ FAQ

<details>
<summary><b>Why is the executable so large (~180MB)?</b></summary>

The release is a self-contained executable that includes the .NET runtime. This means you don't need to install .NET separately. If you have .NET 8 installed, you can use the framework-dependent build which is much smaller (~1MB).
</details>

<details>
<summary><b>The hotkey doesn't work</b></summary>

- Make sure the shortcut isn't already used by another application
- Try a different key combination (must include Ctrl, Alt, Shift, or Win)
- Run SnapZone as administrator if needed
</details>

<details>
<summary><b>Screenshots are misaligned on my display</b></summary>

Ensure you're running the latest version with DPI awareness enabled. SnapZone supports Per-Monitor DPI v2 for accurate captures on high-DPI displays.
</details>

---

## 📄 License

MIT License - See [LICENSE](LICENSE) for details.

---

## 🙏 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

<p align="center">
  <img src="snapzonelogo.png" alt="SnapZone Icon" width="48"/>
  <br>
  <b>SnapZone</b> - Capture what matters, instantly.
</p>
