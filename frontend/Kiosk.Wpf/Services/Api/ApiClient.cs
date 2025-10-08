using Kiosk.Wpf.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Kiosk.Wpf.Services.Api
{
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _http;
        public ApiClient(HttpClient http)
        {
            _http = http;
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
    }
}
