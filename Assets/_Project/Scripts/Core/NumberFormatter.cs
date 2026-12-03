namespace DeforestTheForest.Core
{
    /// <summary>
    /// Compact double formatter (K/M/B/T). Delegates to <see cref="CurrencyFormatter"/> so HUD,
    /// tooltips, and economy code share one suffix table.
    /// </summary>
    public static class NumberFormatter
    {
        /// <summary>Formats a plain quantity with K/M/B/T suffixes.</summary>
        public static string Format(double amount)
        {
            return CurrencyFormatter.FormatNumber(amount);
        }

        /// <summary>Formats a monetary amount (default "$" prefix).</summary>
        public static string FormatCurrency(double amount, string currencySymbol = "$")
        {
            return CurrencyFormatter.Format(amount, currencySymbol);
        }
    }
}
