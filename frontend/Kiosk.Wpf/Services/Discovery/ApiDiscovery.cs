using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Kiosk.Wpf.Services.Discovery
{
    public static class ApiDiscovery
    {
        // 嘗試透過 UDP 廣播自動發現後端 URL（由 backend/app/main.py 定期廣播）
        // 傳回發現到的 http://<ip>:<port> 或 null
    public static string? TryDiscoverUrl(int timeoutMs = 800)
        {
            try
            {
                using var udp = new UdpClient(AddressFamily.InterNetwork);
                // 綁定到 0.0.0.0:37020 以接收廣播
                udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                udp.Client.ReceiveTimeout = timeoutMs;
                udp.ExclusiveAddressUse = false;
                udp.Client.Bind(new IPEndPoint(IPAddress.Any, 37020));

                var remote = new IPEndPoint(IPAddress.Any, 0);
                var data = udp.Receive(ref remote); // 逾時會擲出 SocketException
                var json = Encoding.UTF8.GetString(data);

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                if (root.TryGetProperty("service", out var service) && service.GetString() == "iec-tool-api")
                {
                    if (root.TryGetProperty("url", out var urlProp))
                    {
                        var url = urlProp.GetString();
                        if (!string.IsNullOrWhiteSpace(url))
                        {
                            return url!.TrimEnd('/');
                        }
                    }
                    // 若沒有 url 欄位，嘗試 host+port 組合
                    var host = root.TryGetProperty("host", out var hostProp) ? hostProp.GetString() : null;
                    var port = root.TryGetProperty("port", out var portProp) ? portProp.GetInt32() : 0;
                    if (!string.IsNullOrWhiteSpace(host) && port > 0)
                    {
                        return $"http://{host}:{port}";
                    }
                }
            }
            catch
            {
                // 靜默失敗，回傳 null 讓呼叫端走下一層策略
            }

            return null;
        }

        public static System.Collections.Generic.List<string> DiscoverMultiple(int timeoutMs = 800)
        {
            var results = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                using var udp = new UdpClient(AddressFamily.InterNetwork);
                udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                udp.Client.ReceiveTimeout = timeoutMs;
                udp.ExclusiveAddressUse = false;
                udp.Client.Bind(new IPEndPoint(IPAddress.Any, 37020));

                var end = DateTime.UtcNow.AddMilliseconds(timeoutMs);
                while (DateTime.UtcNow < end)
                {
                    try
                    {
                        var remote = new IPEndPoint(IPAddress.Any, 0);
                        var data = udp.Receive(ref remote);
                        var json = Encoding.UTF8.GetString(data);
                        using var doc = JsonDocument.Parse(json);
                        var root = doc.RootElement;
                        if (root.TryGetProperty("service", out var service) && service.GetString() == "iec-tool-api")
                        {
                            string? url = null;
                            if (root.TryGetProperty("url", out var urlProp)) url = urlProp.GetString();
                            if (string.IsNullOrWhiteSpace(url))
                            {
                                var host = root.TryGetProperty("host", out var hostProp) ? hostProp.GetString() : null;
                                var port = root.TryGetProperty("port", out var portProp) ? portProp.GetInt32() : 0;
                                if (!string.IsNullOrWhiteSpace(host) && port > 0) url = $"http://{host}:{port}";
                            }
                            if (!string.IsNullOrWhiteSpace(url)) results.Add(url!.TrimEnd('/'));
                        }
                    }
                    catch (SocketException)
                    {
                        break; // timeout or recv error – stop looping
                    }
                }
            }
            catch { }
            return new System.Collections.Generic.List<string>(results);
        }
    }
}
