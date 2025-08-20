using CalculatorApp;
using Moq;
using Xunit;

namespace CalculatorApp.Tests
{
    public class EmailServiceTests
    {
        /*[Fact]
        public void NotifyUser_SendsWelcomeEmail()
        {
            // Arrange
            var mockEmailSender = new Mock<IEmailSender>();
            var emailService = new EmailService(mockEmailSender.Object);
            string testEmail = "test@example.com";

            // Act
            emailService.NotifyUser(testEmail);

            // Assert
            mockEmailSender.Verify(
                sender => sender.SendEmail(
                    testEmail,
                    "Welcome!",
                    "Thank you for signing up."
                ),
                Times.Once
            );
        }*/
        /*
        [Fact]
        public void NotifyUser_SendsEmailWithEmptySubject()
        {
            var mockSender = new Mock<IEmailSender>();
            var service = new EmailService(mockSender.Object);

            string to = "test@example.com";
            string subject = "";
            string body = "Hello, this is a message.";

            service.NotifyUser(to, subject, body);

            mockSender.Verify(sender =>
                sender.SendEmail(to, "", body),
                Times.Once);
        }

        [Fact]
        public void NotifyUser_SendsEmailWithNullBody_ThrowsException()
        {
            var mockSender = new Mock<IEmailSender>();
            var service = new EmailService(mockSender.Object);

            Assert.Throws<ArgumentException>(() =>
                service.NotifyUser("test@example.com", "Subject", null));
        }

        [Fact]
        public void NotifyUser_SendsUnicodeEmail()
        {
            var mockSender = new Mock<IEmailSender>();
            var service = new EmailService(mockSender.Object);

            string to = "unicode@example.com";
            string subject = "🎉 Birthday Wishes";
            string body = " 🎂🎈";

            service.NotifyUser(to, subject, body);

            mockSender.Verify(sender =>
                sender.SendEmail(to, subject, body),
                Times.Once);
        }

        */

        [Theory]
        [InlineData("test@example.com", "", "Hello, this is a message.", false)] 
        [InlineData("test@example.com", "Subject", null, true)] 
        [InlineData("unicode@example.com", "🎉 Birthday Wishes", " 🎂🎈", false)] 
        public void NotifyUser_VariousInputs_ValidatesBehavior(
            string to, string subject, string body, bool expectException)
        {
            // Arrange
            var mockSender = new Mock<IEmailSender>();
            var service = new EmailService(mockSender.Object);

            // Act + Assert
            if (expectException)
            {
                Assert.Throws<ArgumentException>(() =>
                    service.NotifyUser(to, subject, body));
            }
            else
            {
                service.NotifyUser(to, subject, body);

                
                mockSender.Verify(sender =>
                    sender.SendEmail(to, subject.Trim(), body.Trim()),
                    Times.Once);
            }
        }






    }
}
