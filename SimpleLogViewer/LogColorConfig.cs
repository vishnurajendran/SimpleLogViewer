namespace SimpleLogViewer
{
    using System.Collections.Generic;

    public class LogColorConfig
    {
        public Dictionary<string, SeverityColor> SeverityColors { get; set; } = new Dictionary<string, SeverityColor>();

        public static LogColorConfig Default => new LogColorConfig()
        {
            SeverityColors = new Dictionary<string, SeverityColor>
            {
                { "INFO",      new SeverityColor { Foreground = "#000000", Background = "#FFFFFF" } }, // black on white
                { "WARNING",   new SeverityColor { Foreground = "#FFFFFF", Background = "#B8860B" } }, // dark yellow bg
                { "ERROR",     new SeverityColor { Foreground = "#FFFFFF", Background = "#FF0000" } }, // red bg
                { "EXCEPTION", new SeverityColor { Foreground = "#FFFFFF", Background = "#8B0000" } }  // deep red bg
            }
        };
    }

    public class SeverityColor
    {
        public string Foreground { get; set; }
        public string Background { get; set; }
    }

}