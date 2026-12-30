using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Currency_ConverterApp
{
    public static class FavoritesStore
    {
        private static readonly string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "favorites.json");

        public static List<string> Load()
        {
            if (!File.Exists(FilePath))
            {
                var defaults = new List<string> { "USD/EUR", "EUR/GBP", "USD/SAR" };
                Save(defaults);
                return defaults;
            }

            var json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }

        public static void Save(IEnumerable<string> pairs)
        {
            var cleaned = pairs
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => p.Trim().ToUpperInvariant())
                .Distinct()
                .ToList();

            var json = JsonSerializer.Serialize(cleaned, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        public static bool Add(string pair)
        {
            if (string.IsNullOrWhiteSpace(pair)) return false;
            var list = Load();
            var normalized = pair.Trim().ToUpperInvariant();
            if (list.Any(x => string.Equals(x, normalized, StringComparison.OrdinalIgnoreCase)))
                return false;

            list.Add(normalized);
            Save(list);
            return true;
        }
    }
}