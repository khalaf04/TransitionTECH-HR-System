namespace TransitionTECH.Core.Models;

public class Attendance
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime Date { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public string Status { get; set; } = "Present"; // Present/Absent/Late/Holiday
    public int LateMinutes { get; set; }
    public decimal LateHours { get; set; } // Calculated as LateMinutes / 60
    public string? ApprovedBy { get; set; }

    public Employee Employee { get; set; } = null!;
}
