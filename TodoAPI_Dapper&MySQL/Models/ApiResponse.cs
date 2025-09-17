namespace TodoAPI_Dapper_MySQL.Models
{
    /// <summary>
    /// Generic API Response wrapper
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? TraceId { get; set; }

        public static ApiResponse<T> CreateSuccess(T data, string message = "Success")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                Timestamp = DateTime.UtcNow
            };
        }

        public static ApiResponse<T> CreateSuccess(string message = "Success")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = default,
                Timestamp = DateTime.UtcNow
            };
        }

        public static ApiResponse<T> CreateError(string message, string? traceId = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                Data = default,
                Timestamp = DateTime.UtcNow,
                TraceId = traceId
            };
        }
    }

    /// <summary>
    /// Non-generic API Response
    /// </summary>
    public class ApiResponse
    {
        public bool Success { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? TraceId { get; set; }

        public static ApiResponse CreateSuccess(object? data = null, string message = "Success")
        {
            return new ApiResponse
            {
                Success = true,
                Message = message,
                Data = data,
                Timestamp = DateTime.UtcNow
            };
        }

        public static ApiResponse CreateError(string message, string? traceId = null)
        {
            return new ApiResponse
            {
                Success = false,
                Message = message,
                Data = null,
                Timestamp = DateTime.UtcNow,
                TraceId = traceId
            };
        }
    }
}