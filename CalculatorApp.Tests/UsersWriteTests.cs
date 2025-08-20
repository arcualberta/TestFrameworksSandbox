using CalculatorApp;
using Xunit;

namespace CalculatorApp.Tests
{
    [Collection("DbCollection")]
    public class UsersWriteTests
    {
        private readonly DbFixture _fixture;

        public UsersWriteTests(DbFixture fixture)
        {
            _fixture = fixture;
            _fixture.Reset(); // start from a clean known state
        }

        [Fact]
        public void Upsert_AddsNewUser_AndIncrementsCount()
        {
            var initial = _fixture.Db.Count;

            var user = new User { Email = "new@example.com", Name = "New User" };
            var ok = _fixture.Db.UpsertUser(user);

            Assert.True(ok);
            Assert.Equal(initial + 1, _fixture.Db.Count);

            Assert.True(_fixture.Db.TryGetUser("new@example.com", out var found));
            Assert.NotNull(found);
            Assert.Equal("New User", found!.Name);
        }

        [Fact]
        public void Delete_RemovesUser()
        {
            // Arrange: ensure a user exists
            _fixture.Db.UpsertUser(new User { Email = "todelete@example.com", Name = "Temp" });

            // Act
            var removed = _fixture.Db.DeleteUser("todelete@example.com");

            // Assert
            Assert.True(removed);
            Assert.False(_fixture.Db.TryGetUser("todelete@example.com", out _));
        }
    }
}
