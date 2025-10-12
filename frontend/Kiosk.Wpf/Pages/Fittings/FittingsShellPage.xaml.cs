using System;
using System.Windows.Controls;
using System.Windows.Navigation;
using Kiosk.Wpf.ViewModels;

namespace Kiosk.Wpf.Pages.Fittings
{
    public partial class FittingsShellPage : Page
    {
        private readonly FittingsRequestViewModel _vm;

        public FittingsShellPage()
        {
            InitializeComponent();
            _vm = new FittingsRequestViewModel();
            this.DataContext = _vm;
            _vm.PropertyChanged += Vm_PropertyChanged;
            NavigateToStep(_vm.Step);
        }

        private void Vm_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(FittingsRequestViewModel.Step))
            {
                NavigateToStep(_vm.Step);
            }
        }

        private void NavigateToStep(int step)
        {
            switch (step)
            {
                case 1:
                    StepFrame.Navigate(new FittingsCategoryPage { DataContext = _vm });
                    break;
                case 2:
                    StepFrame.Navigate(new FittingsTypePage { DataContext = _vm });
                    break;
                case 3:
                    StepFrame.Navigate(new FittingsDetailsPage { DataContext = _vm });
                    break;
                default:
                    StepFrame.Navigate(new FittingsCategoryPage { DataContext = _vm });
                    break;
            }
        }
    }
}
