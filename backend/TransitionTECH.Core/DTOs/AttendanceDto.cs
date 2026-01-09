using System.ComponentModel.DataAnnotations;

namespace TransitionTECH.Core.DTOs;

public class AttendanceDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public DateTime Date { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public string Status { get; set; } = "Present";
    public int LateMinutes { get; set; }
    public string? ApprovedBy { get; set; }
}

public class CreateAttendanceDto
{
    [Required(ErrorMessage = "Employee ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be a positive number")]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Date is required")]
    public DateTime Date { get; set; }

    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public string Status { get; set; } = "Present";

    [Range(0, int.MaxValue, ErrorMessage = "Late minutes cannot be negative")]
    public int LateMinutes { get; set; }
}
