using TodoAPI_Dapper_MySQL.Models;

namespace TodoAPI_Dapper_MySQL.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);
        Task<int> CreateUserAsync(User user);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> UpdateUserPasswordAsync(int userId, string newPasswordHash);
        Task<bool> DeleteUserAsync(int id);
        Task<int> CountByUserIdAsync(int userId); // Thêm method này cho health check
    }
}