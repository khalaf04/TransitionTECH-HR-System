using System.ComponentModel.DataAnnotations;

namespace TransitionTECH.Core.DTOs;

public class EmployeeDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public decimal SalaryBase { get; set; }
    public DateTime StartDate { get; set; }
    public string Status { get; set; } = "Active";
    public string? PhoneNumber { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public bool SocialSecurityEnabled { get; set; } = true;
    public bool IsHazardousJob { get; set; } = false;
    public int ShortLeaveAllowanceHours { get; set; } = 4;
    public int AbsentDays { get; set; }
    public int LateDays { get; set; }
}

public class CreateEmployeeDto
{
    [Required(ErrorMessage = "First name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 100 characters")]
    [RegularExpression(@"^[a-zA-Z\s\u0600-\u06FF]+$", ErrorMessage = "First name can only contain letters and spaces")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 100 characters")]
    [RegularExpression(@"^[a-zA-Z\s\u0600-\u06FF]+$", ErrorMessage = "Last name can only contain letters and spaces")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required")]
    [RegularExpression(@"^(HRAdmin|PayrollOfficer|Manager|Employee)$", ErrorMessage = "Invalid role. Must be HRAdmin, PayrollOfficer, Manager, or Employee")]
    public string Role { get; set; } = string.Empty;

    public int? DepartmentId { get; set; }

    [Required(ErrorMessage = "Base salary is required")]
    [Range(0, 1000000, ErrorMessage = "Salary must be between 0 and 1,000,000")]
    public decimal SalaryBase { get; set; }

    [Required(ErrorMessage = "Start date is required")]
    public DateTime StartDate { get; set; }

    [Phone(ErrorMessage = "Invalid phone number format")]
    public string? PhoneNumber { get; set; }

    public string? Address1 { get; set; }
    public string? Address2 { get; set; }

    public bool SocialSecurityEnabled { get; set; } = true;
    public bool IsHazardousJob { get; set; } = false;

    [Range(0, 24, ErrorMessage = "Short leave allowance must be between 0 and 24 hours")]
    public int ShortLeaveAllowanceHours { get; set; } = 4;
}
