# CIA Security Action Plan
## Quick Implementation Guide

**Date:** December 8, 2025  
**Priority:** CRITICAL

---

## 🔴 CRITICAL - Do This Week (14 hours)

### 1. Move JWT Secret to Environment Variables (2 hours)
```bash
# Create .env file
JWT_SECRET_KEY=<generate-64-char-random-string>
JWT_ISSUER=TransitionTECH.Api
JWT_AUDIENCE=TransitionTECH.Client
```

### 2. Implement Rate Limiting (3 hours)
```bash
cd backend/TransitionTECH.Api
dotnet add package AspNetCoreRateLimit
```

### 3. Add Health Checks (1 hour)
```csharp
// In Program.cs
builder.Services.AddHealthChecks()
    .AddDbContextCheck<HRDbContext>();

app.MapHealthChecks("/health");
```

### 4. Implement Database Backups (4 hours)
```csharp
// Create BackupService.cs
public class DatabaseBackupService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await BackupDatabase();
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
}
```

### 5. Add Audit Logging (4 hours)
```csharp
// Create AuditLog model and track all changes
public class AuditLog
{
    public int Id { get; set; }
    public string EntityName { get; set; }
    public string Action { get; set; }
    public string UserId { get; set; }
    public DateTime Timestamp { get; set; }
}
```

---

## 🟠 HIGH - Do This Month (28 hours)

### 6. Configure HTTPS (4 hours)
- Obtain SSL certificate
- Configure Kestrel
- Enable HSTS

### 7. Encrypt Database (6 hours)
- Install SQLCipher
- Or migrate to SQL Server with TDE

### 8. Add Optimistic Concurrency (4 hours)
```csharp
[Timestamp]
public byte[] RowVersion { get; set; }
```

### 9. Implement Monitoring (6 hours)
- Add Application Insights
- Set up alerts

### 10. Migrate from SQLite (8 hours)
- Move to SQL Server or PostgreSQL
- Update connection strings
- Test thoroughly

---

## 📊 CIA Scores

| Pillar | Current | After Week 1 | After Month 1 | Target |
|--------|---------|--------------|---------------|--------|
| Confidentiality | 55% | 70% | 85% | 90% |
| Integrity | 69% | 80% | 90% | 95% |
| Availability | 40% | 65% | 80% | 90% |
| **Overall** | **55%** | **72%** | **85%** | **92%** |

---

## Quick Commands

### Generate Secure Secret
```powershell
$bytes = New-Object byte[] 64
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

### Install Packages
```bash
dotnet add package AspNetCoreRateLimit
dotnet add package Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore
dotnet add package Serilog.AspNetCore
```

### Test Health Check
```bash
curl http://localhost:5000/health
```

---

## Success Criteria

### Week 1 ✅
- [ ] JWT secret in environment variables
- [ ] Rate limiting active (5 requests/min on /login)
- [ ] Health check endpoint responding
- [ ] Daily database backups running
- [ ] Audit log capturing changes

### Month 1 ✅
- [ ] HTTPS enforced
- [ ] Database encrypted
- [ ] Monitoring dashboard active
- [ ] Production database (not SQLite)
- [ ] All tests passing

---

**Start with Priority 1 tasks this week!**
