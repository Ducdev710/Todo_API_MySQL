using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using TodoAPI_Dapper_MySQL.Models;
using TodoAPI_Dapper_MySQL.Exceptions; // Thêm dòng này để sử dụng ValidationException

namespace TodoAPI_Dapper_MySQL.Middleware
{
    public class ModelValidationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ModelValidationMiddleware> _logger;

        public ModelValidationMiddleware(RequestDelegate next, ILogger<ModelValidationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Request validation
                await ValidateRequest(context);
                
                // Request logging
                LogRequest(context);

                await _next(context);

                // Kiểm tra nếu response là validation error (400) từ ModelState
                if (context.Response.StatusCode == 400 && context.Items.ContainsKey("ModelValidationErrors"))
                {
                    context.Response.ContentType = "application/json";

                    var validationErrors = context.Items["ModelValidationErrors"] as Dictionary<string, string[]>;
                    
                    var errorResponse = ValidationErrorResponse.Create(
                        validationErrors ?? new Dictionary<string, string[]>(),
                        context.TraceIdentifier
                    );

                    var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });

                    await context.Response.WriteAsync(jsonResponse);
                }
            }
            finally
            {
                stopwatch.Stop();
                
                // Response logging
                LogResponse(context, stopwatch.ElapsedMilliseconds);
            }
        }

        private async Task ValidateRequest(HttpContext context)
        {
            // Validate content type for POST/PUT requests
            if (context.Request.Method == "POST" || context.Request.Method == "PUT")
            {
                ValidateContentType(context);
                await ValidateJsonFormat(context);
            }
        }

        private void ValidateContentType(HttpContext context)
        {
            var contentType = context.Request.ContentType;
            
            if (string.IsNullOrEmpty(contentType))
            {
                throw new ValidationException("Content-Type header is required");
            }

            if (!contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException("Invalid content type. Expected application/json");
            }
        }

        private async Task ValidateJsonFormat(HttpContext context)
        {
            if (context.Request.ContentLength == 0)
            {
                throw new ValidationException("Request body cannot be empty");
            }

            try
            {
                context.Request.EnableBuffering();
                
                var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
                context.Request.Body.Position = 0;

                if (!string.IsNullOrWhiteSpace(body))
                {
                    JsonDocument.Parse(body); // Validate JSON format
                }
            }
            catch (JsonException)
            {
                throw new ValidationException("Invalid JSON format");
            }
        }

        private void LogRequest(HttpContext context)
        {
            _logger.LogInformation(
                "Request: {Method} {Path} - TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier
            );
        }

        private void LogResponse(HttpContext context, long elapsedMs)
        {
            _logger.LogInformation(
                "Response: {Method} {Path} - Status: {StatusCode} - Duration: {Duration}ms - TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                elapsedMs,
                context.TraceIdentifier
            );
        }
    }
}