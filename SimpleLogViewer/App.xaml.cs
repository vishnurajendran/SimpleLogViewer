using System.IO;
using System.Windows;

namespace SimpleLogViewer
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var mainWindow = new MainWindow();

            // Handle command-line file argument
            if (e.Args.Length > 0)
            {
                string filePath = e.Args[0];

                if (File.Exists(filePath))
                {
                    mainWindow.OpenLogFromArgument(filePath);
                }
                else
                {
                    MessageBox.Show($"File not found:\n{filePath}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

            mainWindow.Show();
        }

    }
}