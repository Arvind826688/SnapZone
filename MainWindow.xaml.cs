using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using SnapZone.Helpers;
using SnapZone.Services;

// Explicit type aliases to resolve Windows.Forms vs WPF conflicts
using WpfPoint = System.Windows.Point;
using WpfRect = System.Windows.Rect;
using WpfRectangle = System.Windows.Shapes.Rectangle;
using WpfKeyEventArgs = System.Windows.Input.KeyEventArgs;
using WpfMouseEventArgs = System.Windows.Input.MouseEventArgs;
using WpfMouseButtonEventArgs = System.Windows.Input.MouseButtonEventArgs;
using WpfKey = System.Windows.Input.Key;
using WpfKeyboard = System.Windows.Input.Keyboard;
using WpfModifierKeys = System.Windows.Input.ModifierKeys;
using FormsDialogResult = System.Windows.Forms.DialogResult;
using FormsFolderBrowserDialog = System.Windows.Forms.FolderBrowserDialog;

namespace SnapZone;

public partial class MainWindow : Window
{
    private readonly SettingsService _settingsService = new();
    private readonly ScreenCaptureService _captureService = new();
    private readonly HotkeyService _hotkeyService = new();
    
    private bool _isListeningForShortcut = false;
    private bool _isResizing = false;
    private WpfRectangle? _activeResizeGrip;
    private WpfPoint _resizeStartPoint;
    private WpfRect _resizeStartRect;

    public MainWindow()
    {
        InitializeComponent();
        
        // Load settings
        _settingsService.Load();
        ApplySettings();
        
        // Event handlers
        Loaded += MainWindow_Loaded;
        SizeChanged += MainWindow_SizeChanged;
        LocationChanged += MainWindow_LocationChanged;
        Closing += MainWindow_Closing;
        KeyDown += MainWindow_KeyDown;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        // Initialize hotkey service
        _hotkeyService.Initialize(this);
        _hotkeyService.HotkeyPressed += OnCaptureHotkeyPressed;
        
        // Register the capture hotkey
        if (!_hotkeyService.RegisterHotkey(_settingsService.Settings.CaptureShortcut))
        {
            ShortcutHint.Text = "Hotkey unavailable";
            ShortcutHint.Foreground = new SolidColorBrush(Colors.Red);
        }

        // Restore window position
        if (_settingsService.Settings.LastWindowLeft >= 0)
        {
            Left = _settingsService.Settings.LastWindowLeft;
            Top = _settingsService.Settings.LastWindowTop;
            Width = _settingsService.Settings.LastWindowWidth;
            Height = _settingsService.Settings.LastWindowHeight;
        }
        else
        {
            // Center on primary screen
            Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
            Top = (SystemParameters.PrimaryScreenHeight - Height) / 2;
        }

        UpdateSizeIndicator();
        UpdateCrosshairs();
    }

    private void ApplySettings()
    {
        var settings = _settingsService.Settings;
        
        // Border color
        try
        {
            var color = (Color)ColorConverter.ConvertFromString(settings.BorderColor);
            var brush = new SolidColorBrush(color);
            MainBorder.BorderBrush = brush;
            CrosshairH.Stroke = brush;
            CrosshairV.Stroke = brush;
        }
        catch { }
        
        // Border thickness
        MainBorder.BorderThickness = new Thickness(settings.BorderThickness);
        ThicknessSlider.Value = settings.BorderThickness;
        
        // Checkboxes
        CopyClipboardCheck.IsChecked = settings.CopyToClipboard;
        ShowFlashCheck.IsChecked = settings.ShowCaptureFlash;
        
        // Display shortcut
        ShortcutDisplay.Text = settings.CaptureShortcut.Replace("+", " + ");
        ShortcutHint.Text = $"{settings.CaptureShortcut} to capture";
        
        // Save path
        SavePathDisplay.Text = settings.GetSavePath();
    }

    private void SaveSettings()
    {
        _settingsService.Settings.LastWindowLeft = Left;
        _settingsService.Settings.LastWindowTop = Top;
        _settingsService.Settings.LastWindowWidth = Width;
        _settingsService.Settings.LastWindowHeight = Height;
        _settingsService.Save();
    }

    #region Title Bar Buttons

