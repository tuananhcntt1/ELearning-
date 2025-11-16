using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ELearningAPI.Application.Response;
using ELearningAPI.IntegrationTest.Fixtures;
using FluentAssertions;
using ELearningAPI.Application.DTOs.Auth;
using Azure.Core;
using System.Net.Http.Headers;
using ELearningAPI.Domain.Entities;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;
using System.Text.Json;

namespace ELearningAPI.IntegrationTest.ELearningAPI.Tests.Auth
{
    [Collection("Seeded DB Collection")]
    public class RefreshTests
    {
        private readonly HttpClient _client;
        private readonly TestDatabaseFixture _fixture;

        public RefreshTests(TestDatabaseFixture fixture)
        {
            _fixture = fixture;
            _client = fixture.Client;
        }

        [Fact]
        public async Task RefreshToken_WhenValidToken_ReturnSuccessfully()
        {
            // Arrange
            _client.DefaultRequestHeaders.Clear();
            var (authResult, userId) = await _fixture.GetAuthResponseAndUserIdAsync();

            _client.DefaultRequestHeaders.Add("Refresh-Token", authResult.RefreshToken);

            // Act
            var response = await _client.PostAsync("/api/Auth/refresh", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResultDto>>();
            result.Should().NotBeNull();
            result.Data.Should().NotBeNull();
            result.Data.AccessToken.Should().NotBeNull();
            result.Data.RefreshToken.Should().NotBeNull();
            result!.IsSuccess.Should().BeTrue();

            _client.DefaultRequestHeaders.Clear();
        }

        [Fact]
        public async Task RefreshToken_WhenNotHaveRefreshToken_ReturnBadRequest()
        {
            // Arrange
            var (authResult, userId) = await _fixture.GetAuthResponseAndUserIdAsync();

            _client.DefaultRequestHeaders.Add("Refresh-Token", "MockRefreshToken");

            // Act
            var response = await _client.PostAsync("/api/Auth/refresh", null);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

            var result = await response.Content.ReadFromJsonAsync<ApiResponse>();
            result.Should().NotBeNull();
            result!.IsSuccess.Should().BeFalse();
            result!.Message.Should().Be("Invalid refresh token.");

            _client.DefaultRequestHeaders.Clear();
        }
    }
}
