using Kiosk.Wpf.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace Kiosk.Wpf.Services.Api
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _http;
        public string BaseUrl { get; }
        public ApiClient(HttpClient http)
        {
            _http = http;
            // 合理的 API 呼叫逾時，避免 UI 等太久
            _http.Timeout = TimeSpan.FromSeconds(3);
            _http.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
            BaseUrl = _http.BaseAddress?.ToString()?.TrimEnd('/') ?? string.Empty;
        }

        public async Task<IReadOnlyList<MenuItem>> GetMenuAsync()
        {
            var result = await _http.GetFromJsonAsync<List<MenuItem>>("/menu");
            return result ?? new List<MenuItem>();
        }

        public async Task<CreateOrderResponse> CreateOrderAsync(CreateOrderRequest request)
        {
            var resp = await _http.PostAsJsonAsync("/orders", request);
            resp.EnsureSuccessStatusCode();
            var data = await resp.Content.ReadFromJsonAsync<CreateOrderResponse>();
            return data ?? new CreateOrderResponse();
        }

        public async Task<FittingCatalogItem> GetFittingCatalogAsync()
        {
            var catalog = await _http.GetFromJsonAsync<FittingCatalogItem>("/fittings/catalog");
            return catalog ?? new FittingCatalogItem();
        }

        public async Task<FittingDictionary> GetFittingDictionaryAsync()
        {
            var dict = await _http.GetFromJsonAsync<FittingDictionary>("/fittings/dictionary");
            return dict ?? new FittingDictionary();
        }

        public async Task<ComputeResponse> ComputeFittingAsync(string nps, string sch)
        {
            var resp = await _http.PostAsJsonAsync("/fittings/compute", new { nps, sch });
            resp.EnsureSuccessStatusCode();
            var data = await resp.Content.ReadFromJsonAsync<ComputeResponse>();
            return data ?? new ComputeResponse();
        }

        public async Task<FittingSubmitResponse> SubmitFittingRequestsAsync(IReadOnlyList<FittingRequestItem> items)
        {
            var req = new FittingSubmitRequest { items = items.ToArray() };
            var resp = await _http.PostAsJsonAsync("/fittings/requests", req);
            resp.EnsureSuccessStatusCode();
            var data = await resp.Content.ReadFromJsonAsync<FittingSubmitResponse>();
            return data ?? new FittingSubmitResponse();
        }

        public async Task<AuthLoginResponse> LoginAsync(string username, string password)
        {
            var resp = await _http.PostAsJsonAsync("/auth/login", new { username, password });
            resp.EnsureSuccessStatusCode();
            var data = await resp.Content.ReadFromJsonAsync<AuthLoginResponse>();
            return data ?? new AuthLoginResponse();
        }
    }

    public static class ApiClientFactory
    {
        public static IApiClient Create()
        {
            var baseUrl = LoadBaseUrl();
            // 可選：關閉 Proxy、信任開發用憑證（自簽）
            var handler = new HttpClientHandler();
            var useProxyEnv = Environment.GetEnvironmentVariable("KIOSK_HTTP_USE_PROXY");
            if (!string.IsNullOrWhiteSpace(useProxyEnv) && useProxyEnv.Equals("false", StringComparison.OrdinalIgnoreCase))
            {
                handler.UseProxy = false;
            }
            var trustAllEnv = Environment.GetEnvironmentVariable("KIOSK_DEV_TRUST_ALL");
            if (!string.IsNullOrWhiteSpace(trustAllEnv) && (trustAllEnv == "1" || trustAllEnv.Equals("true", StringComparison.OrdinalIgnoreCase)))
            {
                handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            }

            var http = new HttpClient(handler) { BaseAddress = new Uri(baseUrl) };
            var token = Services.SessionManager.Instance.AccessToken;
            if (!string.IsNullOrWhiteSpace(token))
            {
                http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            return new ApiClient(http);
        }

        private static string LoadBaseUrl()
        {
            // -1) 使用者強制指定（UI 或外部設定）
            var force = Environment.GetEnvironmentVariable("KIOSK_API_FORCE_BASE_URL");
            if (!string.IsNullOrWhiteSpace(force))
            {
                return force.TrimEnd('/');
            }

            // -0.5) 上次成功的 BaseUrl（跨機交接時免調整）
            var last = Services.Preferences.AppPreferences.GetLastKnownBaseUrl();
            if (!string.IsNullOrWhiteSpace(last))
            {
                return last.TrimEnd('/');
            }

            // 0) 嘗試自動發現（UDP 廣播，由 backend 發送 beacon）
            try
            {
                var auto = Services.Discovery.ApiDiscovery.TryDiscoverUrl();
                if (!string.IsNullOrWhiteSpace(auto))
                {
                    return auto!.TrimEnd('/');
                }
            }
            catch { }

            // 1) 環境變數優先（跨機/不同環境時不用改檔）
            var env = Environment.GetEnvironmentVariable("KIOSK_API_BASE_URL");
            if (!string.IsNullOrWhiteSpace(env))
            {
                return env.TrimEnd('/');
            }

            // 2) 設定檔：嘗試目前工作目錄與 AppBase 目錄
            string[] candidates = new[]
            {
                Path.Combine(Directory.GetCurrentDirectory(), "appsettings.Development.json"),
                Path.Combine(AppContext.BaseDirectory ?? string.Empty, "appsettings.Development.json"),
            };

            foreach (var path in candidates)
            {
                try
                {
                    if (File.Exists(path))
                    {
                        var json = File.ReadAllText(path);
                        using var doc = JsonDocument.Parse(json);
                        var url = doc.RootElement.GetProperty("Api").GetProperty("BaseUrl").GetString();
                        if (!string.IsNullOrWhiteSpace(url))
                        {
                            return url!.TrimEnd('/');
                        }
                    }
                }
                catch
                {
                    // 忽略單一路徑錯誤，嘗試下一個候選路徑
                }
            }

            // 3) 本機候選（嘗試 localhost 與 127.0.0.1）
            return "http://127.0.0.1:8000";
        }
    }
}
