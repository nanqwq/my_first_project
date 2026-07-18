using BreathingRelax.Models;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace BreathingRelax.Converters;

/// <summary>
/// 呼吸阶段 -> 中文显示文字
/// </summary>
public class PhaseToDisplayTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is BreathingPhaseType phase
            ? phase switch
            {
                BreathingPhaseType.Inhale => "吸气",
                BreathingPhaseType.Hold => "屏息",
                BreathingPhaseType.Exhale => "呼气",
                _ => ""
            }
            : "";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
