namespace TodoAPI_Dapper_MySQL.Models
{
    /// <summary>
    /// Error Response for detailed error information
    /// </summary>
    public class ErrorResponse
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public string ErrorCode { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? Details { get; set; }
        public string? TraceId { get; set; }

        public static ErrorResponse Create(string message, string errorCode, int statusCode, string? traceId = null, string? details = null)
        {
            return new ErrorResponse
            {
                Message = message,
                ErrorCode = errorCode,
                StatusCode = statusCode,
                TraceId = traceId,
                Details = details,
                Timestamp = DateTime.UtcNow
            };
        }
    }

    /// <summary>
    /// Validation Error Response with detailed field errors
    /// </summary>
    public class ValidationErrorResponse : ErrorResponse
    {
        public Dictionary<string, string[]> Errors { get; set; } = new();

        public static ValidationErrorResponse Create(string message, Dictionary<string, string[]> errors, string? traceId = null)
        {
            return new ValidationErrorResponse
            {
                Message = message,
                ErrorCode = "VALIDATION_ERROR",
                StatusCode = 400,
                Errors = errors,
                TraceId = traceId,
                Timestamp = DateTime.UtcNow
            };
        }

        public static ValidationErrorResponse Create(Dictionary<string, string[]> errors, string? traceId = null)
        {
            return Create("Dữ liệu đầu vào không hợp lệ", errors, traceId);
        }
    }
}