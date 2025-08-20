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
    public class ApiServiceStatusTests
    {
        private static HttpClient BuildHttpClient(Mock<HttpMessageHandler> handler, string baseUrl)
        {
            return new HttpClient(handler.Object)
            {
                BaseAddress = new Uri(baseUrl) // e.g. "https://api.example.com/"
            };
        }

        // ---------- GET EXAMPLE: one URL -> 200, another URL -> 404 -----
        [Fact]
        public async Task GetStatusAsync_Returns200_ForFoundUrl_And404_ForMissingUrl()
        {
            var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);

            // Setup for "users/alice" => 200 OK
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Method == HttpMethod.Get &&
                        req.RequestUri == new Uri("https://api.example.com/users/alice")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK))
                .Verifiable();

            // Setup for "users/missing" => 404 NotFound
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Method == HttpMethod.Get &&
                        req.RequestUri == new Uri("https://api.example.com/users/missing")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.NotFound))
                .Verifiable();

            var http = BuildHttpClient(handler, "https://api.example.com/");
            var svc = new ApiService(http);

            // Act
            var statusAlice = await svc.GetStatusAsync("users/alice");
            var statusMissing = await svc.GetStatusAsync("users/missing");

            // Assert
            Assert.Equal(HttpStatusCode.OK, statusAlice);
            Assert.Equal(HttpStatusCode.NotFound, statusMissing);

            handler.Protected().Verify(
                "SendAsync",
                Times.Exactly(2),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>());
        }

        // ---------- POST EXAMPLE: one URL -> 201, another URL -> 404 ----------
        [Fact]
        public async Task PostStatusAsync_Returns201_ForKnownEndpoint_And404_ForUnknownEndpoint()
        {
            var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);

            // POST to "users" => 201 Created
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Method == HttpMethod.Post &&
                        req.RequestUri == new Uri("https://api.example.com/users")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.Created))
                .Verifiable();

            // POST to "ghost" => 404 NotFound
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req =>
                        req.Method == HttpMethod.Post &&
                        req.RequestUri == new Uri("https://api.example.com/ghost")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.NotFound))
                .Verifiable();

            var http = BuildHttpClient(handler, "https://api.example.com/");
            var svc = new ApiService(http);

            // Act
            var statusUsers = await svc.PostStatusAsync("users", new { email = "a@b.com", name = "A" });
            var statusGhost = await svc.PostStatusAsync("ghost", new { anything = "ok" });

            // Assert
            Assert.Equal(HttpStatusCode.Created, statusUsers);
            Assert.Equal(HttpStatusCode.NotFound, statusGhost);

            handler.Protected().Verify(
                "SendAsync",
                Times.Exactly(2),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>());
        }
    }
}
