using System.Net;
using System.Net.Http.Headers;
using WebApp.Exceptions.ApiClient;
using WebApp.Interfaces;

namespace WebApp.ApiClients.Handlers
{
    public class AuthHandler : DelegatingHandler
    {
        private readonly IAuthService _tokenService;

        public AuthHandler(IAuthService tokenService)
        {
            _tokenService = tokenService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var accessToken = _tokenService.GetAccessToken();
            if (!string.IsNullOrWhiteSpace(accessToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }

            // First request sending attempt
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode != HttpStatusCode.Unauthorized)
            {
                return response;
            }

            // If unauthorized, try to refresh the access token and send request again
            string? refreshToken = _tokenService.GetRefreshToken();
            if (string.IsNullOrEmpty(refreshToken))
            {
                throw new ApiUnauthorizedException("Session expired. Please log in.");
            }

            string newAccessToken = await _tokenService.RefreshAccessToken();

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newAccessToken);
            HttpRequestMessage clonedRequest = await CloneHttpRequestMessageAsync(request);

            return await base.SendAsync(clonedRequest, cancellationToken);
        }

        private async Task<HttpRequestMessage> CloneHttpRequestMessageAsync(HttpRequestMessage request)
        {
            var clonedRequest = new HttpRequestMessage(request.Method, request.RequestUri)
            {
                Version = request.Version,
            };

            foreach (var header in request.Headers)
                clonedRequest.Headers.TryAddWithoutValidation(header.Key, header.Value);

            foreach (var option in request.Options)
                clonedRequest.Options.TryAdd(option.Key, option.Value);

            if (request.Content is not null)
            {
                byte[] contentBytes = await request.Content.ReadAsByteArrayAsync();
                clonedRequest.Content = new ByteArrayContent(contentBytes);

                foreach (var header in request.Content.Headers)
                    clonedRequest.Content.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            return clonedRequest;
        }
    }
}
