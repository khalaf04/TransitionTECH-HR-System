using System.ComponentModel.DataAnnotations;

namespace TransitionTECH.Core.DTOs;

public class LeaveDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? ApprovedBy { get; set; }
    public string? Notes { get; set; }
}

public class CreateLeaveDto
{
    [Required(ErrorMessage = "Employee ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be a positive number")]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Leave type is required")]
    public string Type { get; set; } = string.Empty;

    [Required(ErrorMessage = "Start date is required")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "End date is required")]
    public DateTime EndDate { get; set; }

    public string? Notes { get; set; }
}
