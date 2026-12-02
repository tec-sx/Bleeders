using System.Globalization;

using Noesis;

namespace Bleeders.Interface.Converters;

/// <summary>Turns a flag round, for a control enabled while a view model's flag is off.</summary>
public sealed class NotConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => value is not true;
}
