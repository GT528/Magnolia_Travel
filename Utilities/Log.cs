using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using NUnit.Framework;

namespace MagnoliaTest.Utilities
{
    public static class Log
    {
        private static readonly object _fileLock = new();
        private static readonly string _logsDir = Path.Combine(AppContext.BaseDirectory, "logs");
        private static readonly AsyncLocal<string> _currentLogFile = new();

        private static string Timestamp() => DateTime.Now.ToString("HH:mm:ss");

        private static string Sanitize(string name)
        {
            name = name.Replace(' ', '_');
            return Regex.Replace(name, @"[^A-Za-z0-9._\-]+", "_");
        }

        /// Begin a new test log file. Call from [SetUp]
        public static void BeginTest(string testDisplayName, string browserLabel = null)
        {
            Directory.CreateDirectory(_logsDir);

            var ts = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var baseName = Sanitize(testDisplayName);
            var suffix = string.IsNullOrWhiteSpace(browserLabel) ? "" : $"_{Sanitize(browserLabel)}";
            var file = Path.Combine(_logsDir, $"{baseName}{suffix}_{ts}.txt");

            _currentLogFile.Value = file;

            // Fresh header
            try
            {
                File.WriteAllText(file,
                    $"=== BEGIN TEST ==={Environment.NewLine}" +
                    $"Test : {testDisplayName}{(string.IsNullOrWhiteSpace(browserLabel) ? "" : $" [{browserLabel}]")}{Environment.NewLine}" +
                    $"Start: {DateTime.Now:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}" +
                    $"==================={Environment.NewLine}");
            }
            catch { }

            Info($"Logging to: {Path.GetFileName(file)}");
        }

        /// End the current test log. Call from [TearDown]
        public static void EndTest(string outcome)
        {
            var file = _currentLogFile.Value;
            if (string.IsNullOrEmpty(file)) return;

            try
            {
                lock (_fileLock)
                {
                    File.AppendAllText(file,
                        $"{Environment.NewLine}=== END TEST ==={Environment.NewLine}" +
                        $"End   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}" +
                        $"Status: {outcome}{Environment.NewLine}" +
                        $"==================={Environment.NewLine}");
                }
            }
            catch { }
        }

        private static void Write(string level, string message)
        {
            var line = $"[{Timestamp()}] [{level}] {message}";

            // Console + NUnit Progress
            Console.WriteLine(line);
            TestContext.Progress.WriteLine(line);

            // Per-test file
            var file = _currentLogFile.Value;
            if (!string.IsNullOrEmpty(file))
            {
                try
                {
                    lock (_fileLock)
                    {
                        File.AppendAllText(file, line + Environment.NewLine);
                    }
                }
                catch { }
            }
        }

        public static void Info(string message) => Write("INFO", message);
        public static void Step(string message) => Write("STEP", message);
        public static void Warn(string message) => Write("WARN", message);
        public static void Error(string message) => Write("ERROR", message);
        public static string CurrentLogFile => _currentLogFile.Value;
    }
}
