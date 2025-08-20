using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CalculatorApp;
using Moq;
using Moq.Protected;
using Xunit;


namespace CalculatorApp.Tests
{
    public class ApiServiceTests
    {
        private static HttpClient CreateHttpClient(Mock<HttpMessageHandler> handlerMock, string baseUrl)
        {
            var client = new HttpClient(handlerMock.Object)
            {
                BaseAddress = new Uri(baseUrl) // e.g. https://api.example.com/
            };
            return client;
        }

        [Fact]
        public async Task GetUserAsync_ReturnsUser_When200()
        {
            // Arrange
            var email = "alice@example.com";
            var json = "{\"email\":\"alice@example.com\",\"name\":\"Alice\"}";

            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);

            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Method == HttpMethod.Get &&
                        req.RequestUri == new Uri($"https://api.example.com/users/{email}")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                })
                .Verifiable();

            var http = CreateHttpClient(handlerMock, "https://api.example.com/");
            var service = new ApiService(http);

            // Act
            var user = await service.GetUserAsync(email);

            // Assert
            Assert.NotNull(user);
            Assert.Equal("alice@example.com", user!.Email);
            Assert.Equal("Alice", user.Name);

            // Verify handler was called exactly once
            handlerMock.Protected().Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public async Task GetUserAsync_ReturnsNull_When404()
        {
            // Arrange
            var email = "missing@example.com";
            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);

            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Method == HttpMethod.Get &&
                        req.RequestUri == new Uri($"https://api.example.com/users/{email}")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.NotFound
                })
                .Verifiable();

            var http = CreateHttpClient(handlerMock, "https://api.example.com/");
            var service = new ApiService(http);

            // Act
            var user = await service.GetUserAsync(email);

            // Assert
            Assert.Null(user);

            handlerMock.Protected().Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public async Task CreateUserAsync_SendsPost_WithCorrectJson_ReturnsTrueOnSuccess()
        {
            // Arrange
            var newUser = new User { Email = "new@example.com", Name = "Newbie" };

            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);

            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Method == HttpMethod.Post &&
                        req.RequestUri == new Uri("https://api.example.com/users") &&
                        req.Content != null &&
                        // basic content check (contains fields). For stronger checks, parse JSON.
                        req.Content.ReadAsStringAsync().Result.Contains("\"email\":\"new@example.com\"") &&
                        req.Content.ReadAsStringAsync().Result.Contains("\"name\":\"Newbie\"")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.Created
                })
                .Verifiable();

            var http = CreateHttpClient(handlerMock, "https://api.example.com/");
            var service = new ApiService(http);

            // Act
            var ok = await service.CreateUserAsync(newUser);

            // Assert
            Assert.True(ok);

            handlerMock.Protected().Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public async Task CreateUserAsync_ReturnsFalse_OnFailureStatus()
        {
            // Arrange
            var newUser = new User { Email = "bad@example.com", Name = "FailCase" };

            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);

            handlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Method == HttpMethod.Post &&
                        req.RequestUri == new Uri("https://api.example.com/users")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest
                })
                .Verifiable();

            var http = CreateHttpClient(handlerMock, "https://api.example.com/");
            var service = new ApiService(http);

            // Act
            var ok = await service.CreateUserAsync(newUser);

            // Assert
            Assert.False(ok);

            handlerMock.Protected().Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>());
        }
    }
}
