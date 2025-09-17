using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TodoAPI_Dapper_MySQL.Exceptions;

namespace TodoAPI_Dapper_MySQL.Extensions
{
    public static class ControllerExtensions
    {
        public static int? GetUserId(this ControllerBase controller)
        {
            var userIdClaim = controller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return null;
            }
            return userId;
        }

        public static int GetUserIdOrThrow(this ControllerBase controller)
        {
            var userId = controller.GetUserId();
            if (!userId.HasValue)
            {
                throw new InvalidTokenException();
            }
            return userId.Value;
        }
    }
}