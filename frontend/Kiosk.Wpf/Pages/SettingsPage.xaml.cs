using System.Windows.Controls;
using Kiosk.Wpf.ViewModels;

namespace Kiosk.Wpf.Pages
{
    public partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
            DataContext = new SettingsViewModel();
        }
    }
}
