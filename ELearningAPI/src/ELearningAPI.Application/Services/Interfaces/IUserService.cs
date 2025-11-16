using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ELearningAPI.Application.DTOs.Auth;
using ELearningAPI.Application.DTOs.User;
using ELearningAPI.Application.Response;

namespace ELearningAPI.Application.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<UserDto>> CreateUserAsync(CreateUserDto dto, CancellationToken cancellation);
        Task<ApiResponse<IEnumerable<UserDto>>> GetAllUsersAsync(CancellationToken cancellation);
        Task<ApiResponse<UserDto>> GetUserByIdAsync(Guid id, CancellationToken cancellation);
        Task<ApiResponse<UserDto>> UpdateUserAsync(
            Guid userId,
            UpdateUserForAdminDto userRoleDto,
            CancellationToken cancellation
        );
        Task<ApiResponse> UpdateUserProfileAsync(UpdateProfileDto userDto, CancellationToken cancellation);
        Task<ApiResponse> DeleteUserAsync(Guid id, CancellationToken cancellation);
        Task<ApiResponse> BanUserAsync(BanUserDto dto, CancellationToken cancellation);
 
    }

}
