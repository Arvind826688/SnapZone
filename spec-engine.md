# Spec — Engine (spec-engine)

The capture engine: hotkey handling, DPI math, and the GDI capture path.

## 1. Components

| Component | File | Role |
|---|---|---|
| Overlay | `MainWindow.xaml(.cs)` | frameless resizable window; border customization; flash/sound feedback |
| HotkeyService | `Helpers/HotkeyService.cs` + `NativeMethods` | Win32 global hotkey lifecycle |
| DpiHelper | `Helpers/DpiHelper.cs` | logical ↔ physical pixel math |
| ScreenCaptureService | `Services/ScreenCaptureService.cs` | GDI capture, save, clipboard |
| SettingsService | `Services/SettingsService.cs` | JSON settings persistence |

## 2. Global hotkey flow

```mermaid
sequenceDiagram
    participant App as MainWindow
    participant HS as HotkeyService
    participant OS as Windows
    App->>HS: Initialize(window)
    HS->>OS: RegisterHotKey(hwnd, 9000, mods, vk)
    OS-->>HS: true/false (false = combo taken)
    OS->>HS: WM_HOTKEY (user presses combo)
    HS->>App: HotkeyPressed event
    App->>App: capture region → save/clipboard
```

- Registration happens on the window's `HWND` with an `HwndSource` hook — the
  WPF-idiomatic way to receive `WM_HOTKEY`.
- **Re-registration** on settings change: unregister → parse → register.
- **Conflict handling**: `RegisterHotKey` returns false when the combo is
  taken; the service reports failure (UI feedback is roadmap §7).
- Parser: split on `+`; Ctrl/Control, Alt, Shift, Win/Windows map to
  `KeyModifiers` flags; the last part is the key (single letter/digit → its
  char code, else `System.Windows.Forms.Keys` enum name). Requires ≥1 modifier
  + a key.

## 3. DPI math (the correctness core)

WPF works in **logical (96-DPI) units**; GDI capture works in **physical
pixels**. On a 150% display, every coordinate must be scaled.

```
scale = CompositionTarget.TransformToDevice (M11, M22)

capture region = (
  (window.Left + border)               * scaleX,
  (window.Top + titleBar + border)     * scaleY,
  max(1, (window.Width − 2×border))    * scaleX,
  max(1, (window.Height − titleBar − border)) * scaleY
)
```

- The overlay's chrome (border + title-bar height) is subtracted so the
  capture is the **interior only** — what the user framed.
- `Math.Max(1, …)` guards against degenerate sizes.
- `CaptureRegion` also rejects non-positive regions before touching GDI.

Known limitation (documented): mixed-DPI multi-monitor setups can mis-scale
when the overlay spans monitors with different factors — the per-monitor
roadmap item ([roadmap.md](roadmap.md) §5).

## 4. Capture path (`CaptureRegion`)

```
new Bitmap(w, h, Format32bppArgb)
Graphics.FromImage(bitmap).CopyFromScreen(
    region.Left, region.Top, 0, 0, region.Size, SourceCopy)
```

- Single GDI call — the speed identity of the product.
- Any exception (secure desktop, disconnected session) → null + debug log —
  the app stays alive.

## 5. Save path (`SaveImage`)

1. `Directory.CreateDirectory(folder)`.
2. Timestamp name `Screenshot_yyyy-MM-dd_HH-mm-ss.{ext}`.
3. Collision loop appends `_1`, `_2`… until free.
4. Format switch → png/jpg/jpeg/bmp/gif `ImageFormat`.
5. Failure → null + debug log (caller keeps the bitmap for clipboard retry).

## 6. Clipboard path (`CopyToClipboard`)

Bitmap → PNG stream → `BitmapFrame.Create(OnLoad)` →
`System.Windows.Clipboard.SetImage` — WPF's format so pastes work in Word,
Paint, browsers. Failures (clipboard locked by another app) are logged, never
thrown.

## 7. Failure-handling philosophy

The capture pipeline is **best-effort at every step** with the UI kept alive:
a screenshot utility that crashes on a failed snap is worse than one that
silently skips. The trade-off (silent `Debug.WriteLine` failures) is
documented in [spec-errors.md](spec-errors.md) §6.

## 8. Complexity

| Path | Cost |
|---|---|
| hotkey press → capture | O(region pixels) GDI blit — the fastest possible software path |
| save | O(pixels) encode |
| settings load/save | O(settings) |