    private void TitleBar_MouseLeftButtonDown(object sender, WpfMouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            // Reset to default size on double-click
            Width = 400;
            Height = 300;
        }
        else
        {
            DragMove();
        }
    }

    private void SettingsBtn_Click(object sender, RoutedEventArgs e)
    {
        SettingsPanel.Visibility = SettingsPanel.Visibility == Visibility.Visible 
            ? Visibility.Collapsed 
            : Visibility.Visible;
    }

    private void MinimizeBtn_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void CloseBtn_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    #endregion

    #region Resize Logic

    private void Resize_MouseDown(object sender, WpfMouseButtonEventArgs e)
    {
        if (sender is WpfRectangle grip)
        {
            _isResizing = true;
            _activeResizeGrip = grip;
            _resizeStartPoint = PointToScreen(e.GetPosition(this));
            _resizeStartRect = new WpfRect(Left, Top, Width, Height);
            grip.CaptureMouse();
        }
    }

    private void Resize_MouseMove(object sender, WpfMouseEventArgs e)
    {
        if (!_isResizing || _activeResizeGrip == null) return;

        var currentPoint = PointToScreen(e.GetPosition(this));
        var deltaX = currentPoint.X - _resizeStartPoint.X;
        var deltaY = currentPoint.Y - _resizeStartPoint.Y;

        var newLeft = _resizeStartRect.Left;
        var newTop = _resizeStartRect.Top;
        var newWidth = _resizeStartRect.Width;
        var newHeight = _resizeStartRect.Height;

        var gripName = _activeResizeGrip.Name;

        // Handle horizontal resize
        if (gripName.Contains("Left"))
        {
            newWidth = Math.Max(MinWidth, _resizeStartRect.Width - deltaX);
            newLeft = _resizeStartRect.Right - newWidth;
        }
        else if (gripName.Contains("Right"))
        {
            newWidth = Math.Max(MinWidth, _resizeStartRect.Width + deltaX);
        }

        // Handle vertical resize
        if (gripName.Contains("Top") && !gripName.Equals("ResizeTop"))
        {
            newHeight = Math.Max(MinHeight, _resizeStartRect.Height - deltaY);
            newTop = _resizeStartRect.Bottom - newHeight;
        }
        else if (gripName.Contains("Top"))
        {
            newHeight = Math.Max(MinHeight, _resizeStartRect.Height - deltaY);
            newTop = _resizeStartRect.Bottom - newHeight;
        }
        
        if (gripName.Contains("Bottom"))
        {
            newHeight = Math.Max(MinHeight, _resizeStartRect.Height + deltaY);
        }

        Left = newLeft;
        Top = newTop;
        Width = newWidth;
        Height = newHeight;
    }

    private void Resize_MouseUp(object sender, WpfMouseButtonEventArgs e)
    {
        if (_activeResizeGrip != null)
        {
            _activeResizeGrip.ReleaseMouseCapture();
            _activeResizeGrip = null;
        }
        _isResizing = false;
    }

    #endregion

    #region Settings Panel

    private void ShortcutBox_Click(object sender, WpfMouseButtonEventArgs e)
    {
        _isListeningForShortcut = true;
        ShortcutListening.Visibility = Visibility.Visible;
        ShortcutDisplay.Text = "Press keys...";
        Focus();
    }

    private void MainWindow_KeyDown(object sender, WpfKeyEventArgs e)
    {
        if (!_isListeningForShortcut) return;

        // Ignore modifier-only presses
        if (e.Key == WpfKey.LeftCtrl || e.Key == WpfKey.RightCtrl ||
            e.Key == WpfKey.LeftAlt || e.Key == WpfKey.RightAlt ||
            e.Key == WpfKey.LeftShift || e.Key == WpfKey.RightShift ||
            e.Key == WpfKey.LWin || e.Key == WpfKey.RWin ||
            e.Key == WpfKey.System)
        {
            return;
        }

        var modifiers = WpfKeyboard.Modifiers;
        
        // Must have at least one modifier
        if (modifiers == WpfModifierKeys.None)
        {
            ShortcutDisplay.Text = "Need modifier!";
            return;
        }

        var shortcut = HotkeyService.FormatShortcut(modifiers, e.Key);
        
        // Try to register the new hotkey
        if (_hotkeyService.RegisterHotkey(shortcut))
        {
            _settingsService.Settings.CaptureShortcut = shortcut;
            ShortcutDisplay.Text = shortcut.Replace("+", " + ");
            ShortcutHint.Text = $"{shortcut} to capture";
            ShortcutHint.Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 136));
            SaveSettings();
        }
        else
        {
            ShortcutDisplay.Text = "Key unavailable";
        }

        _isListeningForShortcut = false;
        ShortcutListening.Visibility = Visibility.Collapsed;
        e.Handled = true;
    }

    private void ColorOption_Click(object sender, WpfMouseButtonEventArgs e)
    {
        if (sender is Border border && border.Background is SolidColorBrush brush)
        {
            MainBorder.BorderBrush = brush;
            CrosshairH.Stroke = brush;
            CrosshairV.Stroke = brush;
            _settingsService.Settings.BorderColor = brush.Color.ToString();
            SaveSettings();
        }
    }

    private void ThicknessSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (!IsLoaded) return;
        
        var thickness = (int)e.NewValue;
        MainBorder.BorderThickness = new Thickness(thickness);
        _settingsService.Settings.BorderThickness = thickness;
        SaveSettings();
    }

    private void BrowseFolder_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new FormsFolderBrowserDialog
        {
            Description = "Select screenshot save location",
            InitialDirectory = _settingsService.Settings.GetSavePath(),
            UseDescriptionForTitle = true
        };

        if (dialog.ShowDialog() == FormsDialogResult.OK)
        {
            _settingsService.Settings.SavePath = dialog.SelectedPath;
            SavePathDisplay.Text = dialog.SelectedPath;
            SaveSettings();
        }
    }

    private void Option_Changed(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;
        
        _settingsService.Settings.CopyToClipboard = CopyClipboardCheck.IsChecked ?? false;
        _settingsService.Settings.ShowCaptureFlash = ShowFlashCheck.IsChecked ?? true;
        SaveSettings();
    }

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        var path = _settingsService.Settings.GetSavePath();
        try
        {
            Directory.CreateDirectory(path);
            Process.Start("explorer.exe", path);
        }
        catch { }
    }

    #endregion

    #region Screenshot Capture

    private void OnCaptureHotkeyPressed()
    {
        CaptureScreenshot();
    }

    private void CaptureScreenshot()
    {
        // Close settings panel if open
        SettingsPanel.Visibility = Visibility.Collapsed;
        
        // Calculate capture region (interior only)
        var titleBarHeight = 32 + _settingsService.Settings.BorderThickness;
        var borderThickness = _settingsService.Settings.BorderThickness;
        
        var captureRegion = DpiHelper.GetCaptureRegion(this, titleBarHeight, borderThickness);
        
        // Temporarily hide window for capture
        var originalOpacity = Opacity;
        Opacity = 0;
        
        // Small delay to ensure window is hidden
        System.Threading.Thread.Sleep(50);
        
        // Capture
        var bitmap = _captureService.CaptureRegion(captureRegion);
        
        // Restore window
        Opacity = originalOpacity;
        
        if (bitmap != null)
        {
            // Save to file
            var savePath = _settingsService.Settings.GetSavePath();
            var savedFile = _captureService.SaveImage(bitmap, savePath, _settingsService.Settings.ImageFormat);
            
            // Copy to clipboard if enabled
            if (_settingsService.Settings.CopyToClipboard)
            {
                _captureService.CopyToClipboard(bitmap);
            }
            
            // Show flash effect
            if (_settingsService.Settings.ShowCaptureFlash)
            {
                ShowCaptureFlash();
            }
            
            bitmap.Dispose();
            
            // Update UI with confirmation
            if (savedFile != null)
            {
                ShortcutHint.Text = "✓ Saved!";
                ShortcutHint.Foreground = new SolidColorBrush(Color.FromRgb(78, 203, 113));
                
                // Reset after 1.5 seconds
                var timer = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromSeconds(1.5)
                };
                timer.Tick += (s, args) =>
                {
                    ShortcutHint.Text = $"{_settingsService.Settings.CaptureShortcut} to capture";
                    ShortcutHint.Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 136));
                    timer.Stop();
                };
                timer.Start();
            }
        }
    }

    private void ShowCaptureFlash()
    {
        var animation = new DoubleAnimation
        {
            From = 0.5,
            To = 0,
            Duration = TimeSpan.FromMilliseconds(150),
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };
        
        FlashOverlay.BeginAnimation(OpacityProperty, animation);
    }

    #endregion

    #region Window Events

    private void MainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        UpdateSizeIndicator();
        UpdateCrosshairs();
    }

    private void MainWindow_LocationChanged(object? sender, EventArgs e)
    {
        // Save position periodically
    }

    private void MainWindow_Closing(object? sender, CancelEventArgs e)
    {
        SaveSettings();
        _hotkeyService.Dispose();
    }

    private void UpdateSizeIndicator()
    {
        if (!IsLoaded) return;
        
        var dpi = DpiHelper.GetDpiScale(this);
        var borderThickness = _settingsService.Settings.BorderThickness;
        var titleBarHeight = 32;
        
        // Calculate actual capture dimensions in pixels
        var captureWidth = (int)((Width - borderThickness * 2) * dpi.X);
        var captureHeight = (int)((Height - titleBarHeight - borderThickness * 2) * dpi.Y);
        
        SizeIndicator.Text = $"{captureWidth} × {captureHeight}";
    }

    private void UpdateCrosshairs()
    {
        if (!IsLoaded || CaptureArea.ActualWidth <= 0) return;
        
        var centerX = CaptureArea.ActualWidth / 2;
        var centerY = CaptureArea.ActualHeight / 2;
        
        // Horizontal line
        CrosshairH.X1 = 0;
        CrosshairH.Y1 = centerY;
        CrosshairH.X2 = CaptureArea.ActualWidth;
        CrosshairH.Y2 = centerY;
        
        // Vertical line
        CrosshairV.X1 = centerX;
        CrosshairV.Y1 = 0;
        CrosshairV.X2 = centerX;
        CrosshairV.Y2 = CaptureArea.ActualHeight;
    }

    #endregion
}