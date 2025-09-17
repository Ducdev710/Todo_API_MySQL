using TodoAPI_Dapper_MySQL.Models;

namespace TodoAPI_Dapper_MySQL.Repositories
{
    public interface ITodoItemRepository
    {
        Task<IEnumerable<TodoItem>> GetTodoItemsByUserIdAsync(int userId);
        Task<IEnumerable<TodoItem>> GetCompletedByUserIdAsync(int userId);
        Task<IEnumerable<TodoItem>> GetPendingByUserIdAsync(int userId);
        Task<IEnumerable<TodoItem>> GetOverdueByUserIdAsync(int userId);
        Task<TodoItem?> GetTodoItemByIdAsync(int id, int userId);
        Task<TodoItem?> GetByIdWithUserAsync(int id);
        Task<IEnumerable<TodoItem>> GetByUserIdWithUserAsync(int userId);
        Task<bool> BelongsToUserAsync(int todoItemId, int userId);
        Task<int> CreateTodoItemAsync(TodoItem todoItem);
        Task<bool> UpdateTodoItemAsync(TodoItem todoItem);
        Task<bool> DeleteTodoItemAsync(int id, int userId);
        Task<int> CountByUserIdAsync(int userId);
    }
}