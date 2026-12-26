using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace AppEntradaSalidaDESO.Converters
{
    /// <summary>
    /// Números en los TextBox aceptando "0,1" y "0.1" por igual. Sin esto WPF usa el formato inglés
    /// y "0,1" se leía como 1 (la coma se tomaba como separador de miles).
    /// </summary>
    public class NumberConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is IFormattable f ? f.ToString(null, CultureInfo.GetCultureInfo("es-ES")) : value?.ToString() ?? "";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!NumberParsing.TryParse(value as string, out var d)) return DependencyProperty.UnsetValue;
            var t = Nullable.GetUnderlyingType(targetType) ?? targetType;
            if (t == typeof(int)) return (int)Math.Round(d);
            if (t == typeof(long)) return (long)Math.Round(d);
            return d;
        }
    }

    public static class NumberParsing
    {
        /// <summary>Lee un número con coma o punto decimal (sin separador de miles).</summary>
        public static bool TryParse(string? text, out double value)
        {
            var s = (text ?? "").Trim().Replace(',', '.').Replace('\'', '.');
            if (s.Length == 0) { value = 0; return true; }
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }
    }
}
