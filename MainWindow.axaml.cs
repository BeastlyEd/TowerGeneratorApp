using System;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Tower_Builder.Generators;
using Tower_Builder.Models;

namespace Tower_Builder
{
    public partial class MainWindow : Window
    {
        // TODO: replace with your actual channel URL
        private const string YoutubeUrl = "https://www.youtube.com/@ed__776";

        // TODO: replace with your actual tutorial video URL
        private const string YoutubeTutorialUrl = "https://www.youtube.com/watch?v=YOUR_TUTORIAL_VIDEO_ID";

        public MainWindow()
        {
            InitializeComponent();
            UpdateSwatches();
        }

        private async void OnGenerateClick(object? sender, RoutedEventArgs e)
        {
            try
            {
                var generator = new TowerGenerator
                {
                    BaseColor = RgbFromBoxes(BaseRBox, BaseGBox, BaseBBox),
                    TopColor = RgbFromBoxes(TopRBox, TopGBox, TopBBox),
                    Floors = (int)(FloorsBox.Value ?? 10),
                    WallWidth = (float)(WallWidthBox.Value ?? 100.0m),
                    WallHeight = (float)(WallHeightBox.Value ?? 10.0m),
                    IsFrontTransparent = FrontTransparentBox.IsChecked ?? true
                };

                string json = generator.GenerateJson();

                var clipboard = GetTopLevel(this)?.Clipboard;
                if (clipboard != null)
                {
                    await clipboard.SetTextAsync(json);
                    StatusText.Text = $"Copied to clipboard! ({generator.Floors} floors)";
                }
                else
                {
                    StatusText.Text = "Could not access the clipboard.";
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Error: {ex.Message}";
            }
        }

        private void OnColorChanged(object? sender, NumericUpDownValueChangedEventArgs e)
        {
            UpdateSwatches();
        }

        private void UpdateSwatches()
        {
            if (BaseColorSwatch != null)
                BaseColorSwatch.Background = SwatchBrush(BaseRBox, BaseGBox, BaseBBox);

            if (TopColorSwatch != null)
                TopColorSwatch.Background = SwatchBrush(TopRBox, TopGBox, TopBBox);
        }

        private static SolidColorBrush SwatchBrush(NumericUpDown rBox, NumericUpDown gBox, NumericUpDown bBox)
        {
            byte r = ClampByte(rBox.Value);
            byte g = ClampByte(gBox.Value);
            byte b = ClampByte(bBox.Value);
            return new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        private static ColorData RgbFromBoxes(NumericUpDown rBox, NumericUpDown gBox, NumericUpDown bBox)
        {
            return new ColorData
            {
                r = ClampByte(rBox.Value) / 255.0f,
                g = ClampByte(gBox.Value) / 255.0f,
                b = ClampByte(bBox.Value) / 255.0f,
                a = 1.0f
            };
        }

        private static byte ClampByte(decimal? value)
        {
            int v = (int)(value ?? 0);
            if (v < 0) v = 0;
            if (v > 255) v = 255;
            return (byte)v;
        }

        private void OnYoutubeClick(object? sender, RoutedEventArgs e)
        {
            OpenUrl(YoutubeUrl);
        }

        private void OnGuideYoutubeClick(object? sender, RoutedEventArgs e)
        {
            OpenUrl(YoutubeTutorialUrl);
        }

        private static void OpenUrl(string url)
        {
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                else if (OperatingSystem.IsMacOS())
                {
                    Process.Start("open", url);
                }
                else if (OperatingSystem.IsLinux())
                {
                    Process.Start("xdg-open", url);
                }
            }
            catch
            {
                // No default browser configured, or the OS call failed - fail silently
                // rather than crashing the app over a Credits link.
            }
        }
    }
}
