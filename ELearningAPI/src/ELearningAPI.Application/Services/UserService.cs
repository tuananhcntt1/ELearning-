using AutoMapper;
using ELearningAPI.Application.Common;
using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Exceptions;
using ELearningAPI.Application.Response;
using ELearningAPI.Application.Services.Interfaces;
using ELearningAPI.Domain.Entities;
using ELearningAPI.Domain.Interfaces;
using System.Net;

namespace ELearningAPI.Application.Services
{
    public class UserService
    (
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService,
        IAuthService authService,
        IRoleService roleService,
        IIdentityService identityService
    ) : IUserService
    {
        public async Task<ApiResponse<UserDto>> CreateUserAsync(
            CreateUserDto createUserDto,
            CancellationToken cancellation)
        {

            var registerDto = new RegisterDto(
                createUserDto.Username,
                createUserDto.Email,
                createUserDto.Password);

            var authResult = await authService.RegisterAsync(registerDto, cancellation);
            if (authResult.StatusCode != HttpStatusCode.Created)
            {
                return ApiResponse<UserDto>.ErrorResponse(
                    $"Failed to create application user: {authResult.Message}",
                    authResult.StatusCode);
            }
            

            var userId = authResult.Data;
            DomainUser? domainUser = null;
            var userRepo = unitOfWork.GetRepository<DomainUser, Guid>();

            try
            {
                domainUser = await userRepo.GetByIdAsync(userId)
                             ?? throw new NotFoundException("DomainUser record not found.");
         

                mapper.Map(createUserDto, domainUser);
                await unitOfWork.SaveChangesAsync(cancellation);
                await identityService.SetEmailConfirmedAsync(userId, true, cancellation);

                if (createUserDto.Roles != null && createUserDto.Roles.Any())
                {
                    await roleService.UpdateRolesAsync(userId, createUserDto.Roles, cancellation);
                }
            }
            catch (Exception ex)
            {
                await identityService.DeleteUserAsync(userId, cancellation);

                if (domainUser != null)
                {
                    await userRepo.DeleteAsync(domainUser);
                    await unitOfWork.SaveChangesAsync(cancellation);
                }
                throw new ApplicationException("User creation failed and all changes have been rolled back.", ex);

            }
            var finalRoles = roleService.GetRoles(userId).ToList();

            var resultDto = mapper.Map<UserDto>(domainUser) with { Roles = finalRoles };

            return ApiResponse<UserDto>.SuccessResponse(
                resultDto,
                "User created successfully",
                HttpStatusCode.Created);
        }

        public async Task<ApiResponse<IEnumerable<UserDto>>> GetAllUsersAsync(CancellationToken cancellation)
        {
            var query = await unitOfWork
                .GetRepository<DomainUser, Guid>()
                .GetQueryAsync();

            var domainUsers = query.ToList();

            var userDtos = new List<UserDto>(domainUsers.Count);
            foreach (var domainUser in domainUsers)
            {
                var applicationUserDto = await identityService
                    .GetUserByIdAsync(domainUser.Id, cancellation)
                    ?? throw new NotFoundException("Application user not found.");

                var roles = roleService.GetRoles(domainUser.Id).ToList();

                userDtos.Add(new UserDto
                {
                    Id = domainUser.Id,
                    UserName = applicationUserDto.Username,
                    Email = applicationUserDto.Email,
                    FullName = domainUser.FullName,
                    DateOfBirth = domainUser.DateOfBirth,
                    Address = domainUser.Address,
                    Roles = roles
                });
            }

            return ApiResponse<IEnumerable<UserDto>>
                .SuccessResponse(userDtos, "Users retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(Guid id, CancellationToken cancellation)
        {
            ValidateUserAccess(id, "view");
            var domainUser = await unitOfWork.GetRepository<DomainUser, Guid>().GetByIdAsync(id) ?? throw new NotFoundException("User not found.");
            var applicationUserDto = await identityService.GetUserByIdAsync(id, cancellation)
                                    ?? throw new NotFoundException("Application user not found.");
            var roles = roleService.GetRoles(id).ToList();

            var userDto = new UserDto
            {
                Id = id,
                UserName = applicationUserDto.Username,
                Email = applicationUserDto.Email,
                FullName = domainUser.FullName,
                DateOfBirth = domainUser.DateOfBirth,
                Address = domainUser.Address,
                Roles = roles,
                LastModified = domainUser.LastModified,
                CreatedDate = domainUser.CreatedDate,
                LastModifiedBy = domainUser.LastModifiedBy,
                CreatedBy = domainUser.CreatedBy
            };
            return ApiResponse<UserDto>.SuccessResponse(userDto, "User retrieved successfully", HttpStatusCode.OK);
        }

        public async Task<ApiResponse<UserDto>> UpdateUserAsync(
            Guid userId,
            UpdateUserForAdminDto userDto,
            CancellationToken cancellation)
        {
            var userEntity = await unitOfWork.GetRepository<DomainUser, Guid>()
                .GetByIdAsync(userId)
                ?? throw new NotFoundException("User not found.");

            mapper.Map(userDto, userEntity);

            if (userDto.Roles != null)
            {
                await roleService.UpdateRolesAsync(userId, userDto.Roles, cancellation);
            }
            await unitOfWork.GetRepository<DomainUser, Guid>().UpdateAsync(userEntity);
            await unitOfWork.SaveChangesAsync(cancellation);

            var updatedUserDto = mapper.Map<UserDto>(userEntity);

            updatedUserDto = updatedUserDto with { Roles = roleService.GetRoles(userId).ToList() };

            return ApiResponse<UserDto>.SuccessResponse(
                updatedUserDto,
                "User updated successfully",
                HttpStatusCode.OK);
        }

        public async Task<ApiResponse> UpdateUserProfileAsync(UpdateProfileDto userDto, CancellationToken cancellation)
        {
            var userId = currentUserService.UserId ?? throw new UnauthorizedAccessException("User not authenticated");

            var domainUser = await unitOfWork.GetRepository<DomainUser, Guid>()
                .GetByIdAsync(userId)
                ?? throw new NotFoundException("User not found.");

            mapper.Map(userDto, domainUser);
            await unitOfWork.GetRepository<DomainUser, Guid>().UpdateAsync(domainUser);
            await unitOfWork.SaveChangesAsync(cancellation);
            return ApiResponse.SuccessResponse("User profile updated successfully");
        }

        public async Task<ApiResponse> DeleteUserAsync(Guid userId, CancellationToken cancellation)
        {
            ValidateUserAccess(userId, "delete profile");

            await unitOfWork.BeginTransactionAsync(cancellation);

            try
            {
                var domainRepo = unitOfWork.GetRepository<DomainUser, Guid>();
                var domainUser = await domainRepo.GetByIdAsync(userId);
                if (domainUser == null)
                    return ApiResponse.ErrorResponse("User not found.", HttpStatusCode.NotFound);

                await domainRepo.DeleteAsync(domainUser);
                await unitOfWork.SaveChangesAsync(cancellation);

                var identityResult = await identityService.DeleteUserAsync(userId, cancellation);
                if (!identityResult.IsSuccess)
                    throw new ApplicationException($"Failed to delete identity user: {identityResult.Message}");
                await unitOfWork.CommitTransactionAsync(cancellation);

                return ApiResponse.SuccessResponse("User deleted successfully");
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync(cancellation);
                throw new ApplicationException(
                    $"Failed to delete user: {ex.Message}");
            }
        }

        public async Task<ApiResponse> BanUserAsync(BanUserDto dto, CancellationToken cancellation)
        {
            if (dto.IsBanned)
            {
                var farFuture = DateTimeOffset.UtcNow.AddYears(100);
                await identityService.SetLockoutAsync(dto.UserId, true, farFuture);
                return ApiResponse.SuccessResponse("User banned.");
            }
            else
            {
                await identityService.SetLockoutAsync(dto.UserId, false, null);
                return ApiResponse.SuccessResponse("User unbanned.");
            }
        }

        private void ValidateUserAccess(Guid targetUserId, string operation)
        {
            if (!currentUserService.HasAccess(targetUserId))
            {
                if (currentUserService.UserId is not Guid)
                    throw new UnauthorizedException("User is not authenticated");

                throw new ForbiddenException(
                    $"You do not have permission to {operation} this user profile.");
            }
        }
    }
}
