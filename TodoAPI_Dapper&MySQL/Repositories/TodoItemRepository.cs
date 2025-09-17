using Dapper;
using System.Data;
using TodoAPI_Dapper_MySQL.Models;

namespace TodoAPI_Dapper_MySQL.Repositories
{
    public class TodoItemRepository : ITodoItemRepository
    {
        private readonly IDbConnection _connection;

        public TodoItemRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<TodoItem>> GetTodoItemsByUserIdAsync(int userId)
        {
            var sql = @"SELECT t.Id, t.Title, t.Description, t.IsCompleted, t.UserId, t.CreatedAt, t.UpdatedAt, t.DueDate
                        FROM TodoItems t
                        WHERE t.UserId = @UserId
                        ORDER BY t.CreatedAt DESC";

            return await _connection.QueryAsync<TodoItem>(sql, new { UserId = userId });
        }

        public async Task<IEnumerable<TodoItem>> GetByUserIdWithUserAsync(int userId)
        {
            var sql = @"SELECT t.Id, t.Title, t.Description, t.IsCompleted, t.UserId, t.CreatedAt, t.UpdatedAt, t.DueDate,
                               u.Id, u.Name, u.Email, u.CreatedAt, u.UpdatedAt
                        FROM TodoItems t
                        INNER JOIN Users u ON t.UserId = u.Id
                        WHERE t.UserId = @UserId
                        ORDER BY t.CreatedAt DESC";

            var todoItems = await _connection.QueryAsync<TodoItem, User, TodoItem>(
                sql,
                (todoItem, user) =>
                {
                    todoItem.User = user;
                    return todoItem;
                },
                new { UserId = userId },
                splitOn: "Id"
            );

            return todoItems;
        }

        public async Task<IEnumerable<TodoItem>> GetCompletedByUserIdAsync(int userId)
        {
            var sql = @"SELECT t.Id, t.Title, t.Description, t.IsCompleted, t.UserId, t.CreatedAt, t.UpdatedAt, t.DueDate
                        FROM TodoItems t
                        WHERE t.UserId = @UserId AND t.IsCompleted = 1
                        ORDER BY t.UpdatedAt DESC";

            return await _connection.QueryAsync<TodoItem>(sql, new { UserId = userId });
        }

        public async Task<IEnumerable<TodoItem>> GetPendingByUserIdAsync(int userId)
        {
            var sql = @"SELECT t.Id, t.Title, t.Description, t.IsCompleted, t.UserId, t.CreatedAt, t.UpdatedAt, t.DueDate
                        FROM TodoItems t
                        WHERE t.UserId = @UserId AND t.IsCompleted = 0
                        ORDER BY t.CreatedAt DESC";

            return await _connection.QueryAsync<TodoItem>(sql, new { UserId = userId });
        }

        public async Task<IEnumerable<TodoItem>> GetOverdueByUserIdAsync(int userId)
        {
            var sql = @"SELECT t.Id, t.Title, t.Description, t.IsCompleted, t.UserId, t.CreatedAt, t.UpdatedAt, t.DueDate
                        FROM TodoItems t
                        WHERE t.UserId = @UserId 
                        AND t.IsCompleted = 0 
                        AND t.DueDate IS NOT NULL 
                        AND t.DueDate < @CurrentDate
                        ORDER BY t.DueDate ASC";

            return await _connection.QueryAsync<TodoItem>(sql, new { UserId = userId, CurrentDate = DateTime.UtcNow });
        }

        public async Task<TodoItem?> GetTodoItemByIdAsync(int id, int userId)
        {
            var sql = @"SELECT t.Id, t.Title, t.Description, t.IsCompleted, t.UserId, t.CreatedAt, t.UpdatedAt, t.DueDate
                        FROM TodoItems t
                        WHERE t.Id = @Id AND t.UserId = @UserId";

            return await _connection.QueryFirstOrDefaultAsync<TodoItem>(sql, new { Id = id, UserId = userId });
        }

        public async Task<TodoItem?> GetByIdWithUserAsync(int id)
        {
            var sql = @"SELECT t.Id, t.Title, t.Description, t.IsCompleted, t.UserId, t.CreatedAt, t.UpdatedAt, t.DueDate,
                               u.Id, u.Name, u.Email, u.CreatedAt, u.UpdatedAt
                        FROM TodoItems t
                        INNER JOIN Users u ON t.UserId = u.Id
                        WHERE t.Id = @Id";

            var todoItems = await _connection.QueryAsync<TodoItem, User, TodoItem>(
                sql,
                (todoItem, user) =>
                {
                    todoItem.User = user;
                    return todoItem;
                },
                new { Id = id },
                splitOn: "Id"
            );

            return todoItems.FirstOrDefault();
        }

        public async Task<bool> BelongsToUserAsync(int todoItemId, int userId)
        {
            var sql = "SELECT COUNT(*) FROM TodoItems WHERE Id = @TodoItemId AND UserId = @UserId";
            var count = await _connection.QuerySingleAsync<int>(sql, new { TodoItemId = todoItemId, UserId = userId });
            return count > 0;
        }

        public async Task<int> CreateTodoItemAsync(TodoItem todoItem)
        {
            var sql = @"INSERT INTO TodoItems (Title, Description, IsCompleted, UserId, CreatedAt, UpdatedAt, DueDate) 
                       VALUES (@Title, @Description, @IsCompleted, @UserId, @CreatedAt, @UpdatedAt, @DueDate);
                       SELECT LAST_INSERT_ID();";

            todoItem.CreatedAt = DateTime.UtcNow;
            todoItem.UpdatedAt = DateTime.UtcNow;
            return await _connection.QuerySingleAsync<int>(sql, todoItem);
        }

        public async Task<bool> UpdateTodoItemAsync(TodoItem todoItem)
        {
            var sql = @"UPDATE TodoItems 
                       SET Title = @Title, Description = @Description, IsCompleted = @IsCompleted, 
                           UpdatedAt = @UpdatedAt, DueDate = @DueDate
                       WHERE Id = @Id AND UserId = @UserId";

            todoItem.UpdatedAt = DateTime.UtcNow;
            var affectedRows = await _connection.ExecuteAsync(sql, todoItem);
            return affectedRows > 0;
        }

        public async Task<bool> DeleteTodoItemAsync(int id, int userId)
        {
            var sql = "DELETE FROM TodoItems WHERE Id = @Id AND UserId = @UserId";
            var affectedRows = await _connection.ExecuteAsync(sql, new { Id = id, UserId = userId });
            return affectedRows > 0;
        }

        public async Task<int> CountByUserIdAsync(int userId)
        {
            var sql = "SELECT COUNT(*) FROM TodoItems WHERE UserId = @UserId";
            return await _connection.QuerySingleAsync<int>(sql, new { UserId = userId });
        }
    }
}