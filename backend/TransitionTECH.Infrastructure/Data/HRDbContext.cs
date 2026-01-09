using Microsoft.EntityFrameworkCore;
using TransitionTECH.Core.Models;

namespace TransitionTECH.Infrastructure.Data;

public class HRDbContext : DbContext
{
    public HRDbContext(DbContextOptions<HRDbContext> options) : base(options) { }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<Leave> Leaves { get; set; }
    public DbSet<Overtime> Overtimes { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Salary> Salaries { get; set; }
    public DbSet<Bonus> Bonuses { get; set; }
    public DbSet<Deduction> Deductions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.SalaryBase).HasColumnType("decimal(18,2)");
            entity.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.LateHours).HasColumnType("decimal(18,2)");
            entity.HasOne(a => a.Employee)
                .WithMany(e => e.Attendances)
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Leave>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Hours).HasColumnType("decimal(18,2)");
            entity.HasOne(l => l.Employee)
                .WithMany(e => e.Leaves)
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Overtime>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Hours).HasColumnType("decimal(18,2)");
            entity.HasOne(o => o.Employee)
                .WithMany(e => e.Overtimes)
                .HasForeignKey(o => o.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Username).IsRequired().HasMaxLength(100);
            entity.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Salary>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Month).IsRequired().HasMaxLength(7);
            entity.Property(s => s.BaseSalary).HasColumnType("decimal(18,2)");
            entity.Property(s => s.EmployeeSocialSecurity).HasColumnType("decimal(18,2)");
            entity.Property(s => s.EmployerSocialSecurity).HasColumnType("decimal(18,2)");
            entity.Property(s => s.OvertimeNormalHours).HasColumnType("decimal(18,2)");
            entity.Property(s => s.OvertimeHolidayHours).HasColumnType("decimal(18,2)");
            entity.Property(s => s.OvertimeNormalAmount).HasColumnType("decimal(18,2)");
            entity.Property(s => s.OvertimeHolidayAmount).HasColumnType("decimal(18,2)");
            entity.Property(s => s.AbsenceDeduction).HasColumnType("decimal(18,2)");
            entity.Property(s => s.LateHours).HasColumnType("decimal(18,2)");
            entity.Property(s => s.LateDeduction).HasColumnType("decimal(18,2)");
            entity.Property(s => s.ShortLeaveHours).HasColumnType("decimal(18,2)");
            entity.Property(s => s.ShortLeaveDeduction).HasColumnType("decimal(18,2)");
            entity.Property(s => s.TotalBonuses).HasColumnType("decimal(18,2)");
            entity.Property(s => s.TotalDeductions).HasColumnType("decimal(18,2)");
            entity.Property(s => s.NetSalary).HasColumnType("decimal(18,2)");
            entity.HasOne(s => s.Employee)
                .WithMany(e => e.Salaries)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(s => new { s.EmployeeId, s.Month }).IsUnique();
        });

        modelBuilder.Entity<Bonus>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Amount).HasColumnType("decimal(18,2)");
            entity.Property(b => b.Reason).IsRequired().HasMaxLength(500);
            entity.Property(b => b.Month).IsRequired().HasMaxLength(7);
            entity.Property(b => b.CreatedBy).IsRequired();
            entity.HasOne(b => b.Employee)
                .WithMany(e => e.Bonuses)
                .HasForeignKey(b => b.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(b => new { b.EmployeeId, b.Month });
        });

        modelBuilder.Entity<Deduction>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Amount).HasColumnType("decimal(18,2)");
            entity.Property(d => d.Type).IsRequired().HasMaxLength(200);
            entity.Property(d => d.Reason).HasMaxLength(500);
            entity.Property(d => d.Month).IsRequired().HasMaxLength(7);
            entity.Property(d => d.CreatedBy).IsRequired();
            entity.HasOne(d => d.Employee)
                .WithMany(e => e.Deductions)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(d => new { d.EmployeeId, d.Month });
        });

        // Seed initial users
        SeedUsers(modelBuilder);
    }

    private void SeedUsers(ModelBuilder modelBuilder)
    {
        // Create 4 users with different roles
        // Password for all users: "Password123"
        // Hashes are pre-generated to avoid runtime hashing during migrations
        var users = new[]
        {
            new User
            {
                Id = 1,
                Username = "hradmin",
                PasswordHash = "$2a$11$ItjE83AIMlYsG3hOFYv0P.rgELm9EjExwh7Exa/xjB/hAdZtZ9L/O",
                Role = "HRAdmin",
                EmployeeId = null
            },
            new User
            {
                Id = 2,
                Username = "manager",
                PasswordHash = "$2a$11$CLEo/zr944HgSPmLb/K67.UivgBPGjPWvOY/uygb5OxVJnkggWqO.",
                Role = "Manager",
                EmployeeId = null
            },
            new User
            {
                Id = 3,
                Username = "employee",
                PasswordHash = "$2a$11$bdQ6mc.0gjiGFQH4yKVYvupxS1CfP2iV2jBOVsedRu/gfShn6Ie16",
                Role = "Employee",
                EmployeeId = null
            },
            new User
            {
                Id = 4,
                Username = "payroll",
                PasswordHash = "$2a$11$xsW.ZLZZ4NH0fkIJVtwEKeNoNNij7b.Dj31SJR.T9MQSiVVwxe9D2",
                Role = "PayrollOfficer",
                EmployeeId = null
            }
        };

        modelBuilder.Entity<User>().HasData(users);
    }

    public void SeedTestData()
    {
        // Check if data already exists
        if (Departments.Any() || Employees.Any())
        {
            return;
        }

        // Seed Departments
        var departments = new List<Department>
        {
            new Department { Name = "Engineering", Manager = "John Smith", CreatedAt = DateTime.UtcNow.AddMonths(-12) },
            new Department { Name = "Human Resources", Manager = "Sarah Johnson", CreatedAt = DateTime.UtcNow.AddMonths(-11) },
            new Department { Name = "Finance", Manager = "Michael Brown", CreatedAt = DateTime.UtcNow.AddMonths(-10) },
            new Department { Name = "Marketing", Manager = "Emily Davis", CreatedAt = DateTime.UtcNow.AddMonths(-9) },
            new Department { Name = "Sales", Manager = "David Wilson", CreatedAt = DateTime.UtcNow.AddMonths(-8) },
            new Department { Name = "Operations", Manager = "Lisa Anderson", CreatedAt = DateTime.UtcNow.AddMonths(-7) },
            new Department { Name = "IT Support", Manager = "James Taylor", CreatedAt = DateTime.UtcNow.AddMonths(-6) },
            new Department { Name = "Customer Service", Manager = "Jennifer Martinez", CreatedAt = DateTime.UtcNow.AddMonths(-5) },
            new Department { Name = "Research & Development", Manager = "Robert Garcia", CreatedAt = DateTime.UtcNow.AddMonths(-4) },
            new Department { Name = "Quality Assurance", Manager = "Maria Rodriguez", CreatedAt = DateTime.UtcNow.AddMonths(-3) }
        };
        Departments.AddRange(departments);
        SaveChanges();

        // Seed Employees
        var random = new Random(42); // Fixed seed for reproducibility
        var firstNames = new[] { "Ahmed", "Fatima", "Mohammed", "Aisha", "Omar", "Layla", "Ali", "Zainab", "Hassan", "Noor", "Youssef", "Mariam", "Khalid", "Sara", "Abdullah", "Huda", "Ibrahim", "Amina", "Tariq", "Yasmin" };
        var lastNames = new[] { "Al-Rashid", "Al-Mansour", "Al-Farsi", "Al-Hashimi", "Al-Najjar", "Al-Sayed", "Al-Khalil", "Al-Mahmoud", "Al-Qasim", "Al-Zahrani" };
        var roles = new[] { "Software Engineer", "HR Specialist", "Accountant", "Marketing Manager", "Sales Representative", "Operations Manager", "IT Technician", "Customer Support", "Research Analyst", "QA Engineer" };

        var employees = new List<Employee>();
        for (int i = 1; i <= 80; i++)
        {
            var firstName = firstNames[random.Next(firstNames.Length)];
            var lastName = lastNames[random.Next(lastNames.Length)];
            var deptIndex = (i - 1) % 10;
            var department = departments[deptIndex];
            
            employees.Add(new Employee
            {
                FirstName = firstName,
                LastName = lastName,
                Email = $"{firstName.ToLower()}.{lastName.ToLower()}{i}@transitiontech.com",
                Role = roles[deptIndex],
                DepartmentId = department.Id,
                SalaryBase = 3000 + (random.Next(0, 50) * 100),
                StartDate = DateTime.UtcNow.AddMonths(-random.Next(1, 24)),
                Status = "Active",
                PhoneNumber = $"+966 5{random.Next(10000000, 99999999)}",
                Address1 = $"{random.Next(1, 999)} King Fahd Road",
                Address2 = $"Riyadh {random.Next(11000, 12999)}",
                SocialSecurityEnabled = true,
                IsHazardousJob = random.Next(100) < 10, // 10% hazardous jobs
                ShortLeaveAllowanceHours = 4
            });
        }
        Employees.AddRange(employees);
        SaveChanges();

        // Seed Attendance Records (last 3 months)
        var attendances = new List<Attendance>();
        var startDate = DateTime.UtcNow.AddMonths(-3);
        var endDate = DateTime.UtcNow;

        foreach (var employee in employees)
        {
            for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
            {
                // Skip Fridays (weekly rest day)
                if (date.DayOfWeek == DayOfWeek.Friday)
                    continue;

                var rand = random.Next(100);
                
                if (rand < 5) // 5% absent
                {
                    attendances.Add(new Attendance
                    {
                        EmployeeId = employee.Id,
                        Date = date,
                        CheckIn = null,
                        CheckOut = null,
                        Status = "Absent",
                        LateMinutes = 0,
                        LateHours = 0,
                        ApprovedBy = "manager"
                    });
                }
                else if (rand < 20) // 15% late
                {
                    var lateMinutes = random.Next(5, 60);
                    var checkIn = date.AddHours(8).AddMinutes(30 + lateMinutes);
                    attendances.Add(new Attendance
                    {
                        EmployeeId = employee.Id,
                        Date = date,
                        CheckIn = checkIn,
                        CheckOut = checkIn.AddHours(8),
                        Status = "Late",
                        LateMinutes = lateMinutes,
                        LateHours = (decimal)lateMinutes / 60,
                        ApprovedBy = "manager"
                    });
                }
                else // 80% present on time
                {
                    var checkIn = date.AddHours(8).AddMinutes(30);
                    attendances.Add(new Attendance
                    {
                        EmployeeId = employee.Id,
                        Date = date,
                        CheckIn = checkIn,
                        CheckOut = checkIn.AddHours(8),
                        Status = "Present",
                        LateMinutes = 0,
                        LateHours = 0,
                        ApprovedBy = "manager"
                    });
                }
            }
        }
        Attendances.AddRange(attendances);
        SaveChanges();

        // Seed Leave Records
        var leaveTypes = new[] { "Annual", "Sick", "Maternity", "Training", "Hajj", "Compassionate", "Marriage", "Unpaid" };
        var leaves = new List<Leave>();

        for (int i = 0; i < 30; i++)
        {
            var employee = employees[random.Next(employees.Count)];
            var leaveType = leaveTypes[random.Next(leaveTypes.Length)];
            var startLeave = DateTime.UtcNow.AddDays(-random.Next(1, 90));
            var duration = leaveType == "Maternity" ? 90 : random.Next(1, 15);

            leaves.Add(new Leave
            {
                EmployeeId = employee.Id,
                Type = leaveType,
                StartDate = startLeave,
                EndDate = startLeave.AddDays(duration),
                ApprovedBy = "hradmin",
                Notes = $"{leaveType} leave request"
            });
        }
        Leaves.AddRange(leaves);
        SaveChanges();

        // Seed Overtime Records
        var overtimes = new List<Overtime>();
        var overtimeStartDate = DateTime.UtcNow.AddMonths(-3);

        for (int i = 0; i < 100; i++)
        {
            var employee = employees[random.Next(employees.Count)];
            var overtimeDate = overtimeStartDate.AddDays(random.Next(0, 90));
            var overtimeType = random.Next(100) < 85 ? "Regular" : "Holiday";
            var hours = random.Next(1, 5) + (random.NextDouble() * 0.5);

            overtimes.Add(new Overtime
            {
                EmployeeId = employee.Id,
                Date = overtimeDate,
                Hours = (decimal)hours,
                Type = overtimeType,
                ApprovedBy = "manager"
            });
        }
        Overtimes.AddRange(overtimes);
        SaveChanges();
    }
}
