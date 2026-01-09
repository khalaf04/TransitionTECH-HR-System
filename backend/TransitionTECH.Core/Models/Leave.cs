namespace TransitionTECH.Core.Models;

public class Leave
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string Type { get; set; } = string.Empty; // Annual/Sick/Maternity/Training/Hajj/Compassionate/Marriage/Unpaid/ShortLeave
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal? Hours { get; set; } // For short leaves (in hours)
    public string? ApprovedBy { get; set; }
    public string? Notes { get; set; }

    public Employee Employee { get; set; } = null!;
}
