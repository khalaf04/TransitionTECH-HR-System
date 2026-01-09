# Security Fixes Implementation Guide
## TransitionTECH HR System - OWASP Compliance

This document provides step-by-step instructions to fix all security issues identified in the security audit.

---

## Phase 1: Critical Fixes (Do First)

### Fix 1: Remove Dead Code

**Files to Delete:**
```
backend/backend/                    (entire directory)
backend/frontend/                   (entire directory)
```

**Commands:**
```bash
# Windows
rmdir /s /q backend\backend
rmdir /s /q backend\frontend

# Linux/Mac
rm -rf backend/backend
rm -rf backend/frontend
```

### Fix 2: Move JWT Secret to Environment Variables

**Step 1:** Create `.env` file in `backend/TransitionTECH.Api/`
```env
JWT_SECRET_KEY=<generate-new-secure-key-here>
JWT_ISSUER=TransitionTECH.Api
JWT_AUDIENCE=TransitionTECH.Client
JWT_EXPIRATION_HOURS=8
```

**Step 2:** Install DotNetEnv package
```bash
cd backend/TransitionTECH.Api
dotnet add package DotNetEnv
```

**Step 3:** Update `Program.cs` to load environment variables
```csharp
// Add at the top of Program.cs
DotNetEnv.Env.Load();

// Update JWT configuration
var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY") 
    ?? throw new InvalidOperationException("JWT_SECRET_KEY environment variable not set");
```

**Step 4:** Update `appsettings.json` - Remove hardcoded secret
```json
{
  "JwtSettings": {
    "SecretKey": "",  // Remove this or leave empty
    "Issuer": "TransitionTECH.Api",
    "Audience": "TransitionTECH.Client",
    "ExpirationHours": 8
  }
}
```

**Step 5:** Add `.env` to `.gitignore`
```
# Add to .gitignore
.env
*.env
```

**Step 6:** Generate secure secret key
```bash
# PowerShell
$bytes = New-Object byte[] 64
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

### Fix 3: Remove Detailed Error Messages

**Update `AuthController.cs`:**
```csharp
[HttpPost("login")]
public async Task<ActionResult<LoginResponseDto>> Login(LoginDto dto)
{
    try
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for username: {Username}", dto.Username);
            return Unauthorized(new { error = "Invalid username or password" });
        }

        var token = GenerateJwtToken(user.Username, user.Role);
        _logger.LogInformation("Successful login for username: {Username}", user.Username);
        return Ok(new LoginResponseDto { Token = token, Username = user.Username, Role = user.Role });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error during login attempt");
        return StatusCode(500, new { error = "An error occurred during login" });
        // REMOVED: details = ex.Message
    }
}
```

---

## Phase 2: High Priority Fixes

### Fix 4: Implement Rate Limiting

**Step 1:** Install AspNetCoreRateLimit package
```bash
cd backend/TransitionTECH.Api
dotnet add package AspNetCoreRateLimit
```

**Step 2:** Add configuration to `appsettings.json`
```json
{
  "IpRateLimiting": {
    "EnableEndpointRateLimiting": true,
    "StackBlockedRequests": false,
    "RealIpHeader": "X-Real-IP",
    "ClientIdHeader": "X-ClientId",
    "HttpStatusCode": 429,
    "GeneralRules": [
      {
        "Endpoint": "*/api/auth/login",
        "Period": "1m",
        "Limit": 5
      },
      {
        "Endpoint": "*",
        "Period": "1m",
        "Limit": 100
      }
    ]
  }
}
```

**Step 3:** Update `Program.cs`
```csharp
// Add services
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

// Add middleware (before app.UseAuthentication())
app.UseIpRateLimiting();
```

### Fix 5: Add Security Headers Middleware

**Step 1:** Create `SecurityHeadersMiddleware.cs`
```csharp
namespace TransitionTECH.Api.Middleware;

public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Remove server header
        context.Response.Headers.Remove("Server");
        context.Response.Headers.Remove("X-Powered-By");

        // Add security headers
        context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
        context.Response.Headers.Add("X-Frame-Options", "DENY");
        context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
        context.Response.Headers.Add("Referrer-Policy", "no-referrer");
        context.Response.Headers.Add("Permissions-Policy", "geolocation=(), microphone=(), camera=()");
        
        // Content Security Policy
        context.Response.Headers.Add("Content-Security-Policy", 
            "default-src 'self'; " +
            "script-src 'self'; " +
            "style-src 'self' 'unsafe-inline'; " +
            "img-src 'self' data:; " +
            "font-src 'self'; " +
            "connect-src 'self'; " +
            "frame-ancestors 'none'");

        await _next(context);
    }
}
```

**Step 2:** Register in `Program.cs`
```csharp
// Add after GlobalExceptionMiddleware
app.UseMiddleware<SecurityHeadersMiddleware>();
```

### Fix 6: Restrict CORS Policy

**Update `Program.cs`:**
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() 
            ?? new[] { "http://localhost:5173" };
        
        policy.WithOrigins(allowedOrigins)
              .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
              .WithHeaders("Content-Type", "Authorization")
              .AllowCredentials();
    });
});
```

**Add to `appsettings.json`:**
```json
{
  "AllowedOrigins": [
    "http://localhost:5173"
  ]
}
```

**For production `appsettings.Production.json`:**
```json
{
  "AllowedOrigins": [
    "https://yourdomain.com"
  ]
}
```

---

## Phase 3: Medium Priority Fixes

### Fix 7: Add Input Validation to DTOs

**Example: Update `LoginDto.cs`:**
```csharp
using System.ComponentModel.DataAnnotations;

namespace TransitionTECH.Core.DTOs;

public class LoginDto
{
    [Required(ErrorMessage = "Username is required")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters")]
    public string Password { get; set; } = string.Empty;
}
```

