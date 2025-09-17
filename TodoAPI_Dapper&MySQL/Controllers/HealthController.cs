using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Diagnostics;
using TodoAPI_Dapper_MySQL.Exceptions;
using TodoAPI_Dapper_MySQL.Repositories;
using TodoAPI_Dapper_MySQL.Models;

namespace TodoAPI_Dapper_MySQL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly IDbConnection _connection;
        private readonly IUserRepository _userRepository;
        private readonly ITodoItemRepository _todoItemRepository;
        private readonly ILogger<HealthController> _logger;
        private readonly IWebHostEnvironment _environment;

        public HealthController(
            IDbConnection connection,
            IUserRepository userRepository,
            ITodoItemRepository todoItemRepository,
            ILogger<HealthController> logger,
            IWebHostEnvironment environment)
        {
            _connection = connection;
            _userRepository = userRepository;
            _todoItemRepository = todoItemRepository;
            _logger = logger;
            _environment = environment;
        }

        /// <summary>
        /// Basic health check endpoint
        /// </summary>
        [HttpGet]
        public ActionResult<ApiResponse> GetHealth()
        {
            try
            {
                var healthData = new
                {
                    Status = "Healthy",
                    Version = "1.0.0",
                    Environment = _environment.EnvironmentName,
                    Application = "TodoAPI with Dapper & MySQL"
                };

                return Ok(ApiResponse.CreateSuccess(healthData, "API is healthy"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed");
                return StatusCode(503, ApiResponse.CreateError("Health check failed"));
            }
        }

        /// <summary>
        /// Detailed health check with database and system information
        /// </summary>
        [HttpGet("detailed")]
        public async Task<ActionResult> GetDetailedHealth()
        {
            var healthChecks = new List<HealthCheckResult>();
            var overallStatus = "Healthy";

            try
            {
                // Database connection check
                var dbStatus = await CheckDatabaseHealth();
                healthChecks.Add(dbStatus);
                if (dbStatus.Status != "Healthy")
                    overallStatus = "Degraded";

                // Application statistics
                var appStats = await GetApplicationStatistics();
                healthChecks.Add(appStats);

                // System information
                var systemInfo = GetSystemInformation();
                healthChecks.Add(systemInfo);

                return Ok(new
                {
                    Status = overallStatus,
                    Timestamp = DateTime.UtcNow,
                    Version = "1.0.0",
                    Environment = _environment.EnvironmentName,
                    Application = "TodoAPI with Dapper & MySQL",
                    Checks = healthChecks
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Detailed health check failed");
                return StatusCode(503, new
                {
                    Status = "Unhealthy",
                    Timestamp = DateTime.UtcNow,
                    Error = ex.Message,
                    Checks = healthChecks
                });
            }
        }

        /// <summary>
        /// Database-specific health check
        /// </summary>
        [HttpGet("database")]
        public async Task<ActionResult> GetDatabaseHealth()
        {
            try
            {
                var dbHealth = await CheckDatabaseHealth();
                var statusCode = dbHealth.Status == "Healthy" ? 200 : 503;

                return StatusCode(statusCode, dbHealth);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database health check failed");
                return StatusCode(503, new
                {
                    Component = "Database",
                    Status = "Unhealthy",
                    Timestamp = DateTime.UtcNow,
                    Error = ex.Message
                });
            }
        }

        /// <summary>
        /// Application statistics endpoint
        /// </summary>
        [HttpGet("stats")]
        public async Task<ActionResult> GetApplicationStats()
        {
            try
            {
                var stats = await GetApplicationStatistics();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get application statistics");
                return StatusCode(500, new
                {
                    Error = "Failed to retrieve application statistics",
                    Message = ex.Message,
                    Timestamp = DateTime.UtcNow
                });
            }
        }

        /// <summary>
        /// System information endpoint
        /// </summary>
        [HttpGet("system")]
        public ActionResult GetSystemInfo()
        {
            try
            {
                var systemInfo = GetSystemInformation();
                return Ok(systemInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get system information");
                return StatusCode(500, new
                {
                    Error = "Failed to retrieve system information",
                    Message = ex.Message,
                    Timestamp = DateTime.UtcNow
                });
            }
        }

        /// <summary>
        /// Ping endpoint for simple availability check
        /// </summary>
        [HttpGet("ping")]
        public ActionResult Ping()
        {
            return Ok(new
            {
                Message = "Pong",
                Timestamp = DateTime.UtcNow,
                Server = Environment.MachineName
            });
        }

        private async Task<HealthCheckResult> CheckDatabaseHealth()
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Test database connection
                if (_connection.State != ConnectionState.Open)
                {
                    _connection.Open();
                }

                // Test a simple query - sử dụng method có sẵn
                var users = await _userRepository.GetAllUsersAsync();
                var userCount = users.Count();
                stopwatch.Stop();

                return new HealthCheckResult
                {
                    Component = "Database",
                    Status = "Healthy",
                    Timestamp = DateTime.UtcNow,
                    ResponseTime = $"{stopwatch.ElapsedMilliseconds}ms",
                    Details = new
                    {
                        ConnectionState = _connection.State.ToString(),
                        Database = _connection.Database ?? "Unknown",
                        TestQueryExecuted = true,
                        UserCount = userCount
                    }
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Database health check failed");

                return new HealthCheckResult
                {
                    Component = "Database",
                    Status = "Unhealthy",
                    Timestamp = DateTime.UtcNow,
                    ResponseTime = $"{stopwatch.ElapsedMilliseconds}ms",
                    Error = ex.Message,
                    Details = new
                    {
                        ConnectionState = _connection.State.ToString(),
                        Database = _connection.Database ?? "Unknown",
                        TestQueryExecuted = false
                    }
                };
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                {
                    _connection.Close();
                }
            }
        }

        private async Task<HealthCheckResult> GetApplicationStatistics()
        {
            try
            {
                var totalUsers = await GetTotalUsersCount();
                var totalTodoItems = await GetTotalTodoItemsCount();

                return new HealthCheckResult
                {
                    Component = "Application Statistics",
                    Status = "Healthy",
                    Timestamp = DateTime.UtcNow,
                    Details = new
                    {
                        TotalUsers = totalUsers,
                        TotalTodoItems = totalTodoItems,
                        ActiveConnections = 1, // Current connection
                        ApplicationStartTime = Process.GetCurrentProcess().StartTime.ToUniversalTime(),
                        Uptime = DateTime.UtcNow.Subtract(Process.GetCurrentProcess().StartTime.ToUniversalTime())
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get application statistics");
                return new HealthCheckResult
                {
                    Component = "Application Statistics",
                    Status = "Degraded",
                    Timestamp = DateTime.UtcNow,
                    Error = ex.Message
                };
            }
        }

        private HealthCheckResult GetSystemInformation()
        {
            try
            {
                var process = Process.GetCurrentProcess();

                return new HealthCheckResult
                {
                    Component = "System Information",
                    Status = "Healthy",
                    Timestamp = DateTime.UtcNow,
                    Details = new
                    {
                        MachineName = Environment.MachineName,
                        OperatingSystem = Environment.OSVersion.ToString(),
                        ProcessorCount = Environment.ProcessorCount,
                        Framework = Environment.Version.ToString(),
                        Runtime = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
                        WorkingSet = $"{process.WorkingSet64 / 1024 / 1024} MB",
                        Memory = new
                        {
                            TotalMemory = $"{GC.GetTotalMemory(false) / 1024 / 1024} MB",
                            Gen0Collections = GC.CollectionCount(0),
                            Gen1Collections = GC.CollectionCount(1),
                            Gen2Collections = GC.CollectionCount(2)
                        },
                        ThreadCount = process.Threads.Count,
                        HandleCount = process.HandleCount
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get system information");
                return new HealthCheckResult
                {
                    Component = "System Information",
                    Status = "Degraded",
                    Timestamp = DateTime.UtcNow,
                    Error = ex.Message
                };
            }
        }

        private async Task<int> GetTotalUsersCount()
        {
            try
            {
                var users = await _userRepository.GetAllUsersAsync();
                return users.Count();
            }
            catch
            {
                return -1; // Indicate error
            }
        }

        private async Task<int> GetTotalTodoItemsCount()
        {
            try
            {
                // Sử dụng method có sẵn trong repository
                // Lấy tất cả todos của user đầu tiên để test, hoặc có thể tạo method riêng
                var totalCount = 0;
                var users = await _userRepository.GetAllUsersAsync();

                foreach (var user in users)
                {
                    var userTodos = await _todoItemRepository.GetTodoItemsByUserIdAsync(user.Id);
                    totalCount += userTodos.Count();
                }

                return totalCount;
            }
            catch
            {
                return -1; // Indicate error
            }
        }
    }

    // Class để định nghĩa kiểu trả về cho health check
    public class HealthCheckResult
    {
        public string Component { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? ResponseTime { get; set; }
        public string? Error { get; set; }
        public object? Details { get; set; }
    }
}