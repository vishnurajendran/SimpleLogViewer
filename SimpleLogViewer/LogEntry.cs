namespace SimpleLogViewer
{
    public class LogEntry
    {
        public string Severity { get; set; }
        public string Message { get; set; }

        // New fields split by '|'
        public string Field1 { get; set; }
        public string Field2 { get; set; }
        public string Field3 { get; set; }
        public string Field4 { get; set; }
    }

}