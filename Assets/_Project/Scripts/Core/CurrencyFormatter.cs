using System;
using System.Globalization;

namespace DeforestTheForest.Core
{
    public static class CurrencyFormatter
    {
        private static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Qa", "Qi" };

        public static string Format(double amount, string currencySymbol = "$")
        {
            if (double.IsNaN(amount) || double.IsInfinity(amount))
            {
                return $"{currencySymbol}0";
            }

            bool negative = amount < 0d;
            double absValue = Math.Abs(amount);
            string sign = negative ? "-" : string.Empty;

            if (absValue < 1000d)
            {
                return $"{sign}{currencySymbol}{Math.Floor(absValue).ToString("N0", CultureInfo.InvariantCulture)}";
            }

            int suffixIndex = 0;
            while (absValue >= 1000d && suffixIndex < Suffixes.Length - 1)
            {
                absValue /= 1000d;
                suffixIndex++;
            }

            string format = absValue >= 100d ? "F0" : absValue >= 10d ? "F1" : "F2";
            return $"{sign}{currencySymbol}{absValue.ToString(format, CultureInfo.InvariantCulture)}{Suffixes[suffixIndex]}";
        }
    }
}
