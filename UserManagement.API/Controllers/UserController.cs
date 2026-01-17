using Microsoft.AspNetCore.Mvc;
using UserManagement.Shared.DTOs;
using UserManagement.Shared.Entities;
using UserManagement.Shared.Interfaces;

namespace UserManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserResponseDto>> Register(UserRegisterDto registerDto)
    {
        var result = await _userService.RegisterAsync(registerDto);
        return CreatedAtAction(nameof(Register), new { id = result.Id }, result);
    }

    [HttpPut("profile/{id}")]
    public async Task<ActionResult<UserResponseDto>> UpdateProfile(string id, UserUpdateDto updateDto)
    {
        var result = await _userService.UpdateAsync(id, updateDto);
        return Ok(result);
    }

    [HttpPost("admin/create")]
    public async Task<ActionResult<UserResponseDto>> AdminCreate(AdminCreateUserDto adminDto)
    {
        var result = await _userService.AdminCreateUserAsync(adminDto);
        return CreatedAtAction(nameof(AdminCreate), new { id = result.Id }, result);
    }

    [HttpPut("admin/status/{id}")]
    public async Task<ActionResult<UserResponseDto>> AdminUpdateStatus(string id, [FromQuery] UserStatus status)
    {
        var result = await _userService.UpdateUserStatusAsync(id, status);
        return Ok(result);
    }

    [HttpGet("admin/users")]
    public async Task<ActionResult<IEnumerable<UserResponseDto>>> AdminGetUsers([FromQuery] UserRole? role, [FromQuery] UserStatus? status)
    {
        var result = await _userService.GetUsersAsync(role, status);
        return Ok(result);
    }
}
