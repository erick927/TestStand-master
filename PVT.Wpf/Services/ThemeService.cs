using System.Windows;
using PVT.Core.Interfaces;

namespace PVT.Wpf.Services;

public enum ThemeMode { Light, Dark }

public interface IThemeService
{
    ThemeMode CurrentTheme { get; }
    void ApplyTheme(ThemeMode mode);
    void ToggleTheme();
}

public class ThemeService : IThemeService
{
    public ThemeMode CurrentTheme { get; private set; } = ThemeMode.Light;

    public void ApplyTheme(ThemeMode mode)
    {
        CurrentTheme = mode;
        var themeDict = new ResourceDictionary
        {
            Source = new Uri(mode == ThemeMode.Dark
                ? "Styles/DarkTheme.xaml"
                : "Styles/LightTheme.xaml",
                UriKind.Relative)
        };

        var appResources = Application.Current.Resources;
        var existingTheme = appResources.MergedDictionaries
            .FirstOrDefault(d => d.Source?.OriginalString?.Contains("Theme") == true);
        if (existingTheme != null)
            appResources.MergedDictionaries.Remove(existingTheme);

        appResources.MergedDictionaries.Add(themeDict);
    }

    public void ToggleTheme()
    {
        ApplyTheme(CurrentTheme == ThemeMode.Light ? ThemeMode.Dark : ThemeMode.Light);
    }
}