**Update `EmployeeDto.cs`:**
```csharp
using System.ComponentModel.DataAnnotations;

namespace TransitionTECH.Core.DTOs;

public class EmployeeDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "First name is required")]
    [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "First name can only contain letters")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Last name can only contain letters")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required")]
    [RegularExpression(@"^(HRAdmin|PayrollOfficer|Manager|Employee)$", 
        ErrorMessage = "Invalid role")]
    public string Role { get; set; } = string.Empty;

    [Range(0, 1000000, ErrorMessage = "Salary must be between 0 and 1,000,000")]
    public decimal SalaryBase { get; set; }

    [Required(ErrorMessage = "Department ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid department ID")]
    public int DepartmentId { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    public DateTime StartDate { get; set; }

    [RegularExpression(@"^(Active|Inactive|OnLeave)$", 
        ErrorMessage = "Status must be Active, Inactive, or OnLeave")]
    public string Status { get; set; } = "Active";

    public bool SocialSecurityEnabled { get; set; }
    public bool IsHazardousJob { get; set; }

    [Range(0, 24, ErrorMessage = "Short leave allowance must be between 0 and 24 hours")]
    public decimal ShortLeaveAllowanceHours { get; set; } = 4m;
}
```

**Apply similar validation to all DTOs:**
- `BonusDto.cs`
- `DeductionDto.cs`
- `AttendanceDto.cs`
- `LeaveDto.cs`
- `OvertimeDto.cs`
- `DepartmentDto.cs`

### Fix 8: Implement Password Policy

**Create `PasswordValidator.cs`:**
```csharp
using System.Text.RegularExpressions;

namespace TransitionTECH.Infrastructure.Services;

public class PasswordValidator
{
    private const int MinLength = 12;
    private static readonly string[] CommonPasswords = new[]
    {
        "password", "123456", "12345678", "qwerty", "abc123",
        "password123", "admin", "letmein", "welcome", "monkey"
    };

    public static (bool IsValid, List<string> Errors) Validate(string password)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add("Password is required");
            return (false, errors);
        }

        if (password.Length < MinLength)
            errors.Add($"Password must be at least {MinLength} characters long");

        if (!Regex.IsMatch(password, @"[A-Z]"))
            errors.Add("Password must contain at least one uppercase letter");

        if (!Regex.IsMatch(password, @"[a-z]"))
            errors.Add("Password must contain at least one lowercase letter");

        if (!Regex.IsMatch(password, @"[0-9]"))
            errors.Add("Password must contain at least one number");

        if (!Regex.IsMatch(password, @"[!@#$%^&*(),.?""':{}|<>]"))
            errors.Add("Password must contain at least one special character");

        if (CommonPasswords.Any(cp => password.ToLower().Contains(cp)))
            errors.Add("Password is too common. Please choose a stronger password");

        return (errors.Count == 0, errors);
    }
}
```

### Fix 9: Configure HTTPS Properly

**Update `Program.cs`:**
```csharp
// Add HSTS
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
```

**Add to `appsettings.Production.json`:**
```json
{
  "Kestrel": {
    "Endpoints": {
      "Https": {
        "Url": "https://localhost:5001",
        "Certificate": {
          "Path": "certificate.pfx",
          "Password": "<certificate-password>"
        }
      }
    }
  }
}
```

---

## Phase 4: Additional Improvements

### Fix 10: Implement Structured Logging

**Install Serilog:**
```bash
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.File
dotnet add package Serilog.Sinks.Console
```

**Update `Program.cs`:**
```csharp
using Serilog;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/transitiontech-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();
```

### Fix 11: Add API Versioning

**Install package:**
```bash
dotnet add package Asp.Versioning.Mvc
```

**Update `Program.cs`:**
```csharp
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});
```

**Update controllers:**
```csharp
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class EmployeesController : ControllerBase
{
    // ...
}
```

---

## Testing Checklist

After implementing all fixes:

- [ ] All tests pass (`dotnet test`)
- [ ] Application starts without errors
- [ ] JWT authentication works with environment variables
- [ ] Rate limiting blocks excessive requests
- [ ] Security headers present in responses
- [ ] CORS only allows specified origins
- [ ] Input validation rejects invalid data
- [ ] Error messages don't expose sensitive info
- [ ] HTTPS redirects work
- [ ] Logs don't contain sensitive data

---

## Deployment Checklist

Before deploying to production:

- [ ] Generate new JWT secret key
- [ ] Configure environment variables
- [ ] Set up HTTPS certificates
- [ ] Configure production CORS origins
- [ ] Enable HSTS
- [ ] Set up log monitoring
- [ ] Configure rate limiting for production load
- [ ] Run security scan (OWASP ZAP)
- [ ] Perform penetration testing
- [ ] Review all authentication flows
- [ ] Test all security headers
- [ ] Verify input validation on all endpoints

---

## Maintenance

### Regular Security Tasks:
1. **Weekly:** Review security logs for suspicious activity
2. **Monthly:** Update dependencies and check for vulnerabilities
3. **Quarterly:** Rotate JWT secrets and certificates
4. **Annually:** Full security audit and penetration testing

### Monitoring:
- Set up alerts for:
  - Failed login attempts (> 10 in 5 minutes)
  - Rate limit violations
  - 500 errors
  - Unusual API usage patterns

---

## Resources

- [OWASP Cheat Sheets](https://cheatsheetseries.owasp.org/)
- [ASP.NET Core Security](https://docs.microsoft.com/en-us/aspnet/core/security/)
- [JWT Best Practices](https://tools.ietf.org/html/rfc8725)
- [Rate Limiting in ASP.NET Core](https://github.com/stefanprodan/AspNetCoreRateLimit)
