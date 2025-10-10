using System;
using System.IO;
using System.Text.Json;

namespace Kiosk.Wpf.Services.Preferences
{
    public static class AppPreferences
    {
        private static string ConfigDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Kiosk.Wpf");
        private static string ConfigPath => Path.Combine(ConfigDir, "config.json");

        private class ConfigModel
        {
            public string? LastKnownBaseUrl { get; set; }
        }

        public static string? GetLastKnownBaseUrl()
        {
            try
            {
                if (!File.Exists(ConfigPath)) return null;
                var json = File.ReadAllText(ConfigPath);
                var cfg = JsonSerializer.Deserialize<ConfigModel>(json);
                return string.IsNullOrWhiteSpace(cfg?.LastKnownBaseUrl) ? null : cfg!.LastKnownBaseUrl!.TrimEnd('/');
            }
            catch { return null; }
        }

        public static void SetLastKnownBaseUrl(string baseUrl)
        {
            try
            {
                Directory.CreateDirectory(ConfigDir);
                var cfg = new ConfigModel { LastKnownBaseUrl = baseUrl?.TrimEnd('/') };
                var json = JsonSerializer.Serialize(cfg, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigPath, json);
            }
            catch { /* ignore */ }
        }
    }
}
