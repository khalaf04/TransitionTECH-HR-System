using System.ComponentModel.DataAnnotations;

namespace TransitionTECH.Core.DTOs;

public class DeductionDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public DateTime Date { get; set; }
    public string Month { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateDeductionDto
{
    [Required(ErrorMessage = "Employee ID is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be a positive number")]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, 100000, ErrorMessage = "Amount must be between 0.01 and 100,000")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Type is required")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Type must be between 2 and 200 characters")]
    public string Type { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
    public string? Reason { get; set; }

    [Required(ErrorMessage = "Date is required")]
    public DateTime Date { get; set; }
}
