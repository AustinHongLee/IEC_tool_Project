using Kiosk.Wpf.Services;
using Kiosk.Wpf.Utils;

namespace Kiosk.Wpf.ViewModels
{
    public class MainShellViewModel : BaseViewModel
    {
        private string _currentUser = SessionManager.Instance.CurrentUser ?? string.Empty;
        public string CurrentUser { get => _currentUser; set => SetProperty(ref _currentUser, value); }

        public RelayCommand NavigateFittingsCommand { get; }
        public RelayCommand NavigateMaterialCommand { get; }
        public RelayCommand NavigateHistoryCommand { get; }
        public RelayCommand LogoutCommand { get; }
    public RelayCommand NavigateSettingsCommand { get; }

        public event System.Action? NavigateFittingsRequested;
        public event System.Action? NavigateMaterialRequested;
        public event System.Action? NavigateHistoryRequested;
        public event System.Action? LogoutRequested;
    public event System.Action? NavigateSettingsRequested;

        public MainShellViewModel()
        {
            NavigateFittingsCommand = new RelayCommand(_ => NavigateFittingsRequested?.Invoke());
            NavigateMaterialCommand = new RelayCommand(_ => NavigateMaterialRequested?.Invoke());
            NavigateHistoryCommand = new RelayCommand(_ => NavigateHistoryRequested?.Invoke());
            LogoutCommand = new RelayCommand(_ => { SessionManager.Instance.SignOut(); LogoutRequested?.Invoke(); });
            NavigateSettingsCommand = new RelayCommand(_ => NavigateSettingsRequested?.Invoke());
        }
    }
}
