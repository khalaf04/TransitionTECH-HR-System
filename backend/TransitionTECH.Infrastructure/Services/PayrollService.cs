using Microsoft.EntityFrameworkCore;
using TransitionTECH.Core.DTOs;
using TransitionTECH.Core.Models;
using TransitionTECH.Infrastructure.Data;

namespace TransitionTECH.Infrastructure.Services;

public class PayrollService
{
    private readonly HRDbContext _context;
    private readonly SocialSecurityService _socialSecurityService;

    public PayrollService(HRDbContext context, SocialSecurityService socialSecurityService)
    {
        _context = context;
        _socialSecurityService = socialSecurityService;
    }

    public async Task<List<PayrollItemDto>> CalculatePayroll(string month)
    {
        var date = DateTime.Parse(month + "-01");
        var startDate = new DateTime(date.Year, date.Month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var employees = await _context.Employees
            .Where(e => e.Status == "Active")
            .Include(e => e.Overtimes)
            .Include(e => e.Leaves)
            .Include(e => e.Attendances)
            .Include(e => e.Bonuses)
            .Include(e => e.Deductions)
            .ToListAsync();

        var payrollItems = new List<PayrollItemDto>();

        foreach (var emp in employees)
        {
            // 20.1: Update hourly rate calculation - baseSalary / 30 / 8
            var hourlyRate = emp.SalaryBase / 30m / 8m;

            // 20.2: Add social security calculations
            var employeeSS = emp.SocialSecurityEnabled 
                ? _socialSecurityService.CalculateEmployeeContribution(emp.SalaryBase) 
                : 0m;
            var employerSS = emp.SocialSecurityEnabled 
                ? _socialSecurityService.CalculateEmployerContribution(emp.SalaryBase, emp.IsHazardousJob) 
                : 0m;

            // Overtime calculations (using new hourly rate)
            var regularOT = emp.Overtimes
                .Where(o => o.Date >= startDate && o.Date <= endDate && o.Type == "Regular")
                .Sum(o => o.Hours);

            var holidayOT = emp.Overtimes
                .Where(o => o.Date >= startDate && o.Date <= endDate && o.Type == "Holiday")
                .Sum(o => o.Hours);

            var ot125Amount = regularOT * hourlyRate * 1.25m;
            var ot150Amount = holidayOT * hourlyRate * 1.50m;

            // 20.3: Add absence deduction calculation - (baseSalary / 30) * absenceDays
            var absenceDays = emp.Attendances
                .Where(a => a.Date >= startDate && a.Date <= endDate && a.Status == "Absent")
                .Count();
            var absenceDeduction = (emp.SalaryBase / 30m) * absenceDays;

            // 20.4: Add late arrival deduction calculation - (totalLateHours / 2) * (baseSalary / 30)
            var totalLateHours = emp.Attendances
                .Where(a => a.Date >= startDate && a.Date <= endDate)
                .Sum(a => a.LateHours);
            var lateDeduction = (totalLateHours / 2m) * (emp.SalaryBase / 30m);

            // 20.5: Add short leave deduction calculation
            var shortLeaveHours = emp.Leaves
                .Where(l => l.Type == "ShortLeave" && l.StartDate >= startDate && l.StartDate <= endDate && l.Hours.HasValue)
                .Sum(l => l.Hours ?? 0m);
            var extraShortLeaveHours = Math.Max(0, shortLeaveHours - emp.ShortLeaveAllowanceHours);
            var shortLeaveDeduction = (extraShortLeaveHours / 2m) * (emp.SalaryBase / 30m);

            // 20.6: Add bonus aggregation
            var totalBonuses = emp.Bonuses
                .Where(b => b.Month == month)
                .Sum(b => b.Amount);

            // 20.7: Add manual deduction aggregation
            var totalDeductions = emp.Deductions
                .Where(d => d.Month == month)
                .Sum(d => d.Amount);

            // Unpaid leave deductions (kept for backward compatibility)
            var unpaidDays = emp.Leaves
                .Where(l => l.Type == "Unpaid" && l.StartDate <= endDate && l.EndDate >= startDate)
                .Sum(l => (l.EndDate - l.StartDate).Days + 1);
            var unpaidDeductions = unpaidDays * (emp.SalaryBase / 30m);

            var grossPay = emp.SalaryBase + ot125Amount + ot150Amount - unpaidDeductions;

            // 20.8: Update net salary formula
            // Base - EmployeeSS - Absences - Lates - ShortLeaves - Deductions + Bonuses + OTNormal + OTHoliday
            var netSalary = emp.SalaryBase 
                - employeeSS 
                - absenceDeduction 
                - lateDeduction 
                - shortLeaveDeduction 
                - totalDeductions 
                + totalBonuses 
                + ot125Amount 
                + ot150Amount;

            // Create and save Salary record
            var salaryRecord = new Salary
            {
                EmployeeId = emp.Id,
                Month = month,
                Year = date.Year,
                BaseSalary = emp.SalaryBase,
                EmployeeSocialSecurity = employeeSS,
                EmployerSocialSecurity = employerSS,
                OvertimeNormalHours = regularOT,
                OvertimeHolidayHours = holidayOT,
                OvertimeNormalAmount = ot125Amount,
                OvertimeHolidayAmount = ot150Amount,
                AbsenceDays = absenceDays,
                AbsenceDeduction = absenceDeduction,
                LateHours = totalLateHours,
                LateDeduction = lateDeduction,
                ShortLeaveHours = shortLeaveHours,
                ShortLeaveDeduction = shortLeaveDeduction,
                TotalBonuses = totalBonuses,
                TotalDeductions = totalDeductions,
                NetSalary = netSalary,
                CalculatedAt = DateTime.UtcNow
            };

            // Check if salary record already exists for this employee and month
            var existingSalary = await _context.Salaries
                .FirstOrDefaultAsync(s => s.EmployeeId == emp.Id && s.Month == month);

            if (existingSalary != null)
            {
                // Update existing record
                existingSalary.BaseSalary = salaryRecord.BaseSalary;
                existingSalary.EmployeeSocialSecurity = salaryRecord.EmployeeSocialSecurity;
                existingSalary.EmployerSocialSecurity = salaryRecord.EmployerSocialSecurity;
                existingSalary.OvertimeNormalHours = salaryRecord.OvertimeNormalHours;
                existingSalary.OvertimeHolidayHours = salaryRecord.OvertimeHolidayHours;
                existingSalary.OvertimeNormalAmount = salaryRecord.OvertimeNormalAmount;
                existingSalary.OvertimeHolidayAmount = salaryRecord.OvertimeHolidayAmount;
                existingSalary.AbsenceDays = salaryRecord.AbsenceDays;
                existingSalary.AbsenceDeduction = salaryRecord.AbsenceDeduction;
                existingSalary.LateHours = salaryRecord.LateHours;
                existingSalary.LateDeduction = salaryRecord.LateDeduction;
                existingSalary.ShortLeaveHours = salaryRecord.ShortLeaveHours;
                existingSalary.ShortLeaveDeduction = salaryRecord.ShortLeaveDeduction;
                existingSalary.TotalBonuses = salaryRecord.TotalBonuses;
                existingSalary.TotalDeductions = salaryRecord.TotalDeductions;
                existingSalary.NetSalary = salaryRecord.NetSalary;
                existingSalary.CalculatedAt = salaryRecord.CalculatedAt;
            }
            else
            {
                // Add new record
                _context.Salaries.Add(salaryRecord);
            }

            payrollItems.Add(new PayrollItemDto
            {
                EmployeeId = emp.Id,
                EmployeeName = $"{emp.FirstName} {emp.LastName}",
                Month = month,
                BaseSalary = emp.SalaryBase,
                EmployeeSocialSecurity = employeeSS,
                EmployerSocialSecurity = employerSS,
                RegularOTHours = regularOT,
                HolidayOTHours = holidayOT,
                OT125Amount = ot125Amount,
                OT150Amount = ot150Amount,
                AbsenceDays = absenceDays,
                AbsenceDeduction = absenceDeduction,
                LateHours = totalLateHours,
                LateDeduction = lateDeduction,
                ShortLeaveHours = shortLeaveHours,
                ShortLeaveDeduction = shortLeaveDeduction,
                TotalBonuses = totalBonuses,
                TotalDeductions = totalDeductions,
                UnpaidDeductions = unpaidDeductions,
                GrossPay = grossPay,
                NetSalary = netSalary
            });
        }

        // Save all salary records to database
        await _context.SaveChangesAsync();

        return payrollItems;
    }

    public async Task<PayrollItemDto?> GetEmployeeSalaryDetail(int employeeId, string month)
    {
        var date = DateTime.Parse(month + "-01");
        var startDate = new DateTime(date.Year, date.Month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var employee = await _context.Employees
            .Where(e => e.Id == employeeId && e.Status == "Active")
            .Include(e => e.Overtimes)
            .Include(e => e.Leaves)
            .Include(e => e.Attendances)
            .Include(e => e.Bonuses)
            .Include(e => e.Deductions)
            .FirstOrDefaultAsync();

        if (employee == null)
            return null;

        // Calculate hourly rate - baseSalary / 30 / 8
        var hourlyRate = employee.SalaryBase / 30m / 8m;

        // Social security calculations
        var employeeSS = employee.SocialSecurityEnabled 
            ? _socialSecurityService.CalculateEmployeeContribution(employee.SalaryBase) 
            : 0m;
        var employerSS = employee.SocialSecurityEnabled 
            ? _socialSecurityService.CalculateEmployerContribution(employee.SalaryBase, employee.IsHazardousJob) 
            : 0m;

        // Overtime calculations
        var regularOT = employee.Overtimes
            .Where(o => o.Date >= startDate && o.Date <= endDate && o.Type == "Regular")
            .Sum(o => o.Hours);

        var holidayOT = employee.Overtimes
            .Where(o => o.Date >= startDate && o.Date <= endDate && o.Type == "Holiday")
            .Sum(o => o.Hours);

        var ot125Amount = regularOT * hourlyRate * 1.25m;
        var ot150Amount = holidayOT * hourlyRate * 1.50m;

        // Absence deduction calculation
        var absenceDays = employee.Attendances
            .Where(a => a.Date >= startDate && a.Date <= endDate && a.Status == "Absent")
            .Count();
        var absenceDeduction = (employee.SalaryBase / 30m) * absenceDays;

        // Late arrival deduction calculation
        var totalLateHours = employee.Attendances
            .Where(a => a.Date >= startDate && a.Date <= endDate)
            .Sum(a => a.LateHours);
        var lateDeduction = (totalLateHours / 2m) * (employee.SalaryBase / 30m);

        // Short leave deduction calculation
        var shortLeaveHours = employee.Leaves
            .Where(l => l.Type == "ShortLeave" && l.StartDate >= startDate && l.StartDate <= endDate && l.Hours.HasValue)
            .Sum(l => l.Hours ?? 0m);
        var extraShortLeaveHours = Math.Max(0, shortLeaveHours - employee.ShortLeaveAllowanceHours);
        var shortLeaveDeduction = (extraShortLeaveHours / 2m) * (employee.SalaryBase / 30m);

        // Bonus aggregation
        var totalBonuses = employee.Bonuses
            .Where(b => b.Month == month)
            .Sum(b => b.Amount);

        // Manual deduction aggregation
        var totalDeductions = employee.Deductions
            .Where(d => d.Month == month)
            .Sum(d => d.Amount);

        // Unpaid leave deductions
        var unpaidDays = employee.Leaves
            .Where(l => l.Type == "Unpaid" && l.StartDate <= endDate && l.EndDate >= startDate)
            .Sum(l => (l.EndDate - l.StartDate).Days + 1);
        var unpaidDeductions = unpaidDays * (employee.SalaryBase / 30m);

        var grossPay = employee.SalaryBase + ot125Amount + ot150Amount - unpaidDeductions;

        // Net salary formula
        var netSalary = employee.SalaryBase 
            - employeeSS 
            - absenceDeduction 
            - lateDeduction 
            - shortLeaveDeduction 
            - totalDeductions 
            + totalBonuses 
            + ot125Amount 
            + ot150Amount;

        // Create or update Salary record
        var salaryRecord = new Salary
        {
            EmployeeId = employee.Id,
            Month = month,
            Year = date.Year,
            BaseSalary = employee.SalaryBase,
            EmployeeSocialSecurity = employeeSS,
            EmployerSocialSecurity = employerSS,
            OvertimeNormalHours = regularOT,
            OvertimeHolidayHours = holidayOT,
            OvertimeNormalAmount = ot125Amount,
            OvertimeHolidayAmount = ot150Amount,
            AbsenceDays = absenceDays,
            AbsenceDeduction = absenceDeduction,
            LateHours = totalLateHours,
            LateDeduction = lateDeduction,
            ShortLeaveHours = shortLeaveHours,
            ShortLeaveDeduction = shortLeaveDeduction,
            TotalBonuses = totalBonuses,
            TotalDeductions = totalDeductions,
            NetSalary = netSalary,
            CalculatedAt = DateTime.UtcNow
        };

        var existingSalary = await _context.Salaries
            .FirstOrDefaultAsync(s => s.EmployeeId == employee.Id && s.Month == month);

        if (existingSalary != null)
        {
            // Update existing record
            existingSalary.BaseSalary = salaryRecord.BaseSalary;
            existingSalary.EmployeeSocialSecurity = salaryRecord.EmployeeSocialSecurity;
            existingSalary.EmployerSocialSecurity = salaryRecord.EmployerSocialSecurity;
            existingSalary.OvertimeNormalHours = salaryRecord.OvertimeNormalHours;
            existingSalary.OvertimeHolidayHours = salaryRecord.OvertimeHolidayHours;
            existingSalary.OvertimeNormalAmount = salaryRecord.OvertimeNormalAmount;
            existingSalary.OvertimeHolidayAmount = salaryRecord.OvertimeHolidayAmount;
            existingSalary.AbsenceDays = salaryRecord.AbsenceDays;
            existingSalary.AbsenceDeduction = salaryRecord.AbsenceDeduction;
            existingSalary.LateHours = salaryRecord.LateHours;
            existingSalary.LateDeduction = salaryRecord.LateDeduction;
            existingSalary.ShortLeaveHours = salaryRecord.ShortLeaveHours;
            existingSalary.ShortLeaveDeduction = salaryRecord.ShortLeaveDeduction;
            existingSalary.TotalBonuses = salaryRecord.TotalBonuses;
            existingSalary.TotalDeductions = salaryRecord.TotalDeductions;
            existingSalary.NetSalary = salaryRecord.NetSalary;
            existingSalary.CalculatedAt = salaryRecord.CalculatedAt;
        }
        else
        {
            // Add new record
            _context.Salaries.Add(salaryRecord);
        }

        await _context.SaveChangesAsync();

        return new PayrollItemDto
        {
            EmployeeId = employee.Id,
            EmployeeName = $"{employee.FirstName} {employee.LastName}",
            Month = month,
            BaseSalary = employee.SalaryBase,
            EmployeeSocialSecurity = employeeSS,
            EmployerSocialSecurity = employerSS,
            RegularOTHours = regularOT,
            HolidayOTHours = holidayOT,
            OT125Amount = ot125Amount,
            OT150Amount = ot150Amount,
            AbsenceDays = absenceDays,
            AbsenceDeduction = absenceDeduction,
            LateHours = totalLateHours,
            LateDeduction = lateDeduction,
            ShortLeaveHours = shortLeaveHours,
            ShortLeaveDeduction = shortLeaveDeduction,
            TotalBonuses = totalBonuses,
            TotalDeductions = totalDeductions,
            UnpaidDeductions = unpaidDeductions,
            GrossPay = grossPay,
            NetSalary = netSalary
        };
    }
}
