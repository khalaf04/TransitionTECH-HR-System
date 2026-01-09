using System.ComponentModel.DataAnnotations;

namespace TransitionTECH.Core.DTOs;

public class OvertimeDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public string Type { get; set; } = "Regular";
    public string? ApprovedBy { get; set; }
}

public class CreateOvertimeDto
{
    [Required(ErrorMessage = "Employee ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be a positive number")]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Date is required")]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Hours is required")]
    [Range(0.1, 24, ErrorMessage = "Hours must be between 0.1 and 24")]
    public decimal Hours { get; set; }

    [Required(ErrorMessage = "Type is required")]
    public string Type { get; set; } = "Regular";
}
