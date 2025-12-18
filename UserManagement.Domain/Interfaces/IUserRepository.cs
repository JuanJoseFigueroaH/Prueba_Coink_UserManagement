using UserManagement.Domain.Entities;

namespace UserManagement.Domain.Interfaces;

public interface IUserRepository
{
    Task<(int UserId, string Message, int ResultCode)> RegisterUserAsync(
        string name, 
        string phone, 
        int countryId, 
        int stateId, 
        int cityId, 
        string address);

    Task<User?> GetUserByIdAsync(int userId);

    Task<IEnumerable<User>> GetAllUsersAsync();

    Task<(string Message, int ResultCode)> UpdateUserAsync(
        int userId,
        string name, 
        string phone, 
        int countryId, 
        int stateId, 
        int cityId, 
        string address);

    Task<(string Message, int ResultCode)> DeleteUserAsync(int userId);
}
