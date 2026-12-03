using NotesApp.Data;
using System.Configuration;
using System.Data;
using System.Windows;

namespace NotesApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Вызов очистки при старте
            FileService.CleanupAttachments();

            double savedSize = NotesApp.Properties.Settings.Default.AppFontSize;
            if (savedSize > 0)
            {
                Current.Resources["GlobalFontSize"] = savedSize;
            }

            string savedTheme = NotesApp.Properties.Settings.Default.AppTheme;
            if (savedTheme == "Тёмная")
            {
                var darkTheme = new ResourceDictionary { Source = new Uri("DarkTheme.xaml", UriKind.Relative) };
                Current.Resources.MergedDictionaries[0] = darkTheme;
            }
            else
            {
                var lightTheme = new ResourceDictionary { Source = new Uri("LightTheme.xaml", UriKind.Relative) };
                Current.Resources.MergedDictionaries[0] = lightTheme;
            }
        }
    }
}
