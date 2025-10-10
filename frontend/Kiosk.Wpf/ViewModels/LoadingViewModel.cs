using System;
using System.Net.Http;
using System.Threading.Tasks;
using Kiosk.Wpf.Services.Api;
using Kiosk.Wpf.Utils;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Kiosk.Wpf.ViewModels
{
    public class LoadingViewModel : BaseViewModel
    {
        private readonly string _user;
        private bool _hasError;
    private string _status = "正在嘗試自動發現後端…";
        private string _errorMessage = string.Empty;
    private string _baseUrl = string.Empty;
    private string _overrideBaseUrl = string.Empty;

        public event Action? Ready;
        public event Action? BackToLogin;

        public bool HasError { get => _hasError; set => SetProperty(ref _hasError, value); }
        public string Status { get => _status; set => SetProperty(ref _status, value); }
        public string ErrorMessage { get => _errorMessage; set => SetProperty(ref _errorMessage, value); }
    public string BaseUrl { get => _baseUrl; set => SetProperty(ref _baseUrl, value); }
    public string OverrideBaseUrl { get => _overrideBaseUrl; set => SetProperty(ref _overrideBaseUrl, value); }

    public RelayCommand RetryCommand { get; }
        public RelayCommand ContinueCommand { get; }
        public RelayCommand CancelCommand { get; }
    public RelayCommand ApplyBaseUrlCommand { get; }
    public RelayCommand ClearOverrideCommand { get; }

        public LoadingViewModel(string user)
        {
            _user = user;
            RetryCommand = new RelayCommand(async _ => await RunAsync());
            ContinueCommand = new RelayCommand(_ => Ready?.Invoke());
            CancelCommand = new RelayCommand(_ => BackToLogin?.Invoke());
            ApplyBaseUrlCommand = new RelayCommand(async _ =>
            {
                if (!string.IsNullOrWhiteSpace(OverrideBaseUrl))
                {
                    Environment.SetEnvironmentVariable("KIOSK_API_FORCE_BASE_URL", OverrideBaseUrl.Trim(), EnvironmentVariableTarget.Process);
                    Status = "已套用自訂 BaseUrl，重新檢查…";
                    await RunAsync();
                }
            });
            ClearOverrideCommand = new RelayCommand(async _ =>
            {
                Environment.SetEnvironmentVariable("KIOSK_API_FORCE_BASE_URL", null, EnvironmentVariableTarget.Process);
                Status = "已清除自訂 BaseUrl，改用自動發現/設定檔/預設…";
                await RunAsync();
            });

            // fire and forget
            _ = RunAsync();
        }

        private async Task RunAsync()
        {
            HasError = false;
            ErrorMessage = string.Empty;
            Status = "正在嘗試自動發現後端…";

            var cfg = ReadConfig();
            var maxAttempts = cfg.retryCount;
            var delayMs = cfg.retryDelayMs;
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    // 觸發 ApiClientFactory 的載入流程（內含自動發現），並以 /menu 做健康檢查
                    var api = ApiClientFactory.Create();
                    BaseUrl = (api as ApiClient)?.BaseUrl ?? string.Empty;

                    Status = $"檢查連線（第 {attempt}/{maxAttempts} 次）…\n{BaseUrl}";
                    using var cts = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(3));
                    await api.GetMenuAsync();

                    Status = "準備完成，即將進入系統…";
                    // 記住成功的 BaseUrl，讓換機也能自動使用
                    if (!string.IsNullOrWhiteSpace(BaseUrl))
                    {
                        Services.Preferences.AppPreferences.SetLastKnownBaseUrl(BaseUrl);
                    }
                    await Task.Delay(300);
                    Ready?.Invoke();
                    return;
                }
                catch (Exception ex)
                {
                    if (attempt == maxAttempts)
                    {
                        // 最後一次失敗時，嘗試本機候選位址快速探測以自動矯正
                        Status = "嘗試本機候選位址…";
                        var fixedUrl = await TryProbeLocalCandidatesAsync();
                        if (!string.IsNullOrWhiteSpace(fixedUrl))
                        {
                            // 成功探測到，直接使用並進入系統
                            BaseUrl = fixedUrl;
                            Services.Preferences.AppPreferences.SetLastKnownBaseUrl(BaseUrl);
                            Environment.SetEnvironmentVariable("KIOSK_API_FORCE_BASE_URL", BaseUrl, EnvironmentVariableTarget.Process);
                            Status = "已自動修正 BaseUrl，準備進入系統…";
                            await Task.Delay(300);
                            Ready?.Invoke();
                            return;
                        }

                        HasError = true;
                        ErrorMessage = $"{ex.Message}\n請確認後端已啟動，或在上方按「重試」。\n目前目標：{BaseUrl}";
                        Status = "自動發現或連線檢查失敗。";
                    }
                    else
                    {
                        Status = $"連線失敗，{delayMs}ms 後重試（{attempt}/{maxAttempts}）…\n{BaseUrl}";
                        await Task.Delay(delayMs);
                    }
                }
            }
        }

        private static IEnumerable<string> GetLocalCandidates()
        {
            var cfg = ReadConfig();
            foreach (var u in cfg.localCandidates) yield return u;
        }

        private static async Task<bool> ProbeAsync(string url)
        {
            try
            {
                using var client = new HttpClient { BaseAddress = new Uri(url), Timeout = TimeSpan.FromSeconds(1.5) };
                using var resp = await client.GetAsync("/menu");
                return resp.IsSuccessStatusCode;
            }
            catch { return false; }
        }

        private static async Task<string?> TryProbeLocalCandidatesAsync()
        {
            foreach (var url in GetLocalCandidates())
            {
                if (await ProbeAsync(url))
                {
                    return url;
                }
            }
            return null;
        }

        private static (int retryCount, int retryDelayMs, int discoveryTimeoutMs, List<string> localCandidates) ReadConfig()
        {
            try
            {
                // 嘗試兩個位置：執行目錄與 AppBase
                string[] candidates = new[]
                {
                    Path.Combine(Directory.GetCurrentDirectory(), "appsettings.Development.json"),
                    Path.Combine(AppContext.BaseDirectory ?? string.Empty, "appsettings.Development.json"),
                };
                foreach (var path in candidates)
                {
                    if (!File.Exists(path)) continue;
                    var json = File.ReadAllText(path);
                    using var doc = JsonDocument.Parse(json);
                    var api = doc.RootElement.GetProperty("Api");
                    var retry = api.TryGetProperty("RetryCount", out var rc) ? rc.GetInt32() : 3;
                    var delay = api.TryGetProperty("RetryDelayMs", out var rd) ? rd.GetInt32() : 1000;
                    var disc = api.TryGetProperty("DiscoveryTimeoutMs", out var dt) ? dt.GetInt32() : 800;
                    var list = new List<string>();
                    if (api.TryGetProperty("LocalCandidates", out var lc) && lc.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var el in lc.EnumerateArray())
                        {
                            var s = el.GetString();
                            if (!string.IsNullOrWhiteSpace(s)) list.Add(s!.TrimEnd('/'));
                        }
                    }
                    if (list.Count == 0)
                    {
                        list.Add("http://127.0.0.1:8000");
                        list.Add("http://localhost:8000");
                        list.Add("http://host.docker.internal:8000");
                    }
                    return (Math.Max(1, retry), Math.Max(200, delay), Math.Max(300, disc), list);
                }
            }
            catch { }
            return (3, 1000, 800, new List<string>{"http://127.0.0.1:8000","http://localhost:8000","http://host.docker.internal:8000"});
        }
    }
}
