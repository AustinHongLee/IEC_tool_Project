using System.Windows.Controls;
using Kiosk.Wpf.ViewModels;

namespace Kiosk.Wpf.Pages
{
    public partial class MainShell : Page
    {
        public MainShell(string user)
        {
            InitializeComponent();
            var vm = new MainShellViewModel();
            vm.CurrentUser = user;
            vm.NavigateFittingsRequested += () => ContentFrame.Navigate(new Kiosk.Wpf.Pages.Fittings.FittingsShellPage());
            vm.NavigateMaterialRequested += () => ContentFrame.Navigate(new MaterialSearchPage());
            vm.NavigateHistoryRequested += () => ContentFrame.Navigate(new HistoryPage());
            vm.NavigateSettingsRequested += () => ContentFrame.Navigate(new SettingsPage());
            vm.LogoutRequested += () => NavigationService?.Navigate(new LoginPage());
            DataContext = vm;
            ContentFrame.Navigate(new Kiosk.Wpf.Pages.Fittings.FittingsShellPage());
        }
    }
}
