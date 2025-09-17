using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TodoAPI_Dapper_MySQL.DTOs;
using TodoAPI_Dapper_MySQL.Exceptions;
using TodoAPI_Dapper_MySQL.Models;
using TodoAPI_Dapper_MySQL.Repositories;
using TodoAPI_Dapper_MySQL.Services;

namespace TodoAPI_Dapper_MySQL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthController> _logger;
        private readonly IPasswordService _passwordService;

        public AuthController(
            IUserRepository userRepository,
            IJwtService jwtService,
            IPasswordService passwordService,
            ILogger<AuthController> logger)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _passwordService = passwordService; // FIX: Assign the password service
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> Register(RegisterRequest request)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(request.Email))
                    throw new ValidationException("Email không được để trống");

                if (string.IsNullOrWhiteSpace(request.Password))
                    throw new ValidationException("Mật khẩu không được để trống");

                if (request.Password.Length < 6)
                    throw new ValidationException("Mật khẩu phải có ít nhất 6 ký tự");

                if (string.IsNullOrWhiteSpace(request.Name))
                    throw new ValidationException("Tên không được để trống");

                // Check password strength - USING PasswordService
                if (!_passwordService.IsPasswordStrong(request.Password))
                {
                    throw new ValidationException("Mật khẩu phải có ít nhất 8 ký tự, bao gồm chữ hoa, chữ thường, số và ký tự đặc biệt");
                }

                // Kiểm tra email đã tồn tại
                var existingUser = await _userRepository.GetUserByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    throw new EmailAlreadyExistsException(request.Email);
                }

                // Tạo user mới - USING PasswordService
                var user = new User
                {
                    Name = request.Name,
                    Email = request.Email,
                    PasswordHash = _passwordService.HashPassword(request.Password) // Changed from BCrypt to PasswordService
                };

                var userId = await _userRepository.CreateUserAsync(user);
                user.Id = userId;

                // Tạo token
                var token = _jwtService.GenerateToken(user);

                _logger.LogInformation("User registered successfully with ID: {UserId}", userId);

                var loginResponse = new LoginResponse
                {
                    Token = token,
                    User = new UserDto
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt
                    },
                    Expires = DateTime.UtcNow.AddDays(7)
                };

                return Ok(ApiResponse<LoginResponse>.CreateSuccess(
                    loginResponse,
                    "Đăng ký tài khoản thành công"
                ));
            }
            catch (BaseException)
            {
                throw; // Re-throw BaseException to be handled by middleware
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user registration");
                throw new BusinessException("Lỗi khi tạo tài khoản");
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(LoginRequest request)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(request.Email))
                    throw new ValidationException("Email không được để trống");

                if (string.IsNullOrWhiteSpace(request.Password))
                    throw new ValidationException("Mật khẩu không được để trống");

                var user = await _userRepository.GetUserByEmailAsync(request.Email);
                if (user == null || !_passwordService.VerifyPassword(request.Password, user.PasswordHash)) // Changed from BCrypt to PasswordService
                {
                    throw new InvalidCredentialsException();
                }

                var token = _jwtService.GenerateToken(user);

                _logger.LogInformation("User logged in successfully: {UserId}", user.Id);

                var loginResponse = new LoginResponse
                {
                    Token = token,
                    User = new UserDto
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt
                    },
                    Expires = DateTime.UtcNow.AddDays(7)
                };

                return Ok(ApiResponse<LoginResponse>.CreateSuccess(
                    loginResponse,
                    "Đăng nhập thành công"
                ));
            }
            catch (BaseException)
            {
                throw; // Re-throw BaseException to be handled by middleware
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during user login");
                throw new BusinessException("Lỗi khi đăng nhập");
            }
        }

        /// <summary>
        /// Test endpoint để kiểm tra authentication
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<UserDto>>> GetCurrentUser()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    throw new InvalidTokenException();
                }

                var user = await _userRepository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    throw new UserNotFoundException(userId);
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
            catch (BaseException)
            {
                throw; // Re-throw BaseException to be handled by middleware
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current user");
                throw new BusinessException("Lỗi khi lấy thông tin người dùng");
            }
        }

        /// <summary>
        /// Endpoint để refresh token (nếu cần)
        /// </summary>
        [HttpPost("refresh")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    throw new InvalidTokenException();
                }

                var user = await _userRepository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    throw new UserNotFoundException(userId);
                }

                var newToken = _jwtService.GenerateToken(user);

                _logger.LogInformation("Token refreshed for user: {UserId}", userId);

                var loginResponse = new LoginResponse
                {
                    Token = newToken,
                    User = new UserDto
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt
                    },
                    Expires = DateTime.UtcNow.AddDays(7)
                };

                return Ok(ApiResponse<LoginResponse>.CreateSuccess(
                    loginResponse,
                    "Làm mới token thành công"
                ));
            }
            catch (BaseException)
            {
                throw; // Re-throw BaseException to be handled by middleware
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing token");
                throw new BusinessException("Lỗi khi làm mới token");
            }
        }

        /// <summary>
        /// Endpoint để thay đổi mật khẩu
        /// </summary>
        [HttpPost("change-password")]
        [Authorize]
        public async Task<ActionResult<ApiResponse<ChangePasswordResponse>>> ChangePassword(ChangePasswordRequest request)
        {
            try
            {
                // Lấy thông tin user hiện tại từ token
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    throw new InvalidTokenException();
                }

                _logger.LogInformation("Starting password change for user: {UserId}", userId);

                // Lấy thông tin user từ database
                var user = await _userRepository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    throw new UserNotFoundException(userId);
                }

                _logger.LogInformation("User found: {UserId}, Current password hash length: {HashLength}",
                    userId, user.PasswordHash?.Length ?? 0);

                // Kiểm tra user có password hash không
                if (string.IsNullOrEmpty(user.PasswordHash))
                {
                    throw new BusinessException("User chưa có mật khẩu được thiết lập");
                }

                // Kiểm tra mật khẩu hiện tại - USING PasswordService
                if (!_passwordService.VerifyPassword(request.CurrentPassword, user.PasswordHash))
                {
                    throw new InvalidCredentialsException("Mật khẩu hiện tại không đúng");
                }

                // Check password strength - USING PasswordService
                if (!_passwordService.IsPasswordStrong(request.NewPassword))
                {
                    throw new ValidationException("Mật khẩu mới phải có ít nhất 8 ký tự, bao gồm chữ hoa, chữ thường, số và ký tự đặc biệt");
                }

                // Kiểm tra mật khẩu mới không giống mật khẩu cũ - USING PasswordService
                if (_passwordService.VerifyPassword(request.NewPassword, user.PasswordHash))
                {
                    throw new ValidationException("Mật khẩu mới phải khác mật khẩu hiện tại");
                }

                // Hash mật khẩu mới - USING PasswordService
                var newPasswordHash = _passwordService.HashPassword(request.NewPassword);
                _logger.LogInformation("Generated new password hash for user: {UserId}, New hash length: {HashLength}",
                    userId, newPasswordHash.Length);

                // Cập nhật mật khẩu trong database
                var success = await _userRepository.UpdateUserPasswordAsync(userId, newPasswordHash);
                _logger.LogInformation("Update password result: {Success} for user: {UserId}", success, userId);

                if (!success)
                {
                    throw new BusinessException("Không thể cập nhật mật khẩu");
                }

                // Verify bằng cách lấy lại user sau khi update
                var updatedUser = await _userRepository.GetUserByIdAsync(userId);
                var isPasswordUpdated = updatedUser?.PasswordHash == newPasswordHash;
                _logger.LogInformation("Password verification: Updated user hash length: {HashLength}, Matches new hash: {IsMatch}",
                    updatedUser?.PasswordHash?.Length ?? 0, isPasswordUpdated);

                _logger.LogInformation("Password changed successfully for user: {UserId}", userId);

                var changePasswordResponse = new ChangePasswordResponse
                {
                    Message = "Đổi mật khẩu thành công",
                    ChangedAt = DateTime.UtcNow
                };

                return Ok(ApiResponse<ChangePasswordResponse>.CreateSuccess(
                    changePasswordResponse,
                    "Đổi mật khẩu thành công"
                ));
            }
            catch (BaseException)
            {
                throw; // Re-throw BaseException to be handled by middleware
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for user");
                throw new BusinessException("Lỗi khi đổi mật khẩu");
            }
        }

        /// <summary>
        /// Debug endpoint để kiểm tra user password hash - chỉ cho Development
        /// </summary>
        [HttpGet("debug/password-info")]
        [Authorize]
        public async Task<ActionResult> DebugPasswordInfo()
        {
            var environment = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
            if (!environment.IsDevelopment())
            {
                var errorResponse = ErrorResponse.Create(
                    "Endpoint chỉ khả dụng trong Development mode",
                    "NOT_AVAILABLE_IN_PRODUCTION",
                    404,
                    HttpContext.TraceIdentifier
                );
                return NotFound(errorResponse);
            }

            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    var errorResponse = ErrorResponse.Create(
                        "Token không hợp lệ",
                        "INVALID_TOKEN",
                        400,
                        HttpContext.TraceIdentifier
                    );
                    return BadRequest(errorResponse);
                }

                var user = await _userRepository.GetUserByIdAsync(userId);
                if (user == null)
                {
                    var errorResponse = ErrorResponse.Create(
                        $"Không tìm thấy user {userId}",
                        "USER_NOT_FOUND",
                        404,
                        HttpContext.TraceIdentifier
                    );
                    return NotFound(errorResponse);
                }

                var debugInfo = new
                {
                    UserId = user.Id,
                    HasPasswordHash = !string.IsNullOrEmpty(user.PasswordHash),
                    PasswordHashLength = user.PasswordHash?.Length ?? 0,
                    PasswordHashStart = user.PasswordHash?.Substring(0, Math.Min(10, user.PasswordHash?.Length ?? 0)) ?? "null",
                    UpdatedAt = user.UpdatedAt,
                    Timestamp = DateTime.UtcNow,
                    // Additional debug info for PasswordService
                    PasswordServiceType = _passwordService.GetType().Name,
                    IsPasswordStrong = !string.IsNullOrEmpty(user.PasswordHash) && _passwordService.IsPasswordStrong("TestPassword123!")
                };

                return Ok(ApiResponse.CreateSuccess(debugInfo, "Debug info retrieved successfully"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in debug password info endpoint");
                var errorResponse = ErrorResponse.Create(
                    $"Lỗi: {ex.Message}",
                    "DEBUG_ERROR",
                    500,
                    HttpContext.TraceIdentifier
                );
                return StatusCode(500, errorResponse);
            }
        }

        /// <summary>
        /// Generate a new random password (for admin use or password reset)
        /// </summary>
        [HttpPost("generate-password")]
        [Authorize] // You might want to restrict this to admin users only
        public ActionResult<ApiResponse<object>> GenerateRandomPassword([FromQuery] int length = 12)
        {
            try
            {
                if (length < 8 || length > 50)
                {
                    throw new ValidationException("Độ dài mật khẩu phải từ 8 đến 50 ký tự");
                }

                var randomPassword = _passwordService.GenerateRandomPassword(length);
                var isStrong = _passwordService.IsPasswordStrong(randomPassword);

                var result = new
                {
                    Password = randomPassword,
                    Length = randomPassword.Length,
                    IsStrong = isStrong,
                    GeneratedAt = DateTime.UtcNow
                };

                return Ok(ApiResponse<object>.CreateSuccess(
                    result,
                    "Tạo mật khẩu ngẫu nhiên thành công"
                ));
            }
            catch (BaseException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating random password");
                throw new BusinessException("Lỗi khi tạo mật khẩu ngẫu nhiên");
            }
        }
    }
}