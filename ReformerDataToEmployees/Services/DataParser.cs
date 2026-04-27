using System.Globalization;

namespace ReformerDataToEmployees.Services
{
    /// <summary>
    /// Утилита для разбора числовых значений из XML-атрибутов.
    /// Поддерживает как точку, так и запятую в качестве десятичного разделителя
    /// (в исходных данных встречается "3001,10" и "1001.1").
    /// </summary>
    public static class DataParser
    {
        public static decimal ParseAmount(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0m;

            // Нормализуем разделитель: запятую заменяем на точку
            string normalized = value.Trim().Replace(',', '.');
            return decimal.Parse(normalized, CultureInfo.InvariantCulture);
        }
    }
}
