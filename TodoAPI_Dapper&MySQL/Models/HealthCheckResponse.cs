namespace TodoAPI_Dapper_MySQL.Models
{
    public class HealthCheckResponse
    {
        public string Status { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string Version { get; set; } = string.Empty;
        public string Environment { get; set; } = string.Empty;
        public string Application { get; set; } = string.Empty;
        public List<ComponentHealth>? Checks { get; set; }
    }

    public class ComponentHealth
    {
        public string Component { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? ResponseTime { get; set; }
        public string? Error { get; set; }
        public object? Details { get; set; }
    }
}