using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace LostAndFound.Avalonia.View
{
    /// <summary>
    /// Returns true when the bound string equals the ConverterParameter.
    /// Used to apply CSS-style classes based on Status value in DataGrid cells.
    /// </summary>
    public class StringEqualsConverter : IValueConverter
    {
        public static readonly StringEqualsConverter Instance = new();

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value?.ToString() == parameter?.ToString();

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
