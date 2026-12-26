using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace AppEntradaSalidaDESO.Converters
{
    /// <summary>true si el texto es igual al parámetro (RadioButton de dirección "up"/"down").</summary>
    public class StringEqualsConverter : IValueConverter
    {
        public static readonly StringEqualsConverter Instance = new();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => string.Equals(value?.ToString(), parameter?.ToString(), StringComparison.OrdinalIgnoreCase);

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is true ? parameter?.ToString() ?? "" : Binding.DoNothing;
    }

    /// <summary>Visible si el texto no está vacío.</summary>
    public class NotEmptyToVisibilityConverter : IValueConverter
    {
        public static readonly NotEmptyToVisibilityConverter Instance = new();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => string.IsNullOrWhiteSpace(value as string) ? Visibility.Collapsed : Visibility.Visible;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
    }
}
