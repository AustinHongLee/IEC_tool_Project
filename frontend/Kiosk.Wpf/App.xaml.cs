using System.Windows;
using System.Windows.Navigation;

namespace Kiosk.Wpf
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var nav = new NavigationWindow
            {
                ShowsNavigationUI = false,
                Width = 1200,
                Height = 800,
                Title = "Kiosk System"
            };
            nav.Navigate(new Pages.LoginPage());
            nav.Show();
        }
    }
}
