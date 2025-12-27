using System;
using System.IO;

namespace SnapZone.Models;

/// <summary>
/// Application settings model - serialized to JSON
/// </summary>
public class AppSettings
{
    public string CaptureShortcut { get; set; } = "Ctrl+Shift+S";
    public string BorderColor { get; set; } = "#00D4FF";
    public int BorderThickness { get; set; } = 3;
    public string SavePath { get; set; } = "";
    public string ImageFormat { get; set; } = "png";
    public bool CopyToClipboard { get; set; } = false;
    public bool ShowCaptureFlash { get; set; } = true;
    public bool PlayCaptureSound { get; set; } = false;
    public int MinCaptureWidth { get; set; } = 50;
    public int MinCaptureHeight { get; set; } = 50;
    public double LastWindowLeft { get; set; } = -1;
    public double LastWindowTop { get; set; } = -1;
    public double LastWindowWidth { get; set; } = 400;
    public double LastWindowHeight { get; set; } = 300;

    public string GetSavePath()
    {
        if (string.IsNullOrEmpty(SavePath))
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                "Screenshots"
            );
        }
        return SavePath;
    }
}
