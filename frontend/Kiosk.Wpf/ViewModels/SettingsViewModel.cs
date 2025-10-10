using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using Kiosk.Wpf.Services.Preferences;
using Kiosk.Wpf.Utils;

namespace Kiosk.Wpf.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private string _currentBaseUrl = string.Empty;
        private string _overrideBaseUrl = string.Empty;
        private string _selectedServer = string.Empty;

        public string CurrentBaseUrl { get => _currentBaseUrl; set => SetProperty(ref _currentBaseUrl, value); }
        public string OverrideBaseUrl { get => _overrideBaseUrl; set => SetProperty(ref _overrideBaseUrl, value); }
        public string SelectedServer { get => _selectedServer; set => SetProperty(ref _selectedServer, value); }

        public ObservableCollection<string> DiscoveredServers { get; } = new ObservableCollection<string>();

        public RelayCommand ApplyOverrideCommand { get; }
        public RelayCommand ClearOverrideCommand { get; }
        public RelayCommand RescanCommand { get; }
        public RelayCommand UseSelectedCommand { get; }
        public RelayCommand ClearLastKnownCommand { get; }
        public RelayCommand OpenConfigFolderCommand { get; }

        public SettingsViewModel()
        {
            // show current
            try
            {
                var api = Services.Api.ApiClientFactory.Create();
                if (api is Services.Api.ApiClient impl)
                    CurrentBaseUrl = impl.BaseUrl;
            }
            catch { }

            ApplyOverrideCommand = new RelayCommand(_ =>
            {
                if (!string.IsNullOrWhiteSpace(OverrideBaseUrl))
                {
                    Environment.SetEnvironmentVariable("KIOSK_API_FORCE_BASE_URL", OverrideBaseUrl.Trim(), EnvironmentVariableTarget.Process);
                    CurrentBaseUrl = OverrideBaseUrl.Trim();
                }
            });

            ClearOverrideCommand = new RelayCommand(_ =>
            {
                Environment.SetEnvironmentVariable("KIOSK_API_FORCE_BASE_URL", null, EnvironmentVariableTarget.Process);
            });

            RescanCommand = new RelayCommand(_ =>
            {
                DiscoveredServers.Clear();
                var list = Services.Discovery.ApiDiscovery.DiscoverMultiple(1200);
                foreach (var s in list) DiscoveredServers.Add(s);
            });

            UseSelectedCommand = new RelayCommand(_ =>
            {
                if (!string.IsNullOrWhiteSpace(SelectedServer))
                {
                    OverrideBaseUrl = SelectedServer;
                    Environment.SetEnvironmentVariable("KIOSK_API_FORCE_BASE_URL", SelectedServer.Trim(), EnvironmentVariableTarget.Process);
                    CurrentBaseUrl = SelectedServer.Trim();
                }
            });

            ClearLastKnownCommand = new RelayCommand(_ =>
            {
                // 清空偏好檔案
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Kiosk.Wpf");
                var file = Path.Combine(dir, "config.json");
                try { if (File.Exists(file)) File.Delete(file); } catch { }
            });

            OpenConfigFolderCommand = new RelayCommand(_ =>
            {
                var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Kiosk.Wpf");
                try { Directory.CreateDirectory(dir); Process.Start(new ProcessStartInfo { FileName = dir, UseShellExecute = true }); } catch { }
            });
        }
    }
}
