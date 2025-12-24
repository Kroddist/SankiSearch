using System.Globalization;
using Microsoft.Maui.Controls;
namespace Sanki.Converters;
public class IsNotEmptyConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == null)
            return false;
        if (value is string str)
            return !string.IsNullOrWhiteSpace(str);
        if (value is System.Collections.ICollection collection)
            return collection.Count > 0;
        return true;
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}