using System.Collections;
using System.Globalization;

using Noesis;

namespace Bleeders.Interface.Converters;

/// <summary>
/// Shows an element when a value is there: true, a number other than 0, a text that is not empty, a collection with items or any
/// other object; collapses it otherwise. <c>ConverterParameter=Not</c> turns it round.
/// </summary>
public sealed class VisibleConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool shown = IsThere(value);
        if (parameter is "Not")
        {
            shown = !shown;
        }

        if (shown)
        {
            return Visibility.Visible;
        }

        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();

    private static bool IsThere(object value)
    {
        switch (value)
        {
            case null:
                return false;
            case bool flag:
                return flag;
            case int number:
                return number != 0;
            case string text:
                return text.Length > 0;
            case ICollection collection:
                return collection.Count > 0;
            default:
                return true;
        }
    }
}
