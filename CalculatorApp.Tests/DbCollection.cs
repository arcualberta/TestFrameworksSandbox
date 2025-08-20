using Xunit;

namespace CalculatorApp.Tests
{
    [CollectionDefinition("DbCollection")]
    public class DbCollection : ICollectionFixture<DbFixture>
    {
        
    }
}
