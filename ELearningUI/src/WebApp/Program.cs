using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
using WebApp.ApiClients;
using WebApp.ApiClients.Handlers;
using WebApp.Consts;
using WebApp.Interfaces;
using WebApp.Middlewares;
using WebApp.Services;
using WireMock.Handlers;
using WireMock.Net.StandAlone;
using WireMock.Settings;

namespace WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Load .env file
            var envPath = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", ".env");
            if (File.Exists(envPath))
            {
                Env.Load(envPath);
            }

            var builder = WebApplication.CreateBuilder(args);

            // Override appsettings with environment variables
            builder.Configuration.AddEnvironmentVariables();

            var enableMockApi = builder.Configuration.GetValue("Api:Mock:Enable", true);
            if (enableMockApi)
            {
                var mockApiPort = builder.Configuration.GetValue("Api:Mock:Port", 9000);
                StandAloneApp.Start(
                    new WireMockServerSettings()
                    {
                        Port = mockApiPort,
                        ReadStaticMappings = true,
                        FileSystemHandler = new LocalFileSystemHandler(AppConsts.MockApiConfigFolder),
                        StartAdminInterface = true,
                        WatchStaticMappings = true,
                    }
                );
            }

            builder.Services.AddControllersWithViews();
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            builder
                .Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.Name = AuthConsts.IdentityCookieName;
                    options.Cookie.SameSite = SameSiteMode.Strict;
                    options.Cookie.HttpOnly = true;
                    options.LoginPath = "/Auth/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                });
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
                options.AddPolicy("User", policy => policy.RequireRole("User"));
            });

            builder.Services.AddTransient<AuthHandler>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddHttpClient<IAuthApiClient, AuthApiClient>();
            builder
                .Services.AddHttpClient<IELearningApiClient, ELearningApiClient>()
                .AddHttpMessageHandler<AuthHandler>();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/StatusCodes/500");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseStatusCodePagesWithReExecute("/StatusCodes/{0}");
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseRedirectOnCustomException();
            app.UseAuthorization();
            app.MapStaticAssets();
            app.MapControllerRoute(
              name: "admin-course-slug",
              pattern: "Admin/Course/{slug}/Edit",
              defaults: new { area = "Admin", controller = "Course", action = "Edit" }
            );
            app.MapControllerRoute(name: "Areas", pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
            app.MapControllerRoute(name: "default-slug", pattern: "{controller=Home}/{action=Index}/{slug}");
            app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
