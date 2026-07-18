using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BreathingRelax.Converters;

/// <summary>
/// 反转 bool 值（用于互斥可见性绑定）
/// </summary>
public class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is not true;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => value is not true;
}
