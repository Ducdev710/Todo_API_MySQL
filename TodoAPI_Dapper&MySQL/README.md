# ?? TodoAPI with Dapper & MySQL

API qu?n lý Todo v?i JWT Authentication, MySQL Database và Dapper ORM - Phiên b?n Production Ready

## ?? Features

### ? Core Functionality
- **JWT Authentication & Authorization** v?i strong password validation
- **User Management** v?i BCrypt password hashing
- **TodoItem CRUD Operations** v?i advanced filtering
- **Health Monitoring System** v?i detailed checks
- **Global Exception Handling** middleware
- **Model Validation** middleware
- **Swagger API Documentation** v?i JWT integration

### ??? Architecture
- **Clean Repository Pattern** v?i Dapper ORM
- **MySQL Database Integration** v?i connection pooling
- **Dependency Injection** setup
- **Production-ready Configuration**
- **CORS Policy** cho development/production environments

### ?? API Endpoints

#### ?? Authentication
- `POST /api/auth/register` - ??ng ký tài kho?n m?i
- `POST /api/auth/login` - ??ng nh?p
- `GET /api/auth/me` - L?y thông tin user hi?n t?i
- `POST /api/auth/refresh` - Refresh JWT token
- `POST /api/auth/change-password` - ??i m?t kh?u
- `POST /api/auth/generate-password` - T?o m?t kh?u ng?u nhiên

#### ?? Todo Management
- `GET /api/todoitems` - L?y t?t c? todos
- `GET /api/todoitems/completed` - L?y todos ?ã hoàn thành
- `GET /api/todoitems/pending` - L?y todos ?ang th?c hi?n
- `GET /api/todoitems/overdue` - L?y todos quá h?n
- `GET /api/todoitems/stats` - Th?ng kê t?ng quan
- `POST /api/todoitems` - T?o todo m?i
- `PUT /api/todoitems/{id}` - C?p nh?t todo
- `PATCH /api/todoitems/{id}/toggle` - Toggle tr?ng thái todo
- `DELETE /api/todoitems/{id}` - Xóa todo

#### ?? User Management
- `GET /api/users` - L?y danh sách users
- `GET /api/users/{id}` - L?y thông tin user
- `POST /api/users` - T?o user m?i
- `PUT /api/users/{id}` - C?p nh?t user
- `DELETE /api/users/{id}` - Xóa user

#### ?? Health Monitoring
- `GET /api/health` - Health check c? b?n
- `GET /api/health/detailed` - Health check chi ti?t
- `GET /api/health/database` - Ki?m tra k?t n?i database
- `GET /api/health/stats` - Th?ng kê h? th?ng
- `GET /api/health/system` - Thông tin system
- `GET /api/health/ping` - Ping test
- `GET /health` - Built-in health check

## ?? Technical Stack

- **.NET 8.0** v?i C# 12
- **MySQL** v?i Dapper micro-ORM
- **JWT Bearer Authentication** v?i configurable expiration
- **BCrypt Password Hashing** v?i configurable work factor
- **Swagger/OpenAPI 3.0** documentation
- **Global Error Handling** v?i structured responses
- **Model Validation** v?i detailed error messages
- **Health Checks** cho system monitoring

## ?? Security Features

- **Strong Password Validation** (8+ chars, uppercase, lowercase, digits, special chars)
- **JWT Token** v?i proper validation
- **CORS Configuration** cho cross-origin requests
- **Security Headers** (XSS, CSRF protection, etc.)
- **Input Sanitization** và validation
- **SQL Injection Protection** v?i Dapper parameterized queries

## ?? Monitoring & Logging

- **Health Check Endpoints** (`/health`, `/api/health/*`)
- **Structured Logging** v?i different levels
- **Request/Response Logging** middleware
- **Performance Monitoring** ready
- **Exception Tracking** v?i detailed stack traces

## ?? Production Ready

- **Environment-specific Configurations**
- **Graceful Shutdown Handling**
- **Error Boundaries** và exception handling
- **API Versioning Support**
- **Comprehensive API Documentation**
- **Database Connection Pooling**
- **Memory Management** optimization

## ??? Getting Started

### Prerequisites
- .NET 8.0 SDK
- MySQL Server 8.0+
- Visual Studio 2022 ho?c VS Code

### Installation

1. **Clone repository:**
```bash
git clone https://dlvstudio.visualstudio.com/Onboarding/_git/Onboarding%20API
cd TodoAPI_Dapper&MySQL
```

2. **Update appsettings.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server;Database=your-db;Uid=your-user;Pwd=your-password;"
  },
  "JwtSettings": {
    "SecretKey": "your-super-secure-secret-key",
    "Issuer": "TodoAPI",
    "Audience": "TodoAPIUsers"
  }
}
```

3. **Run application:**
```bash
dotnet restore
dotnet run
```

4. **API Documentation:**
- Swagger UI: `https://localhost:7215/swagger`
- API Info: `https://localhost:7215/`

## ?? API Usage Examples

### Authentication
```bash
# Register
curl -X POST "https://localhost:7215/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{"name":"John Doe","email":"john@example.com","password":"SecurePass123!"}'

# Login
curl -X POST "https://localhost:7215/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email":"john@example.com","password":"SecurePass123!"}'
```

### Todo Operations
```bash
# Create Todo
curl -X POST "https://localhost:7215/api/todoitems" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"title":"Complete project","description":"Finish the API development","dueDate":"2024-12-31T23:59:59Z"}'

# Get Todos
curl -X GET "https://localhost:7215/api/todoitems" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## ??? Database Schema

### Users Table
```sql
CREATE TABLE Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(255) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);
```

### TodoItems Table
```sql
CREATE TABLE TodoItems (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Title VARCHAR(200) NOT NULL,
    Description TEXT,
    IsCompleted BOOLEAN DEFAULT FALSE,
    DueDate DATETIME,
    UserId INT NOT NULL,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
```

## ?? Testing

### Health Check
```bash
curl -X GET "https://localhost:7215/health"
curl -X GET "https://localhost:7215/api/health/detailed"
```

### API Documentation
- **Swagger UI**: [https://localhost:7215/swagger](https://localhost:7215/swagger)
- **OpenAPI Spec**: [https://localhost:7215/swagger/v1/swagger.json](https://localhost:7215/swagger/v1/swagger.json)

## ?? Configuration

### Environment Variables
```bash
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection="Server=prod-server;Database=todoapi;Uid=user;Pwd=pass;"
JwtSettings__SecretKey="production-secret-key"
```

### appsettings.Production.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*.azurewebsites.net,yourdomain.com"
}
```

## ?? Performance

- **Response Time**: < 100ms for most endpoints
- **Database Queries**: Optimized v?i Dapper
- **Memory Usage**: Efficient v?i proper disposal
- **Concurrent Users**: Supports high concurrency

## ??? Security

- **Authentication**: JWT v?i 7-day expiration
- **Authorization**: Role-based access control ready
- **Password Policy**: Strong password requirements
- **SQL Injection**: Protected v?i parameterized queries
- **XSS Protection**: Security headers implemented

## ?? License

MIT License - see LICENSE file for details

## ?? Contributors

- **Developer**: Your Name
- **Organization**: DLV Studio
- **Project**: Onboarding API

## ?? Support

- **Email**: support@dlvstudio.com
- **Documentation**: [Azure DevOps Wiki](https://dlvstudio.visualstudio.com/Onboarding)
- **Issues**: [Azure DevOps Boards](https://dlvstudio.visualstudio.com/Onboarding/_boards)

---

**?? Ready for Production Deployment on Azure! ??**