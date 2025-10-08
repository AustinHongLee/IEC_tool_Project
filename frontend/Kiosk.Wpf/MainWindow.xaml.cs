using Kiosk.Wpf.Models;
using Kiosk.Wpf.Services.Api;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace Kiosk.Wpf
{
    public partial class MainWindow : Window
    {
        private readonly IApiClient _apiClient;
        public ObservableCollection<MenuItem> Menu { get; } = new();

        public MainWindow()
        {
            InitializeComponent();
            var baseUrl = LoadBaseUrl();
            _apiClient = new ApiClient(new HttpClient { BaseAddress = new Uri(baseUrl) });
            MenuGrid.ItemsSource = Menu;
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

        private async void BtnLoadMenu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var items = await _apiClient.GetMenuAsync();
                Menu.Clear();
                foreach (var i in items)
                    Menu.Add(i);
                StatusText.Text = $"載入 {Menu.Count} 筆品項";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"載入失敗: {ex.Message}";
            }
        }

        private async void BtnSubmitOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var orderItems = new System.Collections.Generic.List<OrderItem>();
                foreach (var m in Menu)
                {
                    if (m.quantity > 0)
                    {
                        orderItems.Add(new OrderItem { name = m.name, quantity = m.quantity });
                    }
                }
                var req = new CreateOrderRequest { items = orderItems.ToArray() };
                var resp = await _apiClient.CreateOrderAsync(req);
                StatusText.Text = $"訂單已建立: #{resp.order_id}，總價 {resp.total}";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"送出失敗: {ex.Message}";
            }
        }
    }
}
