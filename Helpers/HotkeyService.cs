using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

// Type aliases to avoid conflicts
using WpfModifierKeys = System.Windows.Input.ModifierKeys;
using WpfKey = System.Windows.Input.Key;
using FormsKeys = System.Windows.Forms.Keys;

namespace SnapZone.Helpers;

/// <summary>
/// Win32 API declarations for hotkeys and window operations
/// </summary>
public static class NativeMethods
{
    public const int WM_HOTKEY = 0x0312;

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    [Flags]
    public enum KeyModifiers : uint
    {
        None = 0,
        Alt = 1,
        Control = 2,
        Shift = 4,
        Win = 8
    }
}

/// <summary>
/// Global hotkey service using Win32 RegisterHotKey
/// </summary>
public class HotkeyService : IDisposable
{
    private IntPtr _hwnd;
    private HwndSource? _source;
    private int _hotkeyId = 9000;
    private bool _isRegistered;
    
    public event Action? HotkeyPressed;

    public void Initialize(Window window)
    {
        var helper = new WindowInteropHelper(window);
        _hwnd = helper.Handle;
        _source = HwndSource.FromHwnd(_hwnd);
        _source?.AddHook(HwndHook);
    }

    public bool RegisterHotkey(string shortcut)
    {
        if (_hwnd == IntPtr.Zero) return false;
        
        // Unregister existing hotkey
        if (_isRegistered)
        {
            NativeMethods.UnregisterHotKey(_hwnd, _hotkeyId);
            _isRegistered = false;
        }

        // Parse shortcut string (e.g., "Ctrl+Shift+S")
        if (!TryParseShortcut(shortcut, out uint modifiers, out uint vk))
        {
            return false;
        }

        _isRegistered = NativeMethods.RegisterHotKey(_hwnd, _hotkeyId, modifiers, vk);
        return _isRegistered;
    }

    public void UnregisterHotkey()
    {
        if (_isRegistered && _hwnd != IntPtr.Zero)
        {
            NativeMethods.UnregisterHotKey(_hwnd, _hotkeyId);
            _isRegistered = false;
        }
    }

    private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == NativeMethods.WM_HOTKEY && wParam.ToInt32() == _hotkeyId)
        {
            HotkeyPressed?.Invoke();
            handled = true;
        }
        return IntPtr.Zero;
    }

    public static bool TryParseShortcut(string shortcut, out uint modifiers, out uint vk)
    {
        modifiers = 0;
        vk = 0;

        if (string.IsNullOrEmpty(shortcut)) return false;

        var parts = shortcut.Split('+', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2) return false; // Must have at least modifier + key

        foreach (var part in parts)
        {
            var trimmed = part.Trim().ToUpperInvariant();
            switch (trimmed)
            {
                case "CTRL":
                case "CONTROL":
                    modifiers |= (uint)NativeMethods.KeyModifiers.Control;
                    break;
                case "ALT":
                    modifiers |= (uint)NativeMethods.KeyModifiers.Alt;
                    break;
                case "SHIFT":
                    modifiers |= (uint)NativeMethods.KeyModifiers.Shift;
                    break;
                case "WIN":
                case "WINDOWS":
                    modifiers |= (uint)NativeMethods.KeyModifiers.Win;
                    break;
                default:
                    // This should be the key
                    if (trimmed.Length == 1 && char.IsLetterOrDigit(trimmed[0]))
                    {
                        vk = (uint)char.ToUpper(trimmed[0]);
                    }
                    else if (Enum.TryParse<FormsKeys>(trimmed, true, out var key))
                    {
                        vk = (uint)key;
                    }
                    break;
            }
        }

        return modifiers != 0 && vk != 0;
    }

    public static string FormatShortcut(WpfModifierKeys modifiers, WpfKey key)
    {
        var parts = new List<string>();
        
        if (modifiers.HasFlag(WpfModifierKeys.Control))
            parts.Add("Ctrl");
        if (modifiers.HasFlag(WpfModifierKeys.Alt))
            parts.Add("Alt");
        if (modifiers.HasFlag(WpfModifierKeys.Shift))
            parts.Add("Shift");
        if (modifiers.HasFlag(WpfModifierKeys.Windows))
            parts.Add("Win");

        parts.Add(key.ToString());
        return string.Join("+", parts);
    }

    public void Dispose()
    {
        UnregisterHotkey();
        _source?.RemoveHook(HwndHook);
    }
}
