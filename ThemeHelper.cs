using System;
using System.Windows;

namespace НикитенкоWPF2
{
    public class ThemeHelper
    {
        private static readonly string[] ThemePaths = {
            "/Styles/Colors/Default.xaml",
            "/Styles/Colors/Dark.xaml"
        };

        public static string Current
        {
            get => string.IsNullOrEmpty(Properties.Settings.Default.ThemePath)
                ? ThemePaths[0]
                : Properties.Settings.Default.ThemePath;
            set
            {
                Properties.Settings.Default.ThemePath = value;
                Properties.Settings.Default.Save();
            }
        }

        public static void Apply(string themePath)
        {
            var newDict = new ResourceDictionary { Source = new Uri(themePath, UriKind.Relative) };
            var merged = Application.Current.Resources.MergedDictionaries;

            int colorIndex = -1;
            for (int i = 0; i < merged.Count; i++)
            {
                var src = merged[i].Source?.ToString();
                if (src != null && src.Contains("Colors/"))
                {
                    colorIndex = i;
                    break;
                }
            }

            if (colorIndex >= 0)
            {
                merged[colorIndex] = newDict;
            }
            else
            {
                merged.Insert(2, newDict);
            }

            Current = themePath;
        }

        public static void ApplySaved() => Apply(Current);

        public static void Toggle()
        {
            string newTheme = Current == ThemePaths[0] ? ThemePaths[1] : ThemePaths[0];
            Apply(newTheme);
        }
    }
}