using System;
using System.IO;

namespace CalculatorApp
{
    public class TestLogger : IDisposable
    {
        private readonly string _filePath;
        private readonly StreamWriter _writer;

        public TestLogger()
        {
            _filePath = "testlog.txt";
            _writer = new StreamWriter(_filePath, append: true);
            _writer.WriteLine("Test started at " + DateTime.Now);
        }

        public void Log(string message)
        {
            _writer.WriteLine(message);
        }

        public void Dispose()
        {
            _writer.WriteLine("Test ended at " + DateTime.Now);
            _writer.Dispose();  // closes the file
        }
    }
}
