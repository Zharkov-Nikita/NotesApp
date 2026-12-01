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
        }
    }
}
