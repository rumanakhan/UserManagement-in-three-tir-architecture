using UserManagement.Shared.DTOs;

namespace UserManagement.Shared.Interfaces;

public interface IUserService
{
    Task<UserResponseDto> RegisterAsync(UserRegisterDto registerDto);
    Task<UserResponseDto> UpdateAsync(string userId, UserUpdateDto updateDto);
}
