using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MySqlConnector;
using System.Data;
using System.Text;
using TodoAPI_Dapper_MySQL.Middleware;
using TodoAPI_Dapper_MySQL.Repositories;
using TodoAPI_Dapper_MySQL.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Đăng ký database connection
builder.Services.AddScoped<IDbConnection>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    return new MySqlConnection(connectionString);
});

// Đăng ký repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITodoItemRepository, TodoItemRepository>();

// Đăng ký services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IPasswordService, PasswordService>();

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

if (string.IsNullOrEmpty(secretKey))
{
    throw new ArgumentException("JWT SecretKey không được để trống");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secretKey!)),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Add controllers with better configuration
builder.Services.AddControllers(options =>
{
    // Add any custom filters here if needed
})
.ConfigureApiBehaviorOptions(options =>
{
    // Disable automatic ModelState validation response to use our custom middleware
    options.SuppressModelStateInvalidFilter = true;
});

// Configure logging with more detailed levels
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Add structured logging in production
if (builder.Environment.IsProduction())
{
    // Add file logging or other providers for production
    builder.Logging.SetMinimumLevel(LogLevel.Warning);
}
else
{
    builder.Logging.SetMinimumLevel(LogLevel.Information);
}

// Configure Swagger with enhanced documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Todo API with JWT & Password Service",
        Version = "1.0.0",
        Description = "API quản lý Todo với JWT Authentication, Password Service, Error Handling và Health Monitoring",
        Contact = new OpenApiContact
        {
            Name = "Todo API Support",
            Email = "support@todoapi.com"
        },
        License = new OpenApiLicense
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });

    // JWT Authentication trong Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header sử dụng Bearer scheme. \r\n\r\n" +
                      "Nhập 'Bearer' [space] và sau đó nhập token của bạn.\r\n\r\n" +
                      "Ví dụ: 'Bearer 12345abcdef'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header,
            },
            new List<string>()
        }
    });

    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// CORS configuration - more restrictive for production
builder.Services.AddCors(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    }
    else
    {
        options.AddPolicy("Production", policy =>
        {
            policy.WithOrigins("https://yourdomain.com", "https://www.yourdomain.com")
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
    }
});

// Add health checks
builder.Services.AddHealthChecks()
    .AddCheck("database", () =>
    {
        try
        {
            using var connection = new MySqlConnection(builder.Configuration.GetConnectionString("DefaultConnection"));
            connection.Open();
            return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy("Database connection successful");
        }
        catch (Exception ex)
        {
            return Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy($"Database connection failed: {ex.Message}");
        }
    });

var app = builder.Build();

// Configure the HTTP request pipeline - PROPER ORDER IS IMPORTANT

// 1. Exception handling first
app.UseMiddleware<GlobalExceptionMiddleware>();

// 2. Request/Response logging and validation
app.UseMiddleware<ModelValidationMiddleware>();

// 3. Development specific middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Todo API V1");

        // ===== SWAGGER URL CONFIGURATION =====
        // Option 1: Swagger at root URL (https://localhost:7215/)
        // c.RoutePrefix = string.Empty;

        // Option 2: Swagger at /swagger URL (https://localhost:7215/swagger) - CURRENT
        c.RoutePrefix = "swagger";
        // =====================================

        c.DisplayRequestDuration();
        c.EnableDeepLinking();
        c.EnableFilter();
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });
}

// 4. Security headers
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Add("X-Permitted-Cross-Domain-Policies", "none");

    // Remove server header for security
    context.Response.Headers.Remove("Server");

    await next();
});

// 5. HTTPS redirection
app.UseHttpsRedirection();

// 6. CORS
if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowAll");
}
else
{
    app.UseCors("Production");
}

// 7. Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// 8. Map controllers
app.MapControllers();

// 9. Map health checks
app.MapHealthChecks("/health");

// 10. Root endpoint with enhanced information - UPDATED
app.MapGet("/", () => Results.Json(new
{
    Application = "TodoAPI with Dapper & MySQL",
    Version = "1.0.0",
    Status = "Running",
    Timestamp = DateTime.UtcNow,
    Environment = app.Environment.EnvironmentName,
    Features = new
    {
        Authentication = "JWT Bearer",
        Database = "MySQL with Dapper",
        PasswordHashing = "BCrypt",
        ErrorHandling = "Global Exception Middleware",
        Validation = "Model Validation Middleware",
        Documentation = "Swagger/OpenAPI"
    },
    Endpoints = new
    {
        Health = new
        {
            Basic = "/api/health",
            Detailed = "/api/health/detailed",
            Database = "/api/health/database",
            Stats = "/api/health/stats",
            System = "/api/health/system",
            Ping = "/api/health/ping",
            BuiltIn = "/health"
        },
        Auth = new
        {
            Register = "POST /api/auth/register",
            Login = "POST /api/auth/login",
            Me = "GET /api/auth/me",
            Refresh = "POST /api/auth/refresh",
            ChangePassword = "POST /api/auth/change-password",
            GeneratePassword = "POST /api/auth/generate-password"
        },
        TodoItems = new
        {
            GetAll = "GET /api/todoitems",
            GetCompleted = "GET /api/todoitems/completed",
            GetPending = "GET /api/todoitems/pending",
            GetOverdue = "GET /api/todoitems/overdue",
            GetStats = "GET /api/todoitems/stats",
            Create = "POST /api/todoitems",
            Update = "PUT /api/todoitems/{id}",
            Toggle = "PATCH /api/todoitems/{id}/toggle",
            Delete = "DELETE /api/todoitems/{id}"
        }
    },
    // ===== API DOCUMENTATION LINK =====
    // Update this URL based on your RoutePrefix setting above:
    // If RoutePrefix = string.Empty, use: ApiDocumentation = "/"
    // If RoutePrefix = "swagger", use: ApiDocumentation = "/swagger"
    ApiDocumentation = "/swagger" // Current setting matches RoutePrefix = "swagger"
    // ===================================
}))
.WithName("GetApiInfo");

// Add graceful shutdown
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStopping.Register(() =>
{
    app.Logger.LogInformation("Application is stopping...");
});

app.Run();