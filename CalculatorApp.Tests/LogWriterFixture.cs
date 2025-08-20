using System;
using System.IO;

namespace CalculatorApp.Tests
{
    public class LogWriterFixture : IDisposable
    {
        private readonly string _filePath;
        private readonly StreamWriter _writer;

        public LogWriterFixture()
        {
            _filePath = "sharedlog.txt";
            _writer = new StreamWriter(_filePath, append: true);
            _writer.WriteLine($"Fixture created at {DateTime.Now}");
        }

        public void Write(string message)
        {
            _writer.WriteLine(message);
        }

        public void Dispose()
        {
            _writer.WriteLine($"Fixture disposed at {DateTime.Now}");
            _writer.Dispose();
        }
    }
}
