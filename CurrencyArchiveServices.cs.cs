using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Currency_ConverterApp
{
    public sealed class RateSnapshot
    {
        public string BaseCurrency { get; set; } = "USD";
        public Dictionary<string, decimal> Rates { get; set; } = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
    }

    public interface ICurrencyArchiveService
    {
        IReadOnlyDictionary<DateTime, RateSnapshot> Archive { get; }
        DateTime? LatestDate { get; }
        void LoadFromFiles(IEnumerable<string> filePaths, out List<string> errors);
    }

    public sealed class CurrencyArchiveService : ICurrencyArchiveService
    {
        private readonly SortedDictionary<DateTime, RateSnapshot> _archive = new SortedDictionary<DateTime, RateSnapshot>();

        public IReadOnlyDictionary<DateTime, RateSnapshot> Archive => _archive;
        public DateTime? LatestDate => _archive.Count > 0 ? _archive.Keys.Last() : (DateTime?)null;

        public void LoadFromFiles(IEnumerable<string> filePaths, out List<string> errors)
        {
            errors = new List<string>();
            _archive.Clear();

            if (filePaths == null) return;

            foreach (string path in filePaths)
            {
                if (!File.Exists(path))
                {
                    errors.Add($"الملف غير موجود: {path}");
                    continue;
                }

                try
                {
                    string json = File.ReadAllText(path);
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    DateTime date = ExtractDateFromFileName(path, root);
                    string baseCurrency = root.TryGetProperty("base", out var baseProp)
                        ? baseProp.GetString() ?? "USD"
                        : "USD";

                    var rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                    if (root.TryGetProperty("rates", out var ratesProp) && ratesProp.ValueKind == JsonValueKind.Object)
                    {
                        foreach (var prop in ratesProp.EnumerateObject())
                        {
                            if (prop.Value.TryGetDecimal(out decimal val))
                                rates[prop.Name] = val;
                        }
                    }

                    if (!rates.ContainsKey(baseCurrency))
                        rates[baseCurrency] = 1m;

                    _archive[date.Date] = new RateSnapshot
                    {
                        BaseCurrency = baseCurrency,
                        Rates = rates
                    };
                }
                catch (Exception ex)
                {
                    errors.Add($"خطأ في قراءة {Path.GetFileName(path)}: {ex.Message}");
                }
            }
        }

        private static DateTime ExtractDateFromFileName(string path, JsonElement root)
        {
            if (root.TryGetProperty("date", out var dateProp) &&
                DateTime.TryParse(dateProp.GetString(), out DateTime parsedDate))
            {
                return parsedDate.Date;
            }

            string fileName = Path.GetFileNameWithoutExtension(path);
            if (DateTime.TryParse(fileName, out DateTime fileDate))
                return fileDate.Date;

            return DateTime.Today;
        }
    }
}