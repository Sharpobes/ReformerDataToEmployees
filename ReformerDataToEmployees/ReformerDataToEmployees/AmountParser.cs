using System.Globalization;

namespace ReformerDataToEmployees
{
    /// <summary>
    /// Разбирает строковое представление числа, поддерживая
    /// как точку, так и запятую в качестве десятичного разделителя.
    /// </summary>
    internal static class AmountParser
    {
        public static decimal Parse(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0m;

            // Нормализуем: заменяем запятую на точку ("3001,10" → "3001.10")
            value = value.Trim().Replace(',', '.');
            return decimal.Parse(value, CultureInfo.InvariantCulture);
        }
    }
}
