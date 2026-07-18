using System.Globalization;
using System.Windows.Data;

namespace BreathingRelax.Converters;

/// <summary>
/// 秒数 -> "mm:ss" 格式
/// </summary>
public class SecondsToTimeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double seconds && seconds > 0)
        {
            var ts = TimeSpan.FromSeconds(seconds);
            return ts.ToString(@"mm\:ss");
        }
        return "00:00";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
