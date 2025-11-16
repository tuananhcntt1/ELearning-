using System.Net;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using WebApp.DTOs;
using WebApp.Exceptions;
using WebApp.Exceptions.ApiClient;

namespace WebApp.ApiClients
{
    /// <summary>
    /// Contains common request and response handling logic for all API clients.
    /// </summary>
    /// <param name="httpClient">.NET HTTP Client</param>
    public class BaseApiClient
    {
        protected readonly HttpClient _httpClient;

        /// <summary>
        /// Contains common request and response handling logic for all API clients.
        /// </summary>
        /// <param name="resourceUrl">Resource URL</param>
        public BaseApiClient(HttpClient httpClient, IConfiguration config, string resourceUrl = "")
        {
            _httpClient = httpClient;
            string baseApiUrl;

            bool mockApiEnable = config.GetValue("Api:Mock:Enable", false);
            if (mockApiEnable)
            {
                int mockApiPort = config.GetValue("Api:Mock:Port", 9000);
                baseApiUrl = $"http://localhost:{mockApiPort}";
            }
            else
            {
                var realBaseApiUrl = config.GetValue<string>("Api:Url");
                if (realBaseApiUrl is null)
                {
                    throw new ConfigurationException("Real base API URL is not configured.");
                }
                baseApiUrl = realBaseApiUrl;
            }

            _httpClient.BaseAddress = new Uri($"{baseApiUrl}/{resourceUrl}");
        }

        /// <summary>
        /// Create GET request.
        /// </summary>
        /// <typeparam name="TResDto">Result data DTO type</typeparam>
        /// <param name="url">Path to add after resource URL</param>
        /// <param name="queryParams">Query parameters</param>
        /// <returns>Result data DTO</returns>
        protected async Task<TResDto> GetAsync<TResDto>(
            string url = "",
            IDictionary<string, string?>? queryParams = null
        )
        {
            string finalUrl = queryParams is not null ? QueryHelpers.AddQueryString(url, queryParams) : url;
            HttpResponseMessage response = await _httpClient.GetAsync(finalUrl);
            return await GetResultData<TResDto>(response);
        }

        /// <summary>
        /// Create POST request.
        /// </summary>
        /// <typeparam name="TReqDto">Request DTO type</typeparam>
        /// <typeparam name="TResDto">Result data DTO type</typeparam>
        /// <param name="url">Path to add after resource URL</param>
        /// <param name="requestDto">Request DTO</param>
        /// <returns>Result data DTO</returns>
        protected async Task<TResDto> PostAsync<TReqDto, TResDto>(string url, TReqDto requestDto)
        {
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(url, requestDto);
            return await GetResultData<TResDto>(response);
        }

