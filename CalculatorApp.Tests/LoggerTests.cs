using CalculatorApp;
using Xunit;

namespace CalculatorApp.Tests
{
    public class LoggerTests : IDisposable
    {
        private readonly TestLogger _logger;

        public LoggerTests()
        {
            _logger = new TestLogger();
            _logger.Log("LoggerTests constructor ran.");
        }

        [Fact]
        public void SampleTest1()
        {
            _logger.Log("Running SampleTest1...");
            Assert.True(1 + 1 == 2);
        }

        [Fact]
        public void SampleTest2()
        {
            _logger.Log("Running SampleTest2...");
            Assert.Contains("@", "hello@example.com");
        }

        public void Dispose()
        {
            _logger.Dispose(); // clean up!
        }
    }
}
