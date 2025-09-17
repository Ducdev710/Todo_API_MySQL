using TodoAPI_Dapper_MySQL.Models;
using Microsoft.AspNetCore.Mvc;

namespace TodoAPI_Dapper_MySQL.Extensions
{
    public static class ErrorResponseExtensions
    {
        public static ActionResult ToActionResult(this ErrorResponse errorResponse)
        {
            return new ObjectResult(errorResponse)
            {
                StatusCode = errorResponse.StatusCode
            };
        }

        public static ErrorResponse WithTraceId(this ErrorResponse errorResponse, string traceId)
        {
            errorResponse.TraceId = traceId;
            return errorResponse;
        }

        public static ErrorResponse WithDetails(this ErrorResponse errorResponse, string details)
        {
            errorResponse.Details = details;
            return errorResponse;
        }
    }
}