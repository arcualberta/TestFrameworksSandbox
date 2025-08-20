using CalculatorApp;
using Xunit;

namespace CalculatorApp.Tests
{
    public static class EmailTestData
    {
        public static IEnumerable<object[]> ValidAndInvalidEmails =>
            new List<object[]>
            {
            new object[] { "john.doe@example.com", true },
            new object[] { "someone@domain.co.uk", true },
            new object[] { "user@localhost", false },
            new object[] { "@nouser.com", false },
            new object[] { "justtext", false },
            };
    }

    public class EmailValidatorTests
    {
        [Theory]
        [MemberData(nameof(EmailTestData.ValidAndInvalidEmails), MemberType = typeof(EmailTestData))]
        public void IsValidEmail_MemberDataTests(string email, bool expected)
        {
            bool result = _validator.IsValidEmail(email);
            Assert.Equal(expected, result);
        }

        [Theory]
        [ClassData(typeof(EmailTestClassData))]
        public void IsValidEmail_ClassDataTests(string email, bool expected)
        {
            bool result = _validator.IsValidEmail(email);
            Assert.Equal(expected, result);
        }


        private readonly EmailValidator _validator = new EmailValidator();

        [Theory]
        [InlineData("test@example.com", true)]
        [InlineData("hello.world@domain.co", true)]
        [InlineData("invalidemail.com", false)]
        [InlineData("wrong@format", false)]
        [InlineData("", false)]
        public void IsValidEmail_InlineDataTests(string email, bool expected)
        {
            bool result = _validator.IsValidEmail(email);
            Assert.Equal(expected, result);
        }
    }
}
