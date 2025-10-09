namespace SimpleLogViewer
{
    using System.Collections.Generic;

    public class LogColorConfig
    {
        public static readonly string SEVERITY_KEY_INFO = "INFO";
        public static readonly string SEVERITY_KEY_WARN = "WARN";
        public static readonly string SEVERITY_KEY_ERROR = "ERROR";
        public static readonly string SEVERITY_KEY_EXCEPTION = "EXCEPTION";



        public Dictionary<string, SeverityColor> SeverityColors { get; set; } = new Dictionary<string, SeverityColor>();

        public static LogColorConfig Default => new LogColorConfig()
        {
            SeverityColors = new Dictionary<string, SeverityColor>
            {
                { SEVERITY_KEY_INFO,      new SeverityColor { Foreground = "#2fa7f7", Background = "#FFFFFF" } }, // light blue
                { SEVERITY_KEY_WARN,        new SeverityColor { Foreground = "#fcb103", Background = "#FFFFFF" } }, // yellow
                { SEVERITY_KEY_ERROR,     new SeverityColor { Foreground = "#fc3503", Background = "#FFFFFF" } }, // red bg
                { SEVERITY_KEY_EXCEPTION, new SeverityColor { Foreground = "#ad2626", Background = "#FFFFFF" } }  // deep red bg
            }
        };
    }

    public class SeverityColor
    {
        public string Foreground { get; set; }
        public string Background { get; set; }
    }

}