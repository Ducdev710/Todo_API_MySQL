using System.Text.RegularExpressions;

namespace TodoAPI_Dapper_MySQL.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<PasswordService> _logger;

        public PasswordService(IConfiguration configuration, ILogger<PasswordService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Hash password using BCrypt with configurable work factor
        /// </summary>
        public string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password cannot be null or empty", nameof(password));

            try
            {
                // Get work factor from configuration (default: 12)
                var workFactor = _configuration.GetValue<int>("PasswordSettings:BCryptWorkFactor", 12);
                
                // BCrypt automatically generates salt and handles everything
                var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password, workFactor);
                
                _logger.LogDebug("Password hashed successfully with work factor: {WorkFactor}", workFactor);
                return hashedPassword;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error hashing password");
                throw new InvalidOperationException("Failed to hash password", ex);
            }
        }

        /// <summary>
        /// Verify password against BCrypt hash
        /// </summary>
        public bool VerifyPassword(string password, string hash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hash))
                return false;

            try
            {
                var isValid = BCrypt.Net.BCrypt.Verify(password, hash);
                _logger.LogDebug("Password verification result: {IsValid}", isValid);
                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying password");
                return false;
            }
        }

        /// <summary>
        /// Check if password has expired
        /// </summary>
        public bool IsPasswordExpired(DateTime lastChanged, int maxDays = 90)
        {
            var maxDaysFromConfig = _configuration.GetValue<int>("PasswordSettings:PasswordExpirationDays", maxDays);
            var expirationDate = lastChanged.AddDays(maxDaysFromConfig);
            return DateTime.UtcNow > expirationDate;
        }

        /// <summary>
        /// Generate random salt (for legacy systems if needed)
        /// </summary>
        public string GenerateSalt()
        {
            return BCrypt.Net.BCrypt.GenerateSalt();
        }

        /// <summary>
        /// Check password strength
        /// </summary>
        public bool IsPasswordStrong(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                return false;

            // At least 8 characters, 1 uppercase, 1 lowercase, 1 digit, 1 special character
            var hasUpperCase = Regex.IsMatch(password, @"[A-Z]");
            var hasLowerCase = Regex.IsMatch(password, @"[a-z]");
            var hasDigit = Regex.IsMatch(password, @"\d");
            var hasSpecialChar = Regex.IsMatch(password, @"[!@#$%^&*(),.?""':;{}|<>]");

            return hasUpperCase && hasLowerCase && hasDigit && hasSpecialChar;
        }

        /// <summary>
        /// Generate secure random password
        /// </summary>
        public string GenerateRandomPassword(int length = 12)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}