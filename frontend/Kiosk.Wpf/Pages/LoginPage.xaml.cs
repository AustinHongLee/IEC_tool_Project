using System.Windows.Controls;
using Kiosk.Wpf.ViewModels;

namespace Kiosk.Wpf.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            var vm = new LoginViewModel();
            vm.LoginSucceeded += user => this.NavigationService?.Navigate(new LoadingPage(user));
            this.DataContext = vm;
        }
    }
}
