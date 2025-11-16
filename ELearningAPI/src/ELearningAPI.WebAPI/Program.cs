using ELearningAPI.WebAPI.Extensions;
using ELearningAPI.WebAPI.Filters;
using ELearningAPI.WebAPI.Middlewares;
using Scalar.AspNetCore;
using Serilog;

namespace ELearningAPI.WebAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            try
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add Serilog
                builder.AddSerilog();

                // Add services to the container.
                builder.Services.AddApplicationServices(builder.Configuration);
                builder.Services.AddInfrastructure(builder.Configuration);

                builder.Services.AddRouting(options =>
                {
                    options.LowercaseUrls = true;
                    options.LowercaseQueryStrings = true;
                });

                builder
                    .Services.AddControllers(options =>
                    {
                        options.Filters.Add<ValidationFilter>();
                        options.Filters.Add<AsyncValidationFilter>();
                    })
                    .ConfigureApiBehaviorOptions(options =>
                    {
                        // Turn off built-in ModelStateInvalidFilter
                        options.SuppressModelStateInvalidFilter = true;
                    });

                // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
                builder.Services.AddOpenApiDocumentation();
                builder.Services.AddTransient<ExceptionHandlingMiddleware>();

                var app = builder.Build();

                // Run migrations on startup
                await app.MigrateDatabaseAsync();

                // Configure the HTTP request pipeline.
                if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
                {
                    app.MapOpenApi();
                    app.MapScalarApiReference(options =>
                    {
                        options
                            .WithTitle("ELearning API")
                            .WithTheme(ScalarTheme.BluePlanet)
                            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
                    });
                }

                app.UseHttpsRedirection();

                app.UseAuthentication();
                app.UseAuthorization();

                // Add custom request logging middleware
                app.UseMiddleware<RequestLoggingMiddleware>();

                app.UseMiddleware<ExceptionHandlingMiddleware>();
                app.MapControllers();

                Log.Information("ELearning API starting up");
                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "ELearning API terminated unexpectedly");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
