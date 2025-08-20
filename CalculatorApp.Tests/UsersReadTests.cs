using CalculatorApp;
using Xunit;

namespace CalculatorApp.Tests
{
    [Collection("DbCollection")]
    public class UsersReadTests
    {
        private readonly DbFixture _fixture;

        public UsersReadTests(DbFixture fixture)
        {
            _fixture = fixture;
            _fixture.Reset(); 
        }

        [Fact]
        public void SeedUser_IsAvailable()
        {
            var ok = _fixture.Db.TryGetUser("seed@example.com", out var user);
            Assert.True(ok);
            Assert.NotNull(user);
            Assert.Equal("Seed User", user!.Name);
        }

        [Fact]
        public void Instance_IsSharedAcrossClasses()
        {
            Assert.False(string.IsNullOrWhiteSpace(_fixture.Db.InstanceId));
            Assert.True(_fixture.Db.StartedAtUtc <= System.DateTime.UtcNow);
        }
    }
}
