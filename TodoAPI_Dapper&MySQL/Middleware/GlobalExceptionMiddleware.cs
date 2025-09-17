using System.Net;
using System.Text.Json;
using TodoAPI_Dapper_MySQL.Exceptions;
using TodoAPI_Dapper_MySQL.Models;

namespace TodoAPI_Dapper_MySQL.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var traceId = context.TraceIdentifier;
            
            // Log exception với level phù hợp
            LogException(exception, traceId);

            var response = CreateErrorResponse(exception, traceId);
            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = response.StatusCode;

            await context.Response.WriteAsync(jsonResponse);
        }

        private void LogException(Exception exception, string traceId)
        {
            switch (exception)
            {
                case ValidationException:
                case BusinessException:
                case BadRequestException:
                    _logger.LogWarning(exception, "Business/Validation error occurred. TraceId: {TraceId}", traceId);
                    break;
                case UnauthorizedException:
                case InvalidTokenException:
                    _logger.LogWarning(exception, "Unauthorized access attempt. TraceId: {TraceId}", traceId);
                    break;
                case NotFoundException:
                case UserNotFoundException:
                case TodoItemNotFoundException:
                    _logger.LogInformation(exception, "Resource not found. TraceId: {TraceId}", traceId);
                    break;
                case ForbiddenException:
                    _logger.LogWarning(exception, "Forbidden access attempt. TraceId: {TraceId}", traceId);
                    break;
                case ConflictException:
                case EmailAlreadyExistsException:
                    _logger.LogWarning(exception, "Conflict error occurred. TraceId: {TraceId}", traceId);
                    break;
                default:
                    _logger.LogError(exception, "Unhandled exception occurred. TraceId: {TraceId}", traceId);
                    break;
            }
        }

        private ErrorResponse CreateErrorResponse(Exception exception, string traceId)
        {
            var (message, errorCode, statusCode) = exception switch
            {
                BaseException baseEx => (baseEx.Message, baseEx.ErrorCode, baseEx.StatusCode),
                UnauthorizedAccessException => ("Không có quyền truy cập", "UNAUTHORIZED", (int)HttpStatusCode.Unauthorized),
                KeyNotFoundException => ("Không tìm thấy tài nguyên", "NOT_FOUND", (int)HttpStatusCode.NotFound),
                ArgumentException argEx => (argEx.Message, "INVALID_ARGUMENT", (int)HttpStatusCode.BadRequest),
                TimeoutException => ("Yêu cầu đã hết thời gian chờ", "TIMEOUT", (int)HttpStatusCode.RequestTimeout),
                _ => ("Đã xảy ra lỗi trong hệ thống", "INTERNAL_SERVER_ERROR", (int)HttpStatusCode.InternalServerError)
            };

            var details = _environment.IsDevelopment() ? exception.ToString() : null;

            return ErrorResponse.Create(message, errorCode, statusCode, traceId, details);
        }
    }
}