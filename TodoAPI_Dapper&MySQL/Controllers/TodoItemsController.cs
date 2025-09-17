using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TodoAPI_Dapper_MySQL.DTOs;
using TodoAPI_Dapper_MySQL.Exceptions;
using TodoAPI_Dapper_MySQL.Extensions;
using TodoAPI_Dapper_MySQL.Models;
using TodoAPI_Dapper_MySQL.Repositories;

namespace TodoAPI_Dapper_MySQL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Tất cả endpoints đều yêu cầu authentication
    public class TodoItemsController : ControllerBase
    {
        private readonly ITodoItemRepository _todoItemRepository;
        private readonly ILogger<TodoItemsController> _logger;

        public TodoItemsController(ITodoItemRepository todoItemRepository, ILogger<TodoItemsController> logger)
        {
            _todoItemRepository = todoItemRepository;
            _logger = logger;
        }

        /// <summary>
        /// Lấy tất cả todo items của user hiện tại
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<TodoItemDto>>>> GetTodoItems()
        {
            try
            {
                var currentUserId = this.GetUserIdOrThrow();

                var todoItems = await _todoItemRepository.GetByUserIdWithUserAsync(currentUserId);

                var todoItemDtos = todoItems.Select(t => new TodoItemDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    IsCompleted = t.IsCompleted,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    DueDate = t.DueDate,
                    UserId = t.UserId,
                    UserName = t.User?.Name ?? ""
                });

                return Ok(ApiResponse<IEnumerable<TodoItemDto>>.CreateSuccess(
                    todoItemDtos,
                    "Lấy danh sách todo thành công"
                ));
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting todo items");
                throw new BusinessException("Lỗi khi lấy danh sách todo");
            }
        }

        /// <summary>
        /// Lấy todo items đã hoàn thành của user hiện tại
        /// </summary>
        [HttpGet("completed")]
        public async Task<ActionResult<ApiResponse<IEnumerable<TodoItemDto>>>> GetCompletedTodoItems()
        {
            try
            {
                var currentUserId = this.GetUserIdOrThrow();

                var todoItems = await _todoItemRepository.GetCompletedByUserIdAsync(currentUserId);

                var todoItemDtos = todoItems.Select(t => new TodoItemDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    IsCompleted = t.IsCompleted,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    DueDate = t.DueDate,
                    UserId = t.UserId,
                    UserName = ""
                });

                return Ok(ApiResponse<IEnumerable<TodoItemDto>>.CreateSuccess(
                    todoItemDtos,
                    "Lấy danh sách todo đã hoàn thành thành công"
                ));
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting completed todo items");
                throw new BusinessException("Lỗi khi lấy danh sách todo đã hoàn thành");
            }
        }

        /// <summary>
        /// Lấy todo items chưa hoàn thành của user hiện tại
        /// </summary>
        [HttpGet("pending")]
        public async Task<ActionResult<ApiResponse<IEnumerable<TodoItemDto>>>> GetPendingTodoItems()
        {
            try
            {
                var currentUserId = this.GetUserIdOrThrow();

                var todoItems = await _todoItemRepository.GetPendingByUserIdAsync(currentUserId);

                var todoItemDtos = todoItems.Select(t => new TodoItemDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    IsCompleted = t.IsCompleted,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    DueDate = t.DueDate,
                    UserId = t.UserId,
                    UserName = ""
                });

                return Ok(ApiResponse<IEnumerable<TodoItemDto>>.CreateSuccess(
                    todoItemDtos,
                    "Lấy danh sách todo chưa hoàn thành thành công"
                ));
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending todo items");
                throw new BusinessException("Lỗi khi lấy danh sách todo chưa hoàn thành");
            }
        }

        /// <summary>
        /// Lấy todo items quá hạn của user hiện tại
        /// </summary>
        [HttpGet("overdue")]
        public async Task<ActionResult<ApiResponse<IEnumerable<TodoItemDto>>>> GetOverdueTodoItems()
        {
            try
            {
                var currentUserId = this.GetUserIdOrThrow();

                var todoItems = await _todoItemRepository.GetOverdueByUserIdAsync(currentUserId);

                var todoItemDtos = todoItems.Select(t => new TodoItemDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    IsCompleted = t.IsCompleted,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt,
                    DueDate = t.DueDate,
                    UserId = t.UserId,
                    UserName = ""
                });

                return Ok(ApiResponse<IEnumerable<TodoItemDto>>.CreateSuccess(
                    todoItemDtos,
                    "Lấy danh sách todo quá hạn thành công"
                ));
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting overdue todo items");
                throw new BusinessException("Lỗi khi lấy danh sách todo quá hạn");
            }
        }

        /// <summary>
        /// Lấy todo item theo ID (chỉ owner)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<TodoItemDto>>> GetTodoItem(int id)
        {
            try
            {
                var currentUserId = this.GetUserIdOrThrow();

                // Kiểm tra ownership
                if (!await _todoItemRepository.BelongsToUserAsync(id, currentUserId))
                {
                    throw new TodoItemNotFoundException(id);
                }

                var todoItem = await _todoItemRepository.GetByIdWithUserAsync(id);

                if (todoItem == null)
                {
                    throw new TodoItemNotFoundException(id);
                }

                var todoItemDto = new TodoItemDto
                {
                    Id = todoItem.Id,
                    Title = todoItem.Title,
                    Description = todoItem.Description,
                    IsCompleted = todoItem.IsCompleted,
                    CreatedAt = todoItem.CreatedAt,
                    UpdatedAt = todoItem.UpdatedAt,
                    DueDate = todoItem.DueDate,
                    UserId = todoItem.UserId,
                    UserName = todoItem.User?.Name ?? ""
                };

                return Ok(ApiResponse<TodoItemDto>.CreateSuccess(
                    todoItemDto,
                    "Lấy thông tin todo thành công"
                ));
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting todo item {TodoId}", id);
                throw new BusinessException("Lỗi khi lấy thông tin todo");
            }
        }

        /// <summary>
        /// Tạo todo item mới cho user hiện tại
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<TodoItemDto>>> CreateTodoItem(CreateTodoItemDto createTodoItemDto)
        {
            try
            {
                // Validate ModelState
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
                        );

                    HttpContext.Items["ModelValidationErrors"] = errors;
                    return BadRequest();
                }

                var currentUserId = this.GetUserIdOrThrow();

                var todoItem = new TodoItem
                {
                    Title = createTodoItemDto.Title,
                    Description = createTodoItemDto.Description,
                    DueDate = createTodoItemDto.DueDate,
                    UserId = currentUserId
                };

                var todoItemId = await _todoItemRepository.CreateTodoItemAsync(todoItem);
                todoItem.Id = todoItemId;

                // Load user để trả về đầy đủ thông tin
                var createdTodoItem = await _todoItemRepository.GetByIdWithUserAsync(todoItem.Id);

                var todoItemDto = new TodoItemDto
                {
                    Id = createdTodoItem!.Id,
                    Title = createdTodoItem.Title,
                    Description = createdTodoItem.Description,
                    IsCompleted = createdTodoItem.IsCompleted,
                    CreatedAt = createdTodoItem.CreatedAt,
                    UpdatedAt = createdTodoItem.UpdatedAt,
                    DueDate = createdTodoItem.DueDate,
                    UserId = createdTodoItem.UserId,
                    UserName = createdTodoItem.User?.Name ?? ""
                };

                var apiResponse = ApiResponse<TodoItemDto>.CreateSuccess(
                    todoItemDto,
                    "Tạo todo thành công"
                );

                return CreatedAtAction(nameof(GetTodoItem), new { id = todoItem.Id }, apiResponse);
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating todo item");
                throw new BusinessException("Lỗi khi tạo todo");
            }
        }

        /// <summary>
        /// Cập nhật todo item (chỉ owner)
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse>> UpdateTodoItem(int id, UpdateTodoItemDto updateTodoItemDto)
        {
            try
            {
                // Validate ModelState
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
                        );

                    HttpContext.Items["ModelValidationErrors"] = errors;
                    return BadRequest();
                }

                var currentUserId = this.GetUserIdOrThrow();

                // Kiểm tra ownership
                if (!await _todoItemRepository.BelongsToUserAsync(id, currentUserId))
                {
                    throw new TodoItemNotFoundException(id);
                }

                var todoItem = await _todoItemRepository.GetTodoItemByIdAsync(id, currentUserId);
                if (todoItem == null)
                {
                    throw new TodoItemNotFoundException(id);
                }

                todoItem.Title = updateTodoItemDto.Title;
                todoItem.Description = updateTodoItemDto.Description;
                todoItem.IsCompleted = updateTodoItemDto.IsCompleted;
                todoItem.DueDate = updateTodoItemDto.DueDate;

                var success = await _todoItemRepository.UpdateTodoItemAsync(todoItem);
                if (!success)
                {
                    throw new BusinessException("Không thể cập nhật todo");
                }

                return Ok(ApiResponse.CreateSuccess(null, "Cập nhật todo thành công"));
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating todo item {TodoId}", id);
                throw new BusinessException("Lỗi khi cập nhật todo");
            }
        }

        /// <summary>
        /// Toggle trạng thái completed của todo item (chỉ owner)
        /// </summary>
        [HttpPatch("{id}/toggle")]
        public async Task<ActionResult<ApiResponse>> ToggleTodoItem(int id)
        {
            try
            {
                var currentUserId = this.GetUserIdOrThrow();

                // Kiểm tra ownership
                if (!await _todoItemRepository.BelongsToUserAsync(id, currentUserId))
                {
                    throw new TodoItemNotFoundException(id);
                }

                var todoItem = await _todoItemRepository.GetTodoItemByIdAsync(id, currentUserId);
                if (todoItem == null)
                {
                    throw new TodoItemNotFoundException(id);
                }

                var wasCompleted = todoItem.IsCompleted;
                todoItem.IsCompleted = !todoItem.IsCompleted;

                var success = await _todoItemRepository.UpdateTodoItemAsync(todoItem);
                if (!success)
                {
                    throw new BusinessException("Không thể cập nhật trạng thái todo");
                }

                var message = todoItem.IsCompleted 
                    ? "Đánh dấu todo đã hoàn thành" 
                    : "Đánh dấu todo chưa hoàn thành";

                return Ok(ApiResponse.CreateSuccess(new { IsCompleted = todoItem.IsCompleted }, message));
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling todo item {TodoId}", id);
                throw new BusinessException("Lỗi khi cập nhật trạng thái todo");
            }
        }

        /// <summary>
        /// Xóa todo item (chỉ owner)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteTodoItem(int id)
        {
            try
            {
                var currentUserId = this.GetUserIdOrThrow();

                // Kiểm tra ownership
                if (!await _todoItemRepository.BelongsToUserAsync(id, currentUserId))
                {
                    throw new TodoItemNotFoundException(id);
                }

                var success = await _todoItemRepository.DeleteTodoItemAsync(id, currentUserId);
                if (!success)
                {
                    throw new TodoItemNotFoundException(id);
                }

                return Ok(ApiResponse.CreateSuccess(null, "Xóa todo thành công"));
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting todo item {TodoId}", id);
                throw new BusinessException("Lỗi khi xóa todo");
            }
        }

        /// <summary>
        /// Lấy thống kê todo items của user hiện tại
        /// </summary>
        [HttpGet("stats")]
        public async Task<ActionResult<ApiResponse<object>>> GetTodoItemsStats()
        {
            try
            {
                var currentUserId = this.GetUserIdOrThrow();

                var totalCount = await _todoItemRepository.CountByUserIdAsync(currentUserId);
                var completedItems = await _todoItemRepository.GetCompletedByUserIdAsync(currentUserId);
                var pendingItems = await _todoItemRepository.GetPendingByUserIdAsync(currentUserId);
                var overdueItems = await _todoItemRepository.GetOverdueByUserIdAsync(currentUserId);

                var stats = new
                {
                    TotalCount = totalCount,
                    CompletedCount = completedItems.Count(),
                    PendingCount = pendingItems.Count(),
                    OverdueCount = overdueItems.Count(),
                    CompletionRate = totalCount > 0 ? Math.Round((double)completedItems.Count() / totalCount * 100, 2) : 0
                };

                return Ok(ApiResponse<object>.CreateSuccess(
                    stats,
                    "Lấy thống kê todo thành công"
                ));
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting todo items stats");
                throw new BusinessException("Lỗi khi lấy thống kê todo");
            }
        }
    }
}