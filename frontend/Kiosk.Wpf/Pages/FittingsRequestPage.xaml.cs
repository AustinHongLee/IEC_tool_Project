using System.Windows.Controls;
using Kiosk.Wpf.ViewModels;

namespace Kiosk.Wpf.Pages
{
    public partial class FittingsRequestPage : Page
    {
        public FittingsRequestPage()
        {
            InitializeComponent();
            this.DataContext = new FittingsRequestViewModel();
        }
    }
}

