using System.Reflection;
using WebApp.ApiClients.Handlers;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;

namespace ELearningUI.UnitTest.ApiClients.Handler
{
    public class AuthHandlerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly List<HttpRequestMessage> _sentRequests;
        private readonly HttpResponseMessage _successResponse;
        private readonly HttpResponseMessage _unauthorizedResponse;
        private static readonly HttpRequestOptionsKey<string> CustomKey = new("Custom");
        public AuthHandlerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _sentRequests = new List<HttpRequestMessage>();

            _successResponse = new HttpResponseMessage(HttpStatusCode.OK);
            _unauthorizedResponse = new HttpResponseMessage(HttpStatusCode.Unauthorized);
        }

        private HttpClient CreateHttpClient(HttpResponseMessage responseToReturn)
        {
            var stubHandler = new DelegatingHandlerStub((request, ct) =>
            {
                _sentRequests.Add(request);
                return Task.FromResult(responseToReturn);
            });

            var authHandler = new AuthHandler(_authServiceMock.Object)
            {
                InnerHandler = stubHandler
            };

            return new HttpClient(authHandler);
        }

        [Fact]
        public async Task SendAsync_WithValidAccessToken_AddsAuthorizationHeader()
        {
            // Arrange
            _authServiceMock.Setup(s => s.GetAccessToken()).Returns("valid-token");

            var client = CreateHttpClient(_successResponse);

            // Act
            var response = await client.GetAsync("http://test");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Single(_sentRequests);
            Assert.Equal("Bearer", _sentRequests[0].Headers.Authorization?.Scheme);
            Assert.Equal("valid-token", _sentRequests[0].Headers.Authorization?.Parameter);
        }

        [Fact]
        public async Task SendAsync_WithoutAccessToken_DoesNotAddAuthorizationHeader()
        {
            // Arrange
            _authServiceMock.Setup(s => s.GetAccessToken()).Returns((string?)null);

            var client = CreateHttpClient(_successResponse);

            // Act
            var response = await client.GetAsync("http://test");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Single(_sentRequests);
            Assert.Null(_sentRequests[0].Headers.Authorization);
        }

        [Fact]
        public async Task SendAsync_WithUnauthorizedAndNoRefreshToken_ThrowsApiUnauthorizedException()
        {
            // Arrange
            _authServiceMock.Setup(s => s.GetAccessToken()).Returns("expired-token");
            _authServiceMock.Setup(s => s.GetRefreshToken()).Returns((string?)null);

            var client = CreateHttpClient(_unauthorizedResponse);

            // Act & Assert
            await Assert.ThrowsAsync<ApiUnauthorizedException>(() => client.GetAsync("http://test"));
            Assert.Single(_sentRequests);
        }

        [Fact]
        public async Task SendAsync_WithUnauthorizedAndRefreshToken_RetriesWithNewToken()
        {
            // Arrange
            _authServiceMock.Setup(s => s.GetAccessToken()).Returns("expired-token");
            _authServiceMock.Setup(s => s.GetRefreshToken()).Returns("refresh-token");
            _authServiceMock.Setup(s => s.RefreshAccessToken()).ReturnsAsync("new-token");

            var callCount = 0;
            var client = new HttpClient(new AuthHandler(_authServiceMock.Object)
            {
                InnerHandler = new DelegatingHandlerStub((request, ct) =>
                {
                    _sentRequests.Add(request);
                    return Task.FromResult(callCount++ == 0 ? _unauthorizedResponse : _successResponse);
                })
            });

            // Act
            var response = await client.GetAsync("http://test");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(2, _sentRequests.Count);

            Assert.Equal("new-token", _sentRequests[0].Headers.Authorization?.Parameter);
        }
    }

    // Needed: helper stub for inner handler
    public class DelegatingHandlerStub : DelegatingHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _handlerFunc;

        public DelegatingHandlerStub(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handlerFunc)
        {
            _handlerFunc = handlerFunc;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return _handlerFunc(request, cancellationToken);
        }
    }

    // Optional: make Clone method internal or use reflection workaround if private
    public static class AuthHandlerTestExtensions
    {
        public static async Task<HttpRequestMessage> InvokeCloneHttpRequestMessageAsync(this AuthHandler handler, HttpRequestMessage request)
        {
            var method = typeof(AuthHandler)
                .GetMethod("CloneHttpRequestMessageAsync", BindingFlags.NonPublic | BindingFlags.Instance)!;

            return await (Task<HttpRequestMessage>)method.Invoke(handler, new object[] { request })!;
        }
    }
}
