namespace TransitionTECH.Core.Models;

public class Salary
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string Month { get; set; } = string.Empty; // YYYY-MM format
    public int Year { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal EmployeeSocialSecurity { get; set; }
    public decimal EmployerSocialSecurity { get; set; }
    public decimal OvertimeNormalHours { get; set; }
    public decimal OvertimeHolidayHours { get; set; }
    public decimal OvertimeNormalAmount { get; set; }
    public decimal OvertimeHolidayAmount { get; set; }
    public int AbsenceDays { get; set; }
    public decimal AbsenceDeduction { get; set; }
    public decimal LateHours { get; set; }
    public decimal LateDeduction { get; set; }
    public decimal ShortLeaveHours { get; set; }
    public decimal ShortLeaveDeduction { get; set; }
    public decimal TotalBonuses { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }
    public DateTime CalculatedAt { get; set; }

    public Employee Employee { get; set; } = null!;
}
