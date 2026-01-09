namespace TransitionTECH.Core.DTOs;

public class PayrollItemDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Month { get; set; } = string.Empty;
    public decimal BaseSalary { get; set; }
    public decimal EmployeeSocialSecurity { get; set; }
    public decimal EmployerSocialSecurity { get; set; }
    public decimal RegularOTHours { get; set; }
    public decimal HolidayOTHours { get; set; }
    public decimal OT125Amount { get; set; }
    public decimal OT150Amount { get; set; }
    public int AbsenceDays { get; set; }
    public decimal AbsenceDeduction { get; set; }
    public decimal LateHours { get; set; }
    public decimal LateDeduction { get; set; }
    public decimal ShortLeaveHours { get; set; }
    public decimal ShortLeaveDeduction { get; set; }
    public decimal TotalBonuses { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal UnpaidDeductions { get; set; }
    public decimal GrossPay { get; set; }
    public decimal NetSalary { get; set; }
    public string? Notes { get; set; }
}
