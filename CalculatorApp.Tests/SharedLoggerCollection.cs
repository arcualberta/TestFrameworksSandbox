using Xunit;

namespace CalculatorApp.Tests
{
    [CollectionDefinition("SharedLoggerCollection")]
    public class SharedLoggerCollection : ICollectionFixture<LogWriterFixture>
    {
        
    }
}
