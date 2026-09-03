using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SimpleLauncher
{
    public class LauncherSettings
    {
        public string ParentalPin { get; set; } = "";
        public string BackgroundPath { get; set; } = "";
        public bool LaunchOnStartup { get; set; } = false;
        public List<Shortcut> Shortcuts { get; set; } = new List<Shortcut>();
        public bool SetupCompleted { get; set; } = false;

        public static string SavePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

        public static LauncherSettings Load()
        {
            if (!File.Exists(SavePath))
            {
                var defaultSettings = new LauncherSettings();
                defaultSettings.Save();
                return defaultSettings;
            }

            string json = File.ReadAllText(SavePath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var settings = new LauncherSettings();

            if (root.TryGetProperty("Shortcuts", out var shortcutsElement) && shortcutsElement.ValueKind == JsonValueKind.Array)
            {
                var list = new List<Shortcut>();
                foreach (var item in shortcutsElement.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.String)
                    {
                        string path = item.GetString()!;
                        list.Add(new Shortcut
                        {
                            Name = Path.GetFileNameWithoutExtension(path),
                            Path = path,
                            Arguments = ""
                        });
                    }
                    else if (item.ValueKind == JsonValueKind.Object)
                    {
                        var shortcut = JsonSerializer.Deserialize<Shortcut>(item.GetRawText());
                        if (shortcut != null)
                            list.Add(shortcut);
                    }
                }
                settings.Shortcuts = list;
            }

            if (root.TryGetProperty("ParentalPin", out var ppin))
                settings.ParentalPin = ppin.GetString() ?? "";


            if (root.TryGetProperty("BackgroundPath", out var bp))
                settings.BackgroundPath = bp.GetString() ?? "";

            if (root.TryGetProperty("LaunchOnStartup", out var los))
                settings.LaunchOnStartup = los.GetBoolean();

            if (root.TryGetProperty("SetupCompleted", out var sc))
                settings.SetupCompleted = sc.GetBoolean();


            return settings;
        }

        public void Save()
        {
            var dir = Path.GetDirectoryName(SavePath);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(SavePath, json);
        }

        public class Shortcut
        {
            public string Name { get; set; } = "";
            public string Path { get; set; } = "";
            public string Arguments { get; set; } = "";
            public string IconPath { get; set; } = "";
            public bool RequiresCode { get; set; } = false;
        }
    }
}
