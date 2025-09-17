using TodoAPI_Dapper_MySQL.Models;

namespace TodoAPI_Dapper_MySQL.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        int? ValidateToken(string token);
    }
}