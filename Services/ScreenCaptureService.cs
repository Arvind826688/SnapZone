using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Media.Imaging;
using DrawingRectangle = System.Drawing.Rectangle;
using MediaBitmap = System.Drawing.Bitmap;

namespace SnapZone.Services;

/// <summary>
/// Screen capture and image saving service
/// </summary>
public class ScreenCaptureService
{
    /// <summary>
    /// Captures a region of the screen
    /// </summary>
    /// <param name="region">Screen region in physical pixels</param>
    /// <returns>Bitmap of the captured region</returns>
    public MediaBitmap? CaptureRegion(DrawingRectangle region)
    {
        if (region.Width <= 0 || region.Height <= 0)
            return null;

        try
        {
            var bitmap = new MediaBitmap(region.Width, region.Height, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.CopyFromScreen(
                    region.Left, 
                    region.Top, 
                    0, 0, 
                    region.Size, 
                    CopyPixelOperation.SourceCopy
                );
            }
            return bitmap;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Capture failed: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Saves a bitmap to file with timestamp filename
    /// </summary>
    public string? SaveImage(MediaBitmap bitmap, string folder, string format = "png")
    {
        try
        {
            Directory.CreateDirectory(folder);
            
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            var filename = $"Screenshot_{timestamp}.{format}";
            var filepath = Path.Combine(folder, filename);

            // Handle duplicate filenames
            var counter = 1;
            while (File.Exists(filepath))
            {
                filename = $"Screenshot_{timestamp}_{counter}.{format}";
                filepath = Path.Combine(folder, filename);
                counter++;
            }

            var imageFormat = format.ToLowerInvariant() switch
            {
                "jpg" or "jpeg" => ImageFormat.Jpeg,
                "bmp" => ImageFormat.Bmp,
                "gif" => ImageFormat.Gif,
                _ => ImageFormat.Png
            };

            bitmap.Save(filepath, imageFormat);
            return filepath;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Save failed: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Copies bitmap to clipboard
    /// </summary>
    public void CopyToClipboard(MediaBitmap bitmap)
    {
        try
        {
            using var stream = new MemoryStream();
            bitmap.Save(stream, ImageFormat.Png);
            stream.Seek(0, SeekOrigin.Begin);
            
            var bitmapSource = BitmapFrame.Create(
                stream,
                BitmapCreateOptions.None,
                BitmapCacheOption.OnLoad
            );
            
            System.Windows.Clipboard.SetImage(bitmapSource);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Clipboard copy failed: {ex.Message}");
        }
    }
}
