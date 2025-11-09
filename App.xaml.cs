using System.Configuration;
using System.Data;
using System.Windows;

namespace НикитенкоWPF2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ThemeHelper.ApplySaved();
        }

        public static void SwitchToDarkTheme()
        {
            var dict = new ResourceDictionary { Source = new Uri("/Styles/Colors/Dark.xaml", UriKind.Relative) };
            Application.Current.Resources.MergedDictionaries[0] = dict;
        }

        public static void SwitchToLightTheme()
        {
            var dict = new ResourceDictionary { Source = new Uri("/Styles/Colors/Default.xaml", UriKind.Relative) };
            Application.Current.Resources.MergedDictionaries[0] = dict;
        }

    }

}
