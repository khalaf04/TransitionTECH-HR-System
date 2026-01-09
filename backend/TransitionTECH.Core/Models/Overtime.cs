namespace TransitionTECH.Core.Models;

public class Overtime
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public string Type { get; set; } = "Regular"; // Regular/Holiday
    public string? ApprovedBy { get; set; }

    public Employee Employee { get; set; } = null!;
}
