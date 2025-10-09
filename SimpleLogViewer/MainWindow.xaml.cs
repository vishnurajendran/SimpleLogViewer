using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SimpleLogViewer
{
    public partial class MainWindow : Window
    {
        
        private string _filePath;
        private FileSystemWatcher _watcher;
        private LogColorConfig _colorConfig;

        private Dictionary<string, string> SeverityPatternsToColorDictionary = new Dictionary<string, string>()
        {
            {"ERROR", LogColorConfig.SEVERITY_KEY_ERROR},
            {"FATAL", LogColorConfig.SEVERITY_KEY_ERROR},

            {"WARN", LogColorConfig.SEVERITY_KEY_WARN},

            {"INFO", LogColorConfig.SEVERITY_KEY_INFO},
            {"DEBUG", LogColorConfig.SEVERITY_KEY_INFO},

            {"EXCEPTION", LogColorConfig.SEVERITY_KEY_EXCEPTION},
        };

        private bool _refreshAfterPause;
        private long _lastFileSize;


        public ObservableCollection<LogEntry> Logs { get; set; } = new ObservableCollection<LogEntry>();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            LoadColors();

            PauseCheckBox.Unchecked += (sender, args) =>
            {
                if (_refreshAfterPause)
                {
                    _refreshAfterPause = false;
                    AddLogDelta(null, null);
                }
            };
            
            PauseCheckBox.Checked += (sender, args) =>
            {
                _refreshAfterPause = true;
            };
        }

        // Load color config from JSON
        private void LoadColors()
        {
            if (File.Exists("colors.json"))
                _colorConfig = JsonConvert.DeserializeObject<LogColorConfig>(File.ReadAllText("colors.json"));
            else
            {
                _colorConfig = LogColorConfig.Default;
                File.WriteAllText("colors.json", JsonConvert.SerializeObject(_colorConfig, Formatting.Indented));
            }

            if (Application.Current.Resources["SeverityToBrushConverter"] is SeverityToBrushConverter conv)
                conv.UpdateConfig(_colorConfig);
        }

        // File open button handler
        private void OpenLog_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Log files (*.log;*.txt)|*.log;*.txt|All files (*.*)|*.*"
            };

            if (dlg.ShowDialog() == true)
            {
                _filePath = dlg.FileName;
                LoadFile();
                SetupWatcher();
            }
        }

        // Safe read method with FileShare.ReadWrite
        private string[] SafeReadAllLines(string path)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var sr = new StreamReader(fs))
            {
                var lines = new List<string>();
                while (!sr.EndOfStream)
                    lines.Add(sr.ReadLine());
                return lines.ToArray();
            }
        }

        // Load full file
        private void LoadFile()
        {
            if (string.IsNullOrEmpty(_filePath)) return;

            var lines = SafeReadAllLines(_filePath);
            Logs.Clear();
            foreach (var line in lines)
                AddLog(line);

            // Track file size after full load
            _lastFileSize = new FileInfo(_filePath).Length;
        }

        // Watch file changes
        private void SetupWatcher()
        {
            _watcher?.Dispose();
            _watcher = new FileSystemWatcher(Path.GetDirectoryName(_filePath))
            {
                Filter = Path.GetFileName(_filePath),
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size
            };
            
            _watcher.Changed -= AddLogDelta;
            _watcher.Changed += AddLogDelta;
            
            _watcher.EnableRaisingEvents = true;
        }

        private void AddLogDelta(object sender, FileSystemEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                if (PauseCheckBox.IsChecked == true) return;
                try
                {
                    long fileSize;
                    using (var fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        fileSize = fs.Length;

                        // Handle truncation
                        if (fileSize < _lastFileSize)
                        {
                            LoadFile();
                            _lastFileSize = fileSize;
                            return;
                        }

                        fs.Seek(_lastFileSize, SeekOrigin.Begin);
                        using (var sr = new StreamReader(fs))
                        {
                            while (!sr.EndOfStream)
                            {
                                var line = sr.ReadLine();
                                if (!string.IsNullOrWhiteSpace(line))
                                    AddLog(line);
                            }
                        }
                    }

                    _lastFileSize = fileSize;
                }
                catch (IOException)
                {
                    // File locked or rotated, ignore and retry later
                }
                catch (ObjectDisposedException)
                {
                    // Ignore spurious disposal
                }
            }));
        }
        
        private void AddLog(string line)
        {
            var severity = "INFO";
            foreach (var pattern in SeverityPatternsToColorDictionary)
            {
                if (line.Contains(pattern.Key))
                {
                    severity = pattern.Value;
                    break;
                }
            }

            var parts = line.Split('|');
            while (parts.Length < 4) // ensure always 4 fields
                parts = parts.Concat(new[] { string.Empty }).ToArray();

            var severityFilter = (SeverityFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (severityFilter != "All" && severity != severityFilter) return;

            if (!string.IsNullOrWhiteSpace(TextFilter.Text) &&
                line.IndexOf(TextFilter.Text, StringComparison.OrdinalIgnoreCase) < 0)
                return;

            Logs.Add(new LogEntry
            {
                Severity = severity,
                Message = line,
                Field1 = parts[0].Trim(),
                Field2 = parts[1].Trim(),
                Field3 = parts[2].Trim(),
                Field4 = parts[3].Trim()
            });

            if (AutoScrollCheckBox.IsChecked == true)
            {
                LogScroll.ScrollToEnd();
            }
        }



        // Refresh when text filter changes
        private void FilterChanged(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(_filePath))
                LoadFile();
        }
        
        private void ClearLogs_Click(object sender, RoutedEventArgs e)
        {
            Logs.Clear();
        }

        public void OpenLogFromArgument(string filePath)
        {
            _filePath = filePath;
            LoadFile();
            SetupWatcher();
        }
    }
}

