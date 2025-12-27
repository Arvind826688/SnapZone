using System;
using System.Windows;
using System.Windows.Media;

namespace SnapZone.Helpers;

/// <summary>
/// DPI and coordinate conversion helpers
/// </summary>
public static class DpiHelper
{
    /// <summary>
    /// Gets the DPI scale factor for a window
    /// </summary>
    public static (double X, double Y) GetDpiScale(Visual visual)
    {
        var source = PresentationSource.FromVisual(visual);
        if (source?.CompositionTarget != null)
        {
            return (
                source.CompositionTarget.TransformToDevice.M11,
                source.CompositionTarget.TransformToDevice.M22
            );
        }
        return (1.0, 1.0);
    }

    /// <summary>
    /// Converts WPF logical units to physical screen pixels
    /// </summary>
    public static System.Drawing.Rectangle ToPhysicalPixels(Window window, Rect logicalRect, double borderThickness)
    {
        var dpi = GetDpiScale(window);
        
        // Get window screen position
        var screenLeft = window.Left;
        var screenTop = window.Top;

        // Calculate inner region (excluding borders and title bar)
        // The logicalRect is relative to the window
        var innerLeft = screenLeft + logicalRect.Left + borderThickness;
        var innerTop = screenTop + logicalRect.Top + borderThickness;
        var innerWidth = logicalRect.Width - (borderThickness * 2);
        var innerHeight = logicalRect.Height - (borderThickness * 2);

        // Convert to physical pixels
        return new System.Drawing.Rectangle(
            (int)(innerLeft * dpi.X),
            (int)(innerTop * dpi.Y),
            (int)(innerWidth * dpi.X),
            (int)(innerHeight * dpi.Y)
        );
    }

    /// <summary>
    /// Gets the capture region for a window (interior only, excluding all chrome)
    /// </summary>
    public static System.Drawing.Rectangle GetCaptureRegion(Window window, double titleBarHeight, double borderThickness)
    {
        var dpi = GetDpiScale(window);

        // Calculate the interior region
        var left = window.Left + borderThickness;
        var top = window.Top + titleBarHeight;
        var width = window.Width - (borderThickness * 2);
        var height = window.Height - titleBarHeight - borderThickness;

        // Convert to physical pixels
        return new System.Drawing.Rectangle(
            (int)(left * dpi.X),
            (int)(top * dpi.Y),
            (int)Math.Max(1, width * dpi.X),
            (int)Math.Max(1, height * dpi.Y)
        );
    }
}
