namespace TransitionTECH.Core.Models;

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public decimal SalaryBase { get; set; }
    public DateTime StartDate { get; set; }
    public string Status { get; set; } = "Active";
    public string? PhoneNumber { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public bool SocialSecurityEnabled { get; set; } = true;
    public bool IsHazardousJob { get; set; } = false;
    public int ShortLeaveAllowanceHours { get; set; } = 4;

    public Department? Department { get; set; }
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<Leave> Leaves { get; set; } = new List<Leave>();
    public ICollection<Overtime> Overtimes { get; set; } = new List<Overtime>();
    public ICollection<Salary> Salaries { get; set; } = new List<Salary>();
    public ICollection<Bonus> Bonuses { get; set; } = new List<Bonus>();
    public ICollection<Deduction> Deductions { get; set; } = new List<Deduction>();
}
