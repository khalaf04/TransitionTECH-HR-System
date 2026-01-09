using Microsoft.EntityFrameworkCore;
using TransitionTECH.Core.Models;
using TransitionTECH.Infrastructure.Data;
using TransitionTECH.Infrastructure.Services;
using Xunit;

namespace TransitionTECH.Infrastructure.Tests.Services;

public class PayrollServiceTests : IDisposable
{
    private readonly HRDbContext _context;
    private readonly PayrollService _payrollService;
    private readonly SocialSecurityService _socialSecurityService;

    public PayrollServiceTests()
    {
        var options = new DbContextOptionsBuilder<HRDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new HRDbContext(options);
        _socialSecurityService = new SocialSecurityService();
        _payrollService = new PayrollService(_context, _socialSecurityService);

        SeedTestData();
    }

    private void SeedTestData()
    {
        // Create test department
        var department = new Department
        {
            Id = 1,
            Name = "Test Department",
            Manager = "Test Manager",
            CreatedAt = DateTime.UtcNow
        };
        _context.Departments.Add(department);

        // Create test employee
        var employee = new Employee
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@test.com",
            Role = "Employee",
            DepartmentId = 1,
            SalaryBase = 3000m,
            StartDate = DateTime.UtcNow.AddYears(-1),
            Status = "Active",
            SocialSecurityEnabled = true,
            IsHazardousJob = false,
            ShortLeaveAllowanceHours = 4
        };
        _context.Employees.Add(employee);

        _context.SaveChanges();
    }

    [Fact]
    public async Task AbsenceDeduction_ShouldCalculateCorrectly()
    {
        // Arrange
        var month = DateTime.UtcNow.ToString("yyyy-MM");
        var employee = _context.Employees.First();
        
        // Add 3 absence days
        for (int i = 1; i <= 3; i++)
        {
            _context.Attendances.Add(new Attendance
            {
                EmployeeId = employee.Id,
                Date = DateTime.Parse($"{month}-{i:D2}"),
                Status = "Absent",
                LateMinutes = 0,
                LateHours = 0
            });
        }
        _context.SaveChanges();

        // Act
        var result = await _payrollService.CalculatePayroll(month);

        // Assert
        var payrollItem = result.First();
        var expectedDeduction = (employee.SalaryBase / 30) * 3; // (3000 / 30) * 3 = 300
        Assert.Equal(3, payrollItem.AbsenceDays);
        Assert.Equal(expectedDeduction, payrollItem.AbsenceDeduction);
    }

    [Fact]
    public async Task LateDeduction_ShouldCalculateCorrectly()
    {
        // Arrange
        var month = DateTime.UtcNow.ToString("yyyy-MM");
        var employee = _context.Employees.First();
        
        // Add late arrivals: 2 hours total (120 minutes)
        _context.Attendances.Add(new Attendance
        {
            EmployeeId = employee.Id,
            Date = DateTime.Parse($"{month}-01"),
            CheckIn = DateTime.Parse($"{month}-01 09:00:00"),
            CheckOut = DateTime.Parse($"{month}-01 17:30:00"),
            Status = "Late",
            LateMinutes = 60,
            LateHours = 1m
        });
        _context.Attendances.Add(new Attendance
        {
            EmployeeId = employee.Id,
            Date = DateTime.Parse($"{month}-02"),
            CheckIn = DateTime.Parse($"{month}-02 09:00:00"),
            CheckOut = DateTime.Parse($"{month}-02 17:30:00"),
            Status = "Late",
            LateMinutes = 60,
            LateHours = 1m
        });
        _context.SaveChanges();

        // Act
        var result = await _payrollService.CalculatePayroll(month);

        // Assert
        var payrollItem = result.First();
        var dailyRate = employee.SalaryBase / 30; // 3000 / 30 = 100
        var expectedDeduction = (2m / 2) * dailyRate; // (2 hours / 2) * 100 = 100
        Assert.Equal(2m, payrollItem.LateHours);
        Assert.Equal(expectedDeduction, payrollItem.LateDeduction);
    }

    [Fact]
    public async Task ShortLeaveDeduction_WithinAllowance_ShouldNotDeduct()
    {
        // Arrange
        var month = DateTime.UtcNow.ToString("yyyy-MM");
        var employee = _context.Employees.First();
        
        // Add 4 hours short leave (within allowance)
        _context.Leaves.Add(new Leave
        {
            EmployeeId = employee.Id,
            Type = "ShortLeave",
            StartDate = DateTime.Parse($"{month}-01"),
            EndDate = DateTime.Parse($"{month}-01"),
            Hours = 4m,
            ApprovedBy = "Manager"
        });
        _context.SaveChanges();

        // Act
        var result = await _payrollService.CalculatePayroll(month);

        // Assert
        var payrollItem = result.First();
        Assert.Equal(4m, payrollItem.ShortLeaveHours);
        Assert.Equal(0m, payrollItem.ShortLeaveDeduction); // No deduction within allowance
    }

    [Fact]
    public async Task ShortLeaveDeduction_ExceedsAllowance_ShouldDeductExtraHours()
    {
        // Arrange
        var month = DateTime.UtcNow.ToString("yyyy-MM");
        var employee = _context.Employees.First();
        
        // Add 8 hours short leave (4 hours over allowance)
        _context.Leaves.Add(new Leave
        {
            EmployeeId = employee.Id,
            Type = "ShortLeave",
            StartDate = DateTime.Parse($"{month}-01"),
            EndDate = DateTime.Parse($"{month}-01"),
            Hours = 8m,
            ApprovedBy = "Manager"
        });
        _context.SaveChanges();

        // Act
        var result = await _payrollService.CalculatePayroll(month);

        // Assert
        var payrollItem = result.First();
        var dailyRate = employee.SalaryBase / 30; // 3000 / 30 = 100
        var extraHours = 8m - 4m; // 4 hours over allowance
        var expectedDeduction = (extraHours / 2) * dailyRate; // (4 / 2) * 100 = 200
        Assert.Equal(8m, payrollItem.ShortLeaveHours);
        Assert.Equal(expectedDeduction, payrollItem.ShortLeaveDeduction);
    }

    [Fact]
    public async Task AllDeductions_ZeroValues_ShouldReturnZero()
    {
        // Arrange
        var month = DateTime.UtcNow.ToString("yyyy-MM");

        // Act
        var result = await _payrollService.CalculatePayroll(month);

        // Assert
        var payrollItem = result.First();
        Assert.Equal(0, payrollItem.AbsenceDays);
        Assert.Equal(0m, payrollItem.AbsenceDeduction);
        Assert.Equal(0m, payrollItem.LateHours);
        Assert.Equal(0m, payrollItem.LateDeduction);
        Assert.Equal(0m, payrollItem.ShortLeaveHours);
        Assert.Equal(0m, payrollItem.ShortLeaveDeduction);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
