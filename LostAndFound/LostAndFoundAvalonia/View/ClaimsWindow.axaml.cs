using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace LostAndFound.Avalonia.View
{
    public partial class ClaimsWindow : Window
    {
        public ClaimsWindow()
        {
            InitializeComponent();
        }
    }

    /// <summary>Converts IsApproved bool to display text.</summary>
    public class ApprovedTextConverter : IValueConverter
    {
        public static readonly ApprovedTextConverter Instance = new();
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is true ? "✓ Genehmigt" : "Ausstehend";
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Converts IsApproved bool to foreground color.</summary>
    public class ApprovedColorConverter : IValueConverter
    {
        public static readonly ApprovedColorConverter Instance = new();
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is true
                ? new SolidColorBrush(Color.Parse("#38A169"))
                : new SolidColorBrush(Color.Parse("#ED8936"));
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    /// <summary>Converts IsEditing bool to form title.</summary>
    public class EditingTitleConverter : IValueConverter
    {
        public static readonly EditingTitleConverter Instance = new();
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => value is true ? "Anspruch bearbeiten" : "Neuer Anspruch";
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
