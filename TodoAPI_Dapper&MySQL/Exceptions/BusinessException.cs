namespace TodoAPI_Dapper_MySQL.Exceptions
{
    // 400 - Bad Request
    public class BadRequestException : BaseException
    {
        public BadRequestException(string message) : base(message, 400, "BAD_REQUEST")
        {
        }
    }

    public class BusinessException : BaseException
    {
        public BusinessException(string message) : base(message, 400, "BUSINESS_ERROR")
        {
        }
    }

    public class EmailAlreadyExistsException : BaseException
    {
        public EmailAlreadyExistsException(string email) : base($"Email '{email}' đã được sử dụng", 400, "EMAIL_ALREADY_EXISTS")
        {
        }
    }

    public class InvalidCredentialsException : BaseException
    {
        public InvalidCredentialsException(string? message = null) : base(message ?? "Email hoặc mật khẩu không đúng", 400, "INVALID_CREDENTIALS")
        {
        }
    }

    public class ValidationException : BaseException
    {
        public ValidationException(string message) : base(message, 400, "VALIDATION_ERROR")
        {
        }
    }

    // 401 - Unauthorized
    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException(string message = "Unauthorized") : base(message, 401, "UNAUTHORIZED")
        {
        }
    }

    public class InvalidTokenException : BaseException
    {
        public InvalidTokenException() : base("Token không hợp lệ hoặc đã hết hạn", 401, "INVALID_TOKEN")
        {
        }
    }

    // 403 - Forbidden
    public class ForbiddenException : BaseException
    {
        public ForbiddenException(string message = "Bạn không có quyền truy cập tài nguyên này") : base(message, 403, "FORBIDDEN")
        {
        }
    }

    // 404 - Not Found
    public class NotFoundException : BaseException
    {
        public NotFoundException(string message) : base(message, 404, "NOT_FOUND")
        {
        }
    }

    public class UserNotFoundException : BaseException
    {
        public UserNotFoundException(int userId) : base($"Không tìm thấy user với ID {userId}", 404, "USER_NOT_FOUND")
        {
        }
    }

    public class TodoItemNotFoundException : BaseException
    {
        public TodoItemNotFoundException(int todoItemId) : base($"Không tìm thấy todo item với ID {todoItemId}", 404, "TODO_ITEM_NOT_FOUND")
        {
        }
    }

    // 409 - Conflict
    public class ConflictException : BaseException
    {
        public ConflictException(string message) : base(message, 409, "CONFLICT")
        {
        }
    }

    public class PasswordChangeException : BaseException
    {
        public PasswordChangeException(string message) : base(message, 400, "PASSWORD_CHANGE_ERROR")
        {
        }

        public static PasswordChangeException SamePassword()
            => new("Mật khẩu mới phải khác mật khẩu hiện tại");

        public static PasswordChangeException WeakNewPassword()
            => new("Mật khẩu mới không đủ mạnh");
    }
}