using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs;
using UserManagement.Shared.Entities;

namespace UserManagement.Shared.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> RegisterAsync(UserRegisterDto registerDto);
    Task<UserResponseDto> UpdateAsync(string userId, UserUpdateDto updateDto);
    Task<UserResponseDto> AdminCreateUserAsync(AdminCreateUserDto adminDto);
    Task<UserResponseDto> UpdateUserStatusAsync(string userId, UserStatus status);
    Task<IEnumerable<UserResponseDto>> GetUsersAsync(UserRole? role = null, UserStatus? status = null);
}
