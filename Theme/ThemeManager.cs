using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;

namespace HoKHub.Theme
{
    public enum AppTheme { Light, Dark }
    public static class ThemeManager
    {
        private static readonly string SettingsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HoKHub", "theme.txt");

        public static AppTheme Current { get; private set; } = AppTheme.Light;

        public static void Initialize() => ApplyTheme(LoadTheme());

        public static void Toggle()
        {
            ApplyTheme(Current == AppTheme.Light ? AppTheme.Dark : AppTheme.Light);
            SaveTheme();
        }

        private static void SaveTheme()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
                File.WriteAllText(SettingsPath, Current.ToString());
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private static void ApplyTheme(AppTheme theme)
        {
            var dictionaries = Application.Current.Resources.MergedDictionaries;
            var next = new ResourceDictionary
            {
                Source = new Uri($"Theme/Color.{theme}.xaml", UriKind.Relative)
            };

            var old = dictionaries.FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Theme/Color."));

            if (old != null)
            {
                dictionaries[dictionaries.IndexOf(old)] = next;
            } else
            {
                dictionaries.Insert(0, next);
            }
            Current = theme;
        }

        private static AppTheme LoadTheme()
        {
            try
            {
                if (File.Exists(SettingsPath) && File.ReadAllText(SettingsPath).Trim() == nameof(AppTheme.Dark))
                {
                    return AppTheme.Dark;
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return AppTheme.Light;
        }
    }
}
