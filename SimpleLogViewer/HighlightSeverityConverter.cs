using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;

namespace SimpleLogViewer
{
    public class HighlightSeverityConverter : IValueConverter
    {
        private static readonly Regex TimestampRegex =
            new Regex(@"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d+",
                RegexOptions.Compiled);
        
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return null;
            
            var entry = value as LogEntry;
            if (entry == null)
                return null;
            
            var text = entry.Message;
            var severity = entry.Severity;

            var result = new List<Inline>();
            int currentIndex = 0;

            // 🔹 Detect timestamp at the beginning
            var tsMatch = TimestampRegex.Match(text);
            if (tsMatch.Success)
            {
                var tsRun = new Run(tsMatch.Value)
                {
                    Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#81C784")), // light green
                    FontWeight = FontWeights.SemiBold
                };
                result.Add(tsRun);
                currentIndex = tsMatch.Length;
            }

            // 🔹 Find severity after timestamp
            int idx = text.IndexOf(severity, currentIndex, StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                // Before severity (after timestamp)
                if (idx > currentIndex)
                    result.Add(new Run(text.Substring(currentIndex, idx - currentIndex)));

                // Severity highlighted
                var sevRun = new Run(text.Substring(idx, severity.Length))
                {
                    FontWeight = FontWeights.Bold
                };

                if (App.Current.Resources["SeverityToBrushConverter"] is SeverityToBrushConverter brushConv)
                {
                    var brush = brushConv.Convert(severity, typeof(Brush), "Foreground", culture) as Brush;
                    if (brush != null)
                        sevRun.Foreground = brush;
                }

                result.Add(sevRun);
                currentIndex = idx + severity.Length;
            }

            // 🔹 Rest of line
            if (currentIndex < text.Length)
                result.Add(new Run(text.Substring(currentIndex)));

            return result;
        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
