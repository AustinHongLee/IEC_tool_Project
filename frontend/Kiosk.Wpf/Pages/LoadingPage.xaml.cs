using System.Windows.Controls;
using Kiosk.Wpf.ViewModels;

namespace Kiosk.Wpf.Pages
{
    public partial class LoadingPage : Page
    {
        public LoadingPage(string user)
        {
            InitializeComponent();
            var vm = new LoadingViewModel(user);
            vm.Ready += () => this.NavigationService?.Navigate(new MainShell(user));
            vm.BackToLogin += () => this.NavigationService?.Navigate(new LoginPage());
            this.DataContext = vm;
        }
    }
}
