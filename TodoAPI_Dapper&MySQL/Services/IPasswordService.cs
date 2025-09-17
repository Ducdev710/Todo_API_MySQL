namespace TodoAPI_Dapper_MySQL.Services
{
    public interface IPasswordService
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
        bool IsPasswordExpired(DateTime lastChanged, int maxDays = 90);
        string GenerateSalt();
        bool IsPasswordStrong(string password);
        string GenerateRandomPassword(int length = 12);
    }
}