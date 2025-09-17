using Dapper;
using System.Data;
using TodoAPI_Dapper_MySQL.Models;

namespace TodoAPI_Dapper_MySQL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbConnection _connection;

        public UserRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            var sql = "SELECT Id, Name, Email, CreatedAt, UpdatedAt FROM Users";
            return await _connection.QueryAsync<User>(sql);
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            var sql = "SELECT Id, Name, Email, PasswordHash, CreatedAt, UpdatedAt FROM Users WHERE Id = @Id";
            return await _connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var sql = "SELECT Id, Name, Email, PasswordHash, CreatedAt, UpdatedAt FROM Users WHERE Email = @Email";
            return await _connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
        }

        public async Task<int> CreateUserAsync(User user)
        {
            var sql = @"INSERT INTO Users (Name, Email, PasswordHash, CreatedAt, UpdatedAt) 
                       VALUES (@Name, @Email, @PasswordHash, @CreatedAt, @UpdatedAt);
                       SELECT LAST_INSERT_ID();";

            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;
            return await _connection.QuerySingleAsync<int>(sql, user);
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            var sql = @"UPDATE Users 
                       SET Name = @Name, Email = @Email, UpdatedAt = @UpdatedAt 
                       WHERE Id = @Id";

            user.UpdatedAt = DateTime.Now;
            var affectedRows = await _connection.ExecuteAsync(sql, user);
            return affectedRows > 0;
        }

        public async Task<bool> UpdateUserPasswordAsync(int userId, string newPasswordHash)
        {
            var sql = @"UPDATE Users 
                       SET PasswordHash = @PasswordHash, UpdatedAt = @UpdatedAt 
                       WHERE Id = @UserId";

            try
            {
                // Ensure connection is open
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }

                var affectedRows = await _connection.ExecuteAsync(sql, new { 
                    UserId = userId, 
                    PasswordHash = newPasswordHash,
                    UpdatedAt = DateTime.Now
                });

                // Log thêm thông tin debug
                Console.WriteLine($"UpdateUserPasswordAsync - UserId: {userId}, NewHashLength: {newPasswordHash?.Length}, AffectedRows: {affectedRows}");

                return affectedRows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateUserPasswordAsync: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var sql = "DELETE FROM Users WHERE Id = @Id";
            var affectedRows = await _connection.ExecuteAsync(sql, new { Id = id });
            return affectedRows > 0;
        }

        public async Task<int> CountByUserIdAsync(int userId)
        {
            var sql = "SELECT COUNT(*) FROM Users WHERE Id = @UserId";
            return await _connection.QuerySingleAsync<int>(sql, new { UserId = userId });
        }
    }
}