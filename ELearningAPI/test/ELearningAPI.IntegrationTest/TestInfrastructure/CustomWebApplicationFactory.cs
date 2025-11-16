using ELearningAPI.Infrastructure.Data;
using ELearningAPI.IntegrationTest.TestInfrastructure.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public class CustomWebApplicationFactory<TEntryPoint>
: WebApplicationFactory<TEntryPoint> where TEntryPoint : class
{
    private readonly string _dbName;
    public CustomWebApplicationFactory(string dbName)
    {
        _dbName = dbName;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Test");

        builder.ConfigureAppConfiguration((context, config) =>
        {
            var env = context.HostingEnvironment;

            config.SetBasePath(Directory.GetCurrentDirectory());
            config.AddJsonFile("appsettings.json", optional: true);
            config.AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);
            config.AddEnvironmentVariables();
        });

        builder.ConfigureServices((context, services) =>
        {
            var configuration = context.Configuration;

            var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                                   $"Server=.;Database={_dbName};User Id=sa;Password=Admin123!;TrustServerCertificate=true;";

            var builder = new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = _dbName 
            };

            var finalConnectionString = builder.ConnectionString;

            // Remove existing DbContext
            var dbContextDescriptors = services
                .Where(d => d.ServiceType == typeof(ApplicationDbContext)
                         || d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>))
                .ToList();

            foreach (var descriptor in dbContextDescriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(finalConnectionString,
                    sqlOptions =>
                    {
                        sqlOptions.MigrationsAssembly("ELearningAPI.Infrastructure");
                    });
            });

            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureDeleted();
            db.Database.Migrate();

            services.AddAuthentication("TestScheme")
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("TestScheme", options => { });
        });
    }
}