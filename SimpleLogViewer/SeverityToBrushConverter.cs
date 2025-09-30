using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SimpleLogViewer
{
    public class SeverityToBrushConverter : IValueConverter
    {
        private LogColorConfig _config = LogColorConfig.Default;
        public void UpdateConfig(LogColorConfig config) => _config = config;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var severity = value?.ToString();
            if (severity == null) return Brushes.White;

            if (_config.SeverityColors.TryGetValue(severity, out var color))
            {
                // "Foreground" or "Background" passed from XAML
                var kind = parameter?.ToString()?.ToLowerInvariant();
                var hex = kind == "background" ? color.Background : color.Foreground;
                return (SolidColorBrush)(new BrushConverter().ConvertFrom(hex));
            }

            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }

}