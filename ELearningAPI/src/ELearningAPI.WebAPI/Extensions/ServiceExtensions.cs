using System.Text;
using CloudinaryDotNet;
using ELearningAPI.Application.Services;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Application.Validators;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Domain.Settings;
using ELearningAPI.Infrastructure.Data;
using ELearningAPI.Infrastructure.Identity;
using ELearningAPI.Infrastructure.Services;
using ELearningAPI.Infrastructure.Settings;
using ELearningAPI.Infrastructure.UnitOfWork;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;
using ZiggyCreatures.Caching.Fusion;

namespace ELearningAPI.WebAPI.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            var cloudName = configuration["Cloudinary:CloudName"];
            var apiKey = configuration["Cloudinary:ApiKey"];
            var apiSecret = configuration["Cloudinary:ApiSecret"];
            if (new[] { cloudName, apiKey, apiSecret }.Any(string.IsNullOrWhiteSpace))
            {
                throw new ArgumentException(
                    "Cloudinary account details were not specified in appsettings.json"
                );
            }
            services.AddSingleton(new Cloudinary(new Account(cloudName, apiKey, apiSecret)));

            services.AddValidatorsFromAssemblyContaining<CreateCategoryValidator>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<ITagService, TagService>();
            services.AddScoped<ISectionService, SectionService>();
            services.AddScoped<ITagService, TagService>();
            services.AddScoped<IQuizService, QuizService>();
            services.AddScoped<IQuizAnswerService, QuizAnswerService>();
            services.AddScoped<IQuizQuestionService, QuizQuestionService>();
            services.AddScoped<ILessonService, LessonService>();
            services.AddScoped<ILinkedListService, LinkedListService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IUserQuizService, UserQuizService>();
            services.AddScoped<ILessonService, LessonService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<ILessonMaterialService, LessonMaterialService>();
            services.AddScoped<ILinkedListService, LinkedListService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IRoleService, IdentityRoleService>();
            services.AddScoped<IIdentityService, IdentityService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICloudinaryService, CloudinaryService>();
            services.AddScoped<IContactService, ContactService>();

            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            return services;
        }

        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            var emailConfig = configuration.GetSection("EmailConfiguration").Get<EmailSettings>()
                ?? throw new InvalidOperationException("Email configuration is not set up properly in appsettings.Developement.json");
            services.Configure<EmailSettings>(configuration.GetSection("EmailConfiguration"));

            var frontendSettings = configuration.GetSection("Frontend").Get<FrontendSettings>()
                ?? throw new InvalidOperationException("Frontend settings are not configured properly in appsettings.Developement.json");
            services.Configure<FrontendSettings>(configuration.GetSection("Frontend"));

            var fusionCacheSettings =
                configuration.GetSection("FusionCache").Get<FusionCacheSettings>()
                ?? throw new InvalidOperationException(
                    "FusionCache settings are not configured properly"
                );

            var redisSettings =
                configuration.GetSection("Redis").Get<RedisSettings>()
                ?? throw new InvalidOperationException(
                    "Redis settings are not configured properly"
                );

            // Add FusionCache settings from configuration
            services.Configure<FusionCacheSettings>(configuration.GetSection("FusionCache"));
            services
                .AddFusionCache()
                .WithNewtonsoftJsonSerializer()
                .WithDistributedCache(
                    new RedisCache(
                        new RedisCacheOptions
                        {
                            ConfigurationOptions = new ConfigurationOptions
                            {
                                EndPoints = { redisSettings.DefaultConnection },
                                SslHost = redisSettings.DefaultConnection,
                                User = redisSettings.User,
                                Password = redisSettings.Password,
                                ConnectTimeout = redisSettings.ConnectTimeout,
                                ConnectRetry = redisSettings.ConnectRetry,
                                AbortOnConnectFail = redisSettings.AbortOnConnectFail,
                            },
                        }
                    )
                )
                .WithDefaultEntryOptions(
                    new FusionCacheEntryOptions
                    {
                        Duration = TimeSpan.FromSeconds(fusionCacheSettings.DurationSeconds),
                        IsFailSafeEnabled = fusionCacheSettings.IsFailSafeEnabled,
                        FailSafeThrottleDuration = TimeSpan.FromSeconds(
                            fusionCacheSettings.FailSafeThrottleSeconds
                        ),
                        FailSafeMaxDuration = TimeSpan.FromSeconds(
                            fusionCacheSettings.FailSafeMaxDuration
                        ),
                        DistributedCacheHardTimeout = TimeSpan.FromSeconds(
                            fusionCacheSettings.DistributedCacheHardTimeout
                        ),
                    }
                );

            // 1) EF Core DbContext
            services.AddDbContext<ApplicationDbContext>(opts =>
                opts.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            );

            // 2) ASP.NET Core Identity (full-stack: users + roles + sign-in)
            services
                .AddIdentity<ApplicationUser, IdentityRole<Guid>>(opts =>
                {
                    opts.Password.RequiredLength = 6;
                    opts.Password.RequireUppercase = true;
                    opts.Password.RequireDigit = true;
                    opts.Password.RequireNonAlphanumeric = false;

                    opts.User.RequireUniqueEmail = true;

                    opts.Lockout.AllowedForNewUsers = true;
                    opts.Lockout.MaxFailedAccessAttempts = 5;
                    opts.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders()
                .AddSignInManager<SignInManager<ApplicationUser>>();

            // 3) JWT Authentication
            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    var jwtKey = configuration["Jwt:Key"];
                    var jwtIssuer = configuration["Jwt:Issuer"];

                    if (string.IsNullOrEmpty(jwtKey) || string.IsNullOrEmpty(jwtIssuer))
                    {
                        throw new InvalidOperationException("JWT configuration is missing");
                    }

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtIssuer,
                        ValidAudience = jwtIssuer,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                        ClockSkew = TimeSpan.Zero,
                    };
                });

            // 4) Application-level services
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IRoleService, IdentityRoleService>();
            services.AddScoped<IUserSeedingService, UserSeedingService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ICacheService, FusionCacheService>();
            services.AddScoped<IEmailTemplateService, EmailTemplateService>();
            return services;
        }

        /// <summary>
        /// Run EF Core migrations on startup
        /// </summary>
        /// <param name="app">WebApplication instance</param>
        /// <returns>WebApplication for method chaining</returns>
        public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                logger.LogInformation("Checking database connection...");

                var maxRetries = 10;
                var delay = TimeSpan.FromSeconds(5);

                for (int i = 0; i < maxRetries; i++)
                {
                    try
                    {
                        await context.Database.CanConnectAsync();
                        logger.LogInformation("Database connection successful.");
                        break;
                    }
                    catch (Exception ex)
                    {
                        if (i == maxRetries - 1)
                        {
                            logger.LogError(
                                ex,
                                "Failed to connect to database after {MaxRetries} attempts",
                                maxRetries
                            );
                            throw;
                        }

                        logger.LogWarning(
                            "Database connection failed (attempt {Attempt}/{MaxRetries}): {Message}",
                            i + 1,
                            maxRetries,
                            ex.Message
                        );
                        await Task.Delay(delay);
                    }
                }

                // Run migrations
                logger.LogInformation("Applying database migrations...");
                await context.Database.MigrateAsync();
                logger.LogInformation("Database migrations applied successfully.");

                // Seed data
                var userSeedingService =
                    scope.ServiceProvider.GetRequiredService<IUserSeedingService>();
                await userSeedingService.SeedUsersFromJsonAsync();
                logger.LogInformation("Database seeding completed.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while migrating the database");

                // In production, may throw exception
                // In development, may log and continue
                if (app.Environment.IsProduction())
                {
                    throw;
                }

                logger.LogWarning(
                    "Continuing startup despite migration failure in non-production environment"
                );
            }

            return app;
        }

        public static IServiceCollection AddOpenApiDocumentation(this IServiceCollection services)
        {
            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer(
                    (document, context, cancellationToken) =>
                    {
                        document.Components ??= new();
                        document.Components.SecuritySchemes = new Dictionary<
                            string,
                            OpenApiSecurityScheme
                        >
                        {
                            ["Bearer"] = new OpenApiSecurityScheme
                            {
                                Type = SecuritySchemeType.Http,
                                Scheme = "bearer",
                                BearerFormat = "JWT",
                                Description = "Enter your JWT token",
                            },
                            ["RefreshToken"] = new OpenApiSecurityScheme
                            {
                                Type = SecuritySchemeType.ApiKey,
                                In = ParameterLocation.Header,
                                Name = "Refresh-Token",
                                Description = "Enter your refresh token",
                            },
                        };

                        document.Info ??= new OpenApiInfo
                        {
                            Title = "ELearning API",
                            Version = "v1",
                        };

                        var securityRequirement = new OpenApiSecurityRequirement
                        {
                            {
                                new OpenApiSecurityScheme
                                {
                                    Reference = new OpenApiReference
                                    {
                                        Type = ReferenceType.SecurityScheme,
                                        Id = "Bearer",
                                    },
                                },
                                Array.Empty<string>()
                            },
                            {
                                new OpenApiSecurityScheme
                                {
                                    Reference = new OpenApiReference
                                    {
                                        Type = ReferenceType.SecurityScheme,
                                        Id = "RefreshToken",
                                    },
                                },
                                Array.Empty<string>()
                            },
                        };

                        foreach (var path in document.Paths.Values)
                        {
                            foreach (var operation in path.Operations.Values)
                            {
                                operation.Security = new List<OpenApiSecurityRequirement>
                                {
                                    securityRequirement,
                                };
                            }
                        }

                        return Task.CompletedTask;
                    }
                );
            });

            return services;
        }
    }
}
