using UserManagement.Application.DTOs;

namespace UserManagement.Application.Services;

public interface IUserService
{
    Task<ApiResponse<int>> RegisterUserAsync(RegisterUserRequest request);
    Task<ApiResponse<UserResponse>> GetUserByIdAsync(int userId);
    Task<ApiResponse<IEnumerable<UserResponse>>> GetAllUsersAsync();
    Task<ApiResponse<bool>> UpdateUserAsync(int userId, UpdateUserRequest request);
    Task<ApiResponse<bool>> DeleteUserAsync(int userId);
}
