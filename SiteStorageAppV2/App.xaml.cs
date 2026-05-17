using System.Windows;
using SiteStorageAppV2.Services;
using SiteStorageAppV2.Views;

namespace SiteStorageAppV2
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            DbInitializer.Initialize();
            var window = new LoginWindow();
            window.Show();
        }
    }
}