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
        public ApiClient(HttpClient http)
        {
            _http = http;
            _http.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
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
            var http = new HttpClient { BaseAddress = new Uri(baseUrl) };
            var token = Services.SessionManager.Instance.AccessToken;
            if (!string.IsNullOrWhiteSpace(token))
            {
                http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            return new ApiClient(http);
        }

        private static string LoadBaseUrl()
        {
            try
            {
                var json = File.ReadAllText("appsettings.Development.json");
                using var doc = JsonDocument.Parse(json);
                return doc.RootElement.GetProperty("Api").GetProperty("BaseUrl").GetString() ?? "http://127.0.0.1:8000";
            }
            catch
            {
                return "http://127.0.0.1:8000";
            }
        }
    }
}
