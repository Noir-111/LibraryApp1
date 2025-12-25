using System.Windows;

namespace LibraryApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            MainWindow mainWindow = new MainWindow();

            Current.MainWindow = mainWindow;

            mainWindow.Show();
        }
    }
}
