using Xunit;

namespace CalculatorApp.Tests
{
    [Collection("SharedLoggerCollection")]
    public class LoggerTests2
    {
        private readonly LogWriterFixture _fixture;

        public LoggerTests2(LogWriterFixture fixture)
        {
            _fixture = fixture;
            _fixture.Write("LoggerTests2 constructor ran.");
        }

        [Fact]
        public void TestC()
        {
            _fixture.Write("LoggerTests2 - TestC ran.");
        }
    }
}
