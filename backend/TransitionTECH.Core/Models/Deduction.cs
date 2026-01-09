namespace TransitionTECH.Core.Models;

public class Deduction
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public DateTime Date { get; set; }
    public string Month { get; set; } = string.Empty; // YYYY-MM format
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Employee Employee { get; set; } = null!;
}
