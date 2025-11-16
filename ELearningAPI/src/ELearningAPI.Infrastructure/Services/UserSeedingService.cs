using System.Text.Json;
using ELearningAPI.Application.DTOs.Seeding;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using ELearningAPI.Infrastructure.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace ELearningAPI.Infrastructure.Services
{
    public class UserSeedingService : IUserSeedingService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly IWebHostEnvironment _env;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserSeedingService> _logger;

        public UserSeedingService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole<Guid>> roleManager,
            IWebHostEnvironment env,
            IUnitOfWork unitOfWork,
            ILogger<UserSeedingService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _env = env;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task SeedUsersFromJsonAsync()
        {
            try
            {
                await EnsureRolesExistAsync();

                // Read JSON files
                var seedDataPath = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData");

                var applicationUsersJson = await File.ReadAllTextAsync(Path.Combine(seedDataPath, "application-users.json"));
                var domainUsersJson = await File.ReadAllTextAsync(Path.Combine(seedDataPath, "domain-users.json"));

                var applicationUsersData = JsonSerializer.Deserialize<List<ApplicationUserSeedData>>(applicationUsersJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                var domainUsersData = JsonSerializer.Deserialize<List<DomainUserSeedData>>(domainUsersJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (applicationUsersJson == null || applicationUsersData == null || domainUsersJson == null || domainUsersData == null)
                {
                    _logger.LogError("Some of json files are missing or having no data");
                    return;
                }

                const string defaultPassword = "Admin123!";

                for (int i = 0; i < applicationUsersData.Count; i++)
                {
                    var appUserData = applicationUsersData[i];
                    var domainUserData = domainUsersData[i];

                    if (string.IsNullOrEmpty(appUserData.Email))
                    {
                        _logger.LogWarning($"Skipping user at index {i} due to missing email.");
                        continue;
                    }

                    var existingUser = await _userManager.FindByEmailAsync(appUserData.Email);
                    if (existingUser != null)
                    {
                        _logger.LogInformation($"User {appUserData.Email} already exists, skipping...");
                        continue;
                    }

                    // Create ApplicationUser with generated GUID
                    var applicationUser = new ApplicationUser
                    {
                        Email = appUserData.Email,
                        UserName = appUserData.UserName,
                        EmailConfirmed = appUserData.EmailConfirmed,
                    };

                    var result = await _userManager.CreateAsync(applicationUser, defaultPassword);
                    if (!result.Succeeded)
                    {
                        var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                        throw new ValidationException($"Failed to create user: {errors}");
                    }

                    // Confirm email
                    var token = await _userManager.GenerateEmailConfirmationTokenAsync(applicationUser);
                    var emailResult = await _userManager.ConfirmEmailAsync(applicationUser, token);
                    if (!result.Succeeded)
                    {
                        var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                        throw new ApplicationException($"Failed to confirm email: {errors}");
                    }

                    // Create DomainUser 
                    var domainUser = new DomainUser
                    {
                        Id = applicationUser.Id, // Use the same ID as ApplicationUser
                        FullName = domainUserData.FullName,
                        DateOfBirth = domainUserData.DateOfBirth,
                        Address = domainUserData.Address,
                        CreatedDate = domainUserData.CreatedDate,
                        IsDeleted = false
                    };

                    await _unitOfWork.GetRepository<DomainUser, Guid>().AddAsync(domainUser);
                    await _unitOfWork.SaveChangesAsync();

                    // Add user to roles
                    if (appUserData.Roles?.Any() == true)
                    {
                        var roleResult = await _userManager.AddToRolesAsync(applicationUser, appUserData.Roles);
                        if (!roleResult.Succeeded)
                        {
                            _logger.LogWarning($"Failed to add roles to user {appUserData.Email}: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                        }
                        else
                        {
                            _logger.LogInformation($"Successfully added roles [{string.Join(", ", appUserData.Roles)}] to user {appUserData.Email}");
                        }
                    }

                    _logger.LogInformation($"Successfully created user {appUserData.Email} with ID {domainUser.Id}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while seeding users from JSON");
                throw;
            }
        }

        private async Task EnsureRolesExistAsync()
        {
            var roles = new[] { Roles.Default, Roles.Admin, Roles.Instructor };

            foreach (var roleName in roles)
            {
                var roleExists = await _roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                {
                    var role = new IdentityRole<Guid>(roleName)
                    {
                        Id = Guid.NewGuid(),
                        NormalizedName = roleName.ToUpper()
                    };
                    var result = await _roleManager.CreateAsync(role);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation($"Created role: {roleName}");
                    }
                    else
                    {
                        _logger.LogError($"Failed to create role {roleName}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }
    }
}
