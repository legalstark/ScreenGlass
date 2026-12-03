using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace ScreenGlass.Controls;

public partial class TextClarityPanel : UserControl
{
    public TextClarityPanel()
    {
        InitializeComponent();
        IsVisibleChanged += (_, _) => { if (IsVisible) Refresh(); };
    }

    private void Refresh()
    {
        int? contrast = null;
        try
        {
            contrast = ClearTypeSettings.ReadContrast();
            if (contrast.HasValue) ContrastSlider.Value = contrast.Value;
            Feedback.Text = contrast.HasValue ? $"当前系统对比度为 {contrast}。"
                : "ClearType 已关闭。点击「校准 ClearType…」可在 Windows 向导中开启。";
        }
        catch (Win32Exception ex)
        {
            Feedback.Text = $"无法读取 Windows 文字设置。{ex.Message}";
        }
        ContrastControls.Visibility = ApplyButton.Visibility = contrast.HasValue ? Visibility.Visible : Visibility.Collapsed;
    }

    private void ApplyClick(object sender, RoutedEventArgs e)
    {
        try
        {
            int selected = (int)Math.Round(ContrastSlider.Value);
            if (ClearTypeSettings.ReadContrast() is null) { Refresh(); return; }
            ClearTypeSettings.ApplyContrast(selected);
            Refresh();
        }
        catch (Win32Exception ex)
        {
            Feedback.Text = $"无法应用文字对比度。{ex.Message}";
        }
    }

    private async void CalibrateClick(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = Path.Combine(Environment.SystemDirectory, "cttune.exe");
            using var tuner = Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            if (tuner is null) { Refresh(); return; }
            IsEnabled = false;
            Feedback.Text = "请在 Windows 校准向导中选择看得最清楚的文字。";
            await tuner.WaitForExitAsync();
            Refresh();
        }
        catch (Win32Exception ex)
        {
            Feedback.Text = $"无法打开 Windows 文字校准向导。{ex.Message}";
        }
        finally
        {
            IsEnabled = true;
        }
    }
}
