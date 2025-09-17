using System.ComponentModel.DataAnnotations;

namespace TodoAPI_Dapper_MySQL.DTOs
{
    /// <summary>
    /// DTO để trả về thông tin TodoItem
    /// </summary>
    public class TodoItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO để tạo TodoItem mới
    /// </summary>
    public class CreateTodoItemDto
    {
        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự")]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }
    }

    /// <summary>
    /// DTO để cập nhật TodoItem
    /// </summary>
    public class UpdateTodoItemDto
    {
        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        [StringLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự")]
        public string? Description { get; set; }

        public bool IsCompleted { get; set; }
        public DateTime? DueDate { get; set; }
    }

    /// <summary>
    /// DTO cho thống kê TodoItem
    /// </summary>
    public class TodoItemStatsDto
    {
        public int TotalCount { get; set; }
        public int CompletedCount { get; set; }
        public int PendingCount { get; set; }
        public int OverdueCount { get; set; }
        public double CompletionRate { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}