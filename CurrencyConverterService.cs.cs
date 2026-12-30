using System;
using System.Collections.Generic;

namespace Currency_ConverterApp
{
    public sealed class CurrencyConverterService
    {
        public decimal Convert(decimal amount, string fromCurrency, string toCurrency, IDictionary<string, decimal> rates)
        {
            if (amount < 0m)
                throw new ArgumentOutOfRangeException(nameof(amount), "المبلغ لا يمكن أن يكون سالباً.");

            if (rates == null || rates.Count == 0)
                throw new InvalidOperationException("قائمة أسعار الصرف فارغة.");

            if (string.Equals(fromCurrency, toCurrency, StringComparison.OrdinalIgnoreCase))
                return amount;

            if (!rates.TryGetValue(fromCurrency, out decimal fromRate) || fromRate <= 0m)
                throw new KeyNotFoundException($"سعر الصرف غير متوفر للعملة: {fromCurrency}");

            if (!rates.TryGetValue(toCurrency, out decimal toRate) || toRate <= 0m)
                throw new KeyNotFoundException($"سعر الصرف غير متوفر للعملة: {toCurrency}");

            decimal amountInBase = amount / fromRate;
            return amountInBase * toRate;
        }
    }
}