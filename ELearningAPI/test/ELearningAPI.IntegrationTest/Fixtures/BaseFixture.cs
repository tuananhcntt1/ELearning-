using ELearningAPI.Application.Common.Cache;
using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Infrastructure.Data;
using ELearningAPI.WebAPI;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Respawn;
using Respawn.Graph;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ELearningAPI.IntegrationTest.Fixtures
{
    public abstract class BaseFixture
    {
        protected abstract string dbName { get; }

        private const string DefaultUser = "emily.johnson@student.com";
        private const string Admin = "admin@elearning.com";
        private const string DefaultPassword = "Admin123!";
        public CustomWebApplicationFactory<Program> Factory { get; }
        public HttpClient Client { get; }
        public ICacheService CacheService;
        private Respawner _respawner;

        public BaseFixture()
        {
            Factory = new CustomWebApplicationFactory<Program>(dbName);
            Client = Factory.CreateClient();

            using var scope = Factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            CacheService = scope.ServiceProvider.GetRequiredService<ICacheService>();

            var connectionString = GetConnectionString();
            _respawner = Respawner.CreateAsync(connectionString, new RespawnerOptions
            {
                DbAdapter = DbAdapter.SqlServer,
                TablesToIgnore = new Table[] { new Table("__EFMigrationsHistory") }, // Ignore EF migrations table
            }).GetAwaiter().GetResult();
        }

        #region Seed data
        public async Task ResetDatabaseAsync()
        {
            await ClearDatabaseAsync();
            ExecuteSqlSeedScript();
        }

        public async Task ClearDatabaseAsync()
        {
            var connectionString = GetConnectionString();
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            await ClearAllCacheAsync();
            // Reset database using Respawner
            await _respawner.ResetAsync(connection);

            // Re-seed necessary data for the test
            using var scope = Factory.Services.CreateScope();
            var userSeedingService = scope.ServiceProvider.GetRequiredService<IUserSeedingService>();
            await userSeedingService.SeedUsersFromJsonAsync();
        }

        public async Task ClearAllCacheAsync()
        {
            foreach (var tag in CacheTags.All)
            {
                await CacheService.RemoveByTag(tag);
            }
        }

        public void ExecuteSqlSeedScript()
        {
            using var scope = Factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var basePath = AppContext.BaseDirectory;
            var sqlScriptPath = Path.Combine(basePath, "Fixtures", "DataSeedScripts", "DataSeed.sql");

            if (!File.Exists(sqlScriptPath))
                throw new FileNotFoundException("Seed script not found.", sqlScriptPath);

            var sql = File.ReadAllText(sqlScriptPath);
            var sqlBatches = Regex.Split(sql, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            foreach (var batch in sqlBatches)
            {
                var trimmed = batch.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                {
                    dbContext.Database.ExecuteSqlRaw(trimmed);
                }
            }
        }

        private string GetConnectionString()
        {
            using var scope = Factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return dbContext.Database.GetConnectionString();
        }
        #endregion

        #region Get Token

        public Task<string> GetAuthTokenAsync(string email = DefaultUser, string password = DefaultPassword) => GetTokenAsync(email, password);
        public Task<string> GetAdminAuthTokenAsync(string email = Admin, string password = DefaultPassword) => GetTokenAsync(email, password);

        public async Task<string> GetTokenAsync(string email, string password)
        {
            var authResult = await GetAuthResponseAsync(email, password);
            return authResult.AccessToken;
        }

        public async Task<AuthResultDto> GetAuthResponseAsync(string username = DefaultUser, string password = DefaultPassword)
        {
            var (data, userId) = await GetAuthResponseAndUserIdAsync(username, password);
            return data;
        }

        public async Task<(AuthResultDto Auth, Guid UserId)> GetAuthResponseAndUserIdAsync(string username = DefaultUser, string password = DefaultPassword)
        {
            var registerDto = new
            {
                Username = username,
                Email = $"{username}@test.com",
                Password = password
            };
            var registerContent = new StringContent(
                JsonSerializer.Serialize(registerDto),
                Encoding.UTF8,
                "application/json"
            );

            var registerResponse = await Client.PostAsync("/api/auth/register", registerContent);

            Guid userId = Guid.Empty;
            if (registerResponse.IsSuccessStatusCode)
            {
                var registerJson = await registerResponse.Content.ReadAsStringAsync();
                var registerResult = JsonSerializer.Deserialize<ApiResponse<Guid>>(registerJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                userId = registerResult!.Data;
            }

            var loginDto = new
            {
                Username = username,
                Password = password
            };
            var loginContent = new StringContent(
                JsonSerializer.Serialize(loginDto),
                Encoding.UTF8,
                "application/json"
            );

            var loginResponse = await Client.PostAsync("/api/auth/login", loginContent);
            loginResponse.EnsureSuccessStatusCode();

            var loginJson = await loginResponse.Content.ReadAsStringAsync();
            var loginResult = JsonSerializer.Deserialize<ApiResponse<AuthResultDto>>(loginJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return (loginResult!.Data, userId);
        }
        #endregion

        public void Dispose()
        {
            Factory.Dispose();
            Client.Dispose();
        }
    }
}
