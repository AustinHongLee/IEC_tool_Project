using Kiosk.Wpf.Services;
using Kiosk.Wpf.Services.Api;
using Kiosk.Wpf.Utils;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace Kiosk.Wpf.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username = string.Empty;
        public string Username { get => _username; set => SetProperty(ref _username, value); }

        private string _password = string.Empty;
        public string Password { get => _password; set => SetProperty(ref _password, value); }

        public RelayCommand LoginCommand { get; }

        public event Action<string>? LoginSucceeded;

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(async _ => await DoLoginAsync(), _ => CanLogin());
        }

        private bool CanLogin() => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);

        private async Task DoLoginAsync()
        {
            try
            {
                var api = ApiClientFactory.Create();
                var resp = await api.LoginAsync(Username, Password);
                SessionManager.Instance.AccessToken = resp.access_token;
                SessionManager.Instance.CurrentUser = resp.username;
                LoginSucceeded?.Invoke(resp.username);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"登入失敗: {ex.Message}");
            }
        }
    }
}
