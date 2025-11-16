using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ELearningUI.UnitTest.TestUtils;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using WebApp.ApiClients;
using WebApp.DTOs.User;
using WireMock.Server;

namespace ELearningUI.UnitTest.ApiClients
{
    [Collection("WireMock Collection")]
    public class ELearningApiClientAdminTests
    {
        private readonly HttpClient _httpClient;
        private readonly WireMockServer _server;
        private readonly ELearningApiClient _client;

        public ELearningApiClientAdminTests(WireMockFixture fixture)
        {
            _server = fixture.Server;
            _httpClient = new HttpClient { BaseAddress = new Uri(_server.Url!) };

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    { "Api:Mock:Enable", "true" },
                    { "Api:Mock:Port", "1025" }
                })
                .Build();

            _client = new ELearningApiClient(_httpClient, config);
        }

        [Fact]
        public async Task GetUserById_ShouldReturnUser()
        {
            var userId = Guid.Parse("11111111-1111-1111-1111-111111111111");

            var result = await _client.GetUserById(userId);

            result.Should().NotBeNull();
            result.Id.Should().Be(userId);
            result.UserName.Should().Be("donald.admin");
            result.Email.Should().Be("donald.admin@example.com");
            result.Roles.Should().Contain("Admin");
        }
        [Fact]
        public async Task GetUserList_ShouldReturnUsers()
        {
            var result = await _client.GetUserList();

            result.Should().NotBeNullOrEmpty();
            result.Should().Contain(u => u.UserName == "donald.admin");
            result.Should().Contain(u => u.Roles != null && u.Roles.Contains("Admin"));
        }
        [Fact]
        public async Task CreateUser_ShouldReturnCreatedUser()
        {
            var createDto = new CreateUserDto(
                Username: "newuser",
                Email: "newuser@example.com",
                Password: "StrongPass123!",
                FullName: "New User",
                DateOfBirth: new DateTime(2000, 1, 1),
                Address: "123 Main St",
                Roles: new List<string> { "User" }
            );

            var result = await _client.CreateUser(createDto);

            result.Should().NotBeNull();
            result.UserName.Should().Be("newuser");
            result.Email.Should().Be("newuser@example.com");
            result.FullName.Should().Be("New User");
            result.DateOfBirth.Should().Be(new DateTime(2000, 1, 1));
            result.Address.Should().Be("123 Main St");
            result.Roles.Should().Contain("User");
        }

        [Fact]
        public async Task UpdateUser_ShouldReturnUpdatedUser()
        {
            var userId = Guid.Parse("f73d1d50-1e9d-4e1d-9001-08ddae3440da");

            var updateDto = new UpdateUserForAdminDto
            {
                FullName = "Alice Carter",
                DateOfBirth = new DateTime(1995, 5, 15),
                Address = "456 Updated Street",
                Roles = new List<string> { "Admin", "Instructor" }
            };

            var result = await _client.UpdateUser(userId, updateDto);

            result.Should().NotBeNull();
            result.Id.Should().Be(userId);
            result.FullName.Should().Be("Alice Carter");
            result.DateOfBirth.Should().Be(new DateTime(1995, 5, 15));
            result.Address.Should().Be("456 Updated Street");
            result.Roles.Should().Contain(new[] { "Admin", "Instructor" });
        }

        [Fact]
        public async Task DeleteUser_ShouldSucceed()
        {
            var userId = Guid.Parse("33333333-3333-3333-3333-333333333333");

            var act = async () => await _client.DeleteUser(userId);

            await act.Should().NotThrowAsync();
        }

    }
}
