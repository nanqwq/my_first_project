using BreathingRelax.Models;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BreathingRelax.Converters;

/// <summary>
/// 呼吸阶段 -> 对应颜色
/// </summary>
public class PhaseToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is BreathingPhaseType phase
            ? phase switch
            {
                BreathingPhaseType.Inhale => new SolidColorBrush(Color.FromRgb(100, 180, 255)),
                BreathingPhaseType.Hold => new SolidColorBrush(Color.FromRgb(255, 200, 120)),
                BreathingPhaseType.Exhale => new SolidColorBrush(Color.FromRgb(160, 140, 220)),
                _ => new SolidColorBrush(Colors.Gray)
            }
            : new SolidColorBrush(Colors.Gray);

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
