using Microsoft.AspNetCore.Mvc;
using TodoAPI_Dapper_MySQL.DTOs;
using TodoAPI_Dapper_MySQL.Models;
using TodoAPI_Dapper_MySQL.Repositories;

namespace TodoAPI_Dapper_MySQL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<UserDto>>>> GetUsers()
        {
            var users = await _userRepository.GetAllUsersAsync();
            var userDtos = users.Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt
            });

            return Ok(ApiResponse<IEnumerable<UserDto>>.CreateSuccess(
                userDtos,
                "Lấy danh sách người dùng thành công"
            ));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                var errorResponse = ErrorResponse.Create(
                    $"Không tìm thấy người dùng với ID {id}",
                    "USER_NOT_FOUND",
                    404,
                    HttpContext.TraceIdentifier
                );
                return NotFound(errorResponse);
            }

            var userDto = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };

            return Ok(ApiResponse<UserDto>.CreateSuccess(
                userDto,
                "Lấy thông tin người dùng thành công"
            ));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser(User user)
        {
            var userId = await _userRepository.CreateUserAsync(user);
            user.Id = userId;

            var userDto = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };

            var apiResponse = ApiResponse<UserDto>.CreateSuccess(
                userDto,
                "Tạo người dùng thành công"
            );

            return CreatedAtAction(nameof(GetUser), new { id = userId }, apiResponse);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse>> UpdateUser(int id, User user)
        {
            if (id != user.Id)
            {
                var errorResponse = ErrorResponse.Create(
                    "ID trong URL và body không khớp",
                    "ID_MISMATCH",
                    400,
                    HttpContext.TraceIdentifier
                );
                return BadRequest(errorResponse);
            }

            var success = await _userRepository.UpdateUserAsync(user);
            if (!success)
            {
                return NotFound(ApiResponse.CreateError($"Không tìm thấy người dùng với ID {id}"));
            }

            return Ok(ApiResponse.CreateSuccess(null, "Cập nhật người dùng thành công"));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse>> DeleteUser(int id)
        {
            var success = await _userRepository.DeleteUserAsync(id);
            if (!success)
            {
                return NotFound(ApiResponse.CreateError($"Không tìm thấy người dùng với ID {id}"));
            }

            return Ok(ApiResponse.CreateSuccess(null, "Xóa người dùng thành công"));
        }
    }
}