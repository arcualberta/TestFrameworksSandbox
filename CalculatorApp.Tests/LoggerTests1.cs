using Xunit;

namespace CalculatorApp.Tests
{
    [Collection("SharedLoggerCollection")]
    public class LoggerTests1
    {
        private readonly LogWriterFixture _fixture;

        public LoggerTests1(LogWriterFixture fixture)
        {
            _fixture = fixture;
            _fixture.Write("LoggerTests1 constructor ran.");
        }

        [Fact]
        public void TestA()
        {
            _fixture.Write("LoggerTests1 - TestA ran.");
        }

        [Fact]
        public void TestB()
        {
            _fixture.Write("LoggerTests1 - TestB ran.");
        }
    }
}
