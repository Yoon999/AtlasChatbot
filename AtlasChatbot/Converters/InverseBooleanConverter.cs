using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace AtlasChatbot.Converters;

public class InverseBooleanConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool booleanValue = false;
        if (value is bool b)
        {
            booleanValue = b;
        }

        // If parameter is "Visible", return Visibility instead of bool
        if (parameter is string s && s.Equals("Visible", StringComparison.OrdinalIgnoreCase))
        {
            return !booleanValue ? Visibility.Visible : Visibility.Collapsed;
        }

        return !booleanValue;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