        /// <summary>
        /// Create POST Multipart request.
        /// </summary>
        /// <typeparam name="TReqDto">Request DTO type</typeparam>
        /// <typeparam name="TResDto">Result data DTO type</typeparam>
        /// <param name="url">Path to add after resource URL</param>
        /// <param name="requestDto">Request DTO</param>
        /// <returns>Result data DTO</returns>
        protected async Task<TResDto> PostMultipartAsync<TReqDto, TResDto>(string url, TReqDto requestDto)
        {
            using var content = new MultipartFormDataContent();

            var properties = typeof(TReqDto).GetProperties();

            foreach (var prop in properties)
            {
                var value = prop.GetValue(requestDto);

                if (value is null)
                    continue;

                // Handle single file upload
                if (value is IFormFile file)
                {
                    var fileContent = new StreamContent(file.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
                    content.Add(fileContent, prop.Name, file.FileName);
                }
                // Handle multiple file uploads
                else if (value is IEnumerable<IFormFile> files)
                {
                    foreach (var f in files)
                    {
                        var fileContent = new StreamContent(f.OpenReadStream());
                        fileContent.Headers.ContentType = new MediaTypeHeaderValue(f.ContentType);
                        content.Add(fileContent, prop.Name, f.FileName);
                    }
                }
                // Handle regular string/int/etc. fields
                else
                {
                    content.Add(new StringContent(value.ToString()!), prop.Name);
                }
            }

            using var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<TResDto>();
            if (result is null)
                throw new InvalidOperationException($"Unable to deserialize response as {typeof(TResDto).Name}.");

            return result;
        }

        /// <summary>
        /// Create POST request with string content and no result data.
        /// </summary>
        /// <param name="url">Path to add after resource URL</param>
        /// <param name="requestContent">Request content</param>
        protected async Task PostWithNoResultDataAsync(string url, string requestContent)
        {
            using var content = new StringContent(
                $"\"{requestContent}\"",
                Encoding.UTF8,
                MediaTypeNames.Application.Json
            );
            using HttpResponseMessage response = await _httpClient.PostAsync(url, content);
            await EnsureSuccess(response);
        }

        /// <summary>
        /// Create POST request with JSON content and no result data.
        /// </summary>
        /// <typeparam name="TReqDto">Request DTO type</typeparam>
        /// <param name="url">Path to add after resource URL</param>
        /// <param name="requestDto">Request DTO</param>
        protected async Task PostWithNoResultDataAsync<TReqDto>(string url, TReqDto requestDto)
        {
            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(url, requestDto);
            await EnsureSuccess(response);
        }

        /// <summary>
        /// Create PUT request.
        /// </summary>
        /// <typeparam name="TReqDto">Request DTO type</typeparam>
        /// <typeparam name="TResDto">Result data DTO type</typeparam>
        /// <param name="url">Path to add after resource URL</param>
        /// <param name="requestDto">Request DTO</param>
        /// <returns>Result data DTO</returns>
        protected async Task<TResDto> PutAsync<TReqDto, TResDto>(string url, TReqDto requestDto)
        {
            using HttpResponseMessage response = await _httpClient.PutAsJsonAsync(url, requestDto);
            return await GetResultData<TResDto>(response);
        }

        /// <summary>
        /// Create PUT request with no result data.
        /// </summary>
        /// <typeparam name="TReqDto">Request DTO type</typeparam>
        /// <param name="url">Path to add after resource URL</param>
        /// <param name="requestDto">Request DTO</param>
        protected async Task PutWithNoResultDataAsync<TReqDto>(string url, TReqDto requestDto)
        {
            using HttpResponseMessage response = await _httpClient.PutAsJsonAsync(url, requestDto);
            await EnsureSuccess(response);
        }

        /// <summary>
        /// Create DELETE request.
        /// </summary>
        /// <param name="url">Path to add after resource URL</param>
        /// <returns></returns>
        protected async Task DeleteAsync(string url = "")
        {
            using HttpResponseMessage response = await _httpClient.DeleteAsync(url);
            await EnsureSuccess(response);
        }

        /// <summary>
        /// Get result data DTO containing in response body or throw exception if response has errors.
        /// </summary>
        /// <typeparam name="TResDto">Result data DTO type</typeparam>
        /// <param name="response">HTTP response</param>
        /// <returns>Result data DTO</returns>
        protected async Task<TResDto> GetResultData<TResDto>(HttpResponseMessage response)
        {
            string message;
            ApiResponseBodyWithData<TResDto>? jsonResponseBody = null;

            if (response.Content.Headers.ContentType?.MediaType == MediaTypeNames.Application.Json)
            {
                jsonResponseBody = (await response.Content.ReadFromJsonAsync<ApiResponseBodyWithData<TResDto>>())!;
                message = jsonResponseBody.Message;
            }
            else
            {
                message = await response.Content.ReadAsStringAsync();
            }

            if (!response.IsSuccessStatusCode)
            {
                ThrowExceptionFromHttpStatusCode(response.StatusCode, message, jsonResponseBody?.Errors);
            }

            if (jsonResponseBody is null)
            {
                throw new ApiResponseBodyException("Response body is not in JSON.");
            }

            if (!jsonResponseBody.IsSuccess)
            {
                throw new ApiResponseBodyException(message);
            }

            if (jsonResponseBody.Data is null)
            {
                throw new ApiResponseBodyException("Result data in response is null.");
            }

            return jsonResponseBody.Data;
        }

        /// <summary>
        /// Throw exception if response has errors. Do nothing otherwise.
        /// </summary>
        /// <param name="response">HTTP response</param>
        protected async Task EnsureSuccess(HttpResponseMessage response)
        {
            string message;
            ApiResponseBody? jsonResponseBody = null;

            if (response.Content.Headers.ContentType?.MediaType == MediaTypeNames.Application.Json)
            {
                jsonResponseBody = (await response.Content.ReadFromJsonAsync<ApiResponseBody>())!;
                message = jsonResponseBody.Message;
            }
            else
            {
                message = await response.Content.ReadAsStringAsync();
            }

            if (!response.IsSuccessStatusCode)
            {
                ThrowExceptionFromHttpStatusCode(response.StatusCode, message, jsonResponseBody?.Errors);
            }

            if (jsonResponseBody is not null && !jsonResponseBody.IsSuccess)
            {
                throw new ApiResponseBodyException(message);
            }
        }

        /// <summary>
        /// Throw appropriate API HTTP exception based on HTTP status code.
        /// </summary>
        /// <param name="statusCode">HTTP status code</param>
        /// <param name="message">Error message</param>
        /// <param name="errors">Error details</param>
        private void ThrowExceptionFromHttpStatusCode(
            HttpStatusCode statusCode,
            string message,
            Dictionary<string, List<string>>? errors
        )
        {
            if (statusCode == HttpStatusCode.BadRequest)
            {
                throw new ApiBadRequestException(message, errors);
            }

            if (statusCode == HttpStatusCode.NotFound)
            {
                throw new ApiNotFoundException(message, errors);
            }

            if (statusCode == HttpStatusCode.Unauthorized)
            {
                throw new ApiUnauthorizedException(message, errors);
            }

            if (statusCode == HttpStatusCode.Forbidden)
            {
                throw new ApiForbiddenException(message, errors);
            }

            throw new ApiHttpException(message, statusCode, errors);
        }
    }
}
