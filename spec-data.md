# Spec — Data (spec-data)

Settings persistence and captured artifacts.

## 1. Settings file

| Aspect | Value |
|---|---|
| Path | `%APPDATA%\SnapZone\config.json` (`Environment.SpecialFolder.ApplicationData`) |
| Format | JSON, indented (System.Text.Json) |
| Load | at startup; corrupt/missing ⇒ defaults (silent, by design) |
| Save | on settings change; I/O failures logged via `Debug.WriteLine` only |

## 2. Settings schema (`Models/AppSettings.cs`)

```jsonc
{
  "CaptureShortcut": "Ctrl+Shift+S",   // global hotkey string
  "BorderColor": "#00D4FF",            // overlay frame color (hex)
  "BorderThickness": 3,                // overlay frame px (logical)
  "SavePath": "",                      // "" ⇒ Pictures\Screenshots
  "ImageFormat": "png",                // png|jpg|jpeg|bmp|gif
  "CopyToClipboard": false,            // also copy after capture
  "ShowCaptureFlash": true,            // flash overlay on capture
  "PlayCaptureSound": false,           // camera sound
  "MinCaptureWidth": 50,               // guard
  "MinCaptureHeight": 50,
  "LastWindowLeft": -1,                // -1 = first run (center)
  "LastWindowTop": -1,
  "LastWindowWidth": 400,
  "LastWindowHeight": 300
}
```

`GetSavePath()` resolves the empty `SavePath` to
`Environment.SpecialFolder.MyPictures\Screenshots` at use time.

## 3. Captured artifacts

| Aspect | Value |
|---|---|
| Filename | `Screenshot_yyyy-MM-dd_HH-mm-ss.{ext}` with `_1`, `_2`… collision counter |
| Location | `GetSavePath()` |
| Formats | png (default), jpg/jpeg, bmp, gif (switch maps to `ImageFormat`) |
| Clipboard | PNG stream → `BitmapFrame` → `System.Windows.Clipboard.SetImage` (WPF format, paste-able anywhere) |
| Bit depth | 32bpp ARGB capture |

## 4. No other data

| Question | Answer |
|---|---|
| Is capture history stored? | No — only the image files the user saves |
| Is anything sent to a server? | No — zero network code |
| Telemetry/crash reporting? | None — failures go to `Debug.WriteLine` (visible only in a debugger) |
| What identifies the user? | Nothing |

## 5. Lifecycle

```
startup ──Load()──▶ Settings (defaults on failure)
   │
capture ──▶ bitmap ──SaveImage()──▶ file (+optional clipboard)
   │
settings change ──Save()──▶ config.json
   │
exit ──▶ (config.json already saved; window pos persisted)
```

## 6. Installer data

`installer.iss` (Inno Setup) installs the published EXE; the committed
portable zip is the same app without installation. Neither writes to the
registry beyond Inno's standard uninstall entries.
