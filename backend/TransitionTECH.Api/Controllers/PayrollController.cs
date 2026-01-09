using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using TransitionTECH.Core.DTOs;
using TransitionTECH.Infrastructure.Services;

namespace TransitionTECH.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "HRAdmin,PayrollOfficer")]
public class PayrollController : ControllerBase
{
    private readonly PayrollService _payrollService;

    public PayrollController(PayrollService payrollService)
    {
        _payrollService = payrollService;
    }

    [HttpGet("preview")]
    public async Task<ActionResult<List<PayrollItemDto>>> Preview([FromQuery] string month)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(month))
                return BadRequest(new { error = "Month parameter is required (format: YYYY-MM)" });

            var items = await _payrollService.CalculatePayroll(month);
            return Ok(items);
        }
        catch (FormatException)
        {
            return BadRequest(new { error = "Invalid month format. Use YYYY-MM format (e.g., 2024-11)" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to calculate payroll", details = ex.Message });
        }
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] string month)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(month))
                return BadRequest(new { error = "Month parameter is required (format: YYYY-MM)" });

            var items = await _payrollService.CalculatePayroll(month);

            var csv = new StringBuilder();
            // Add UTF-8 BOM for proper encoding of Arabic names in Excel
            csv.Append('\uFEFF');
            csv.AppendLine("Employee ID,Employee Name,Month,Base Salary,Employee SS,Employer SS,Regular OT Hours,Holiday OT Hours,OT 125% Amount,OT 150% Amount,Absence Days,Absence Deduction,Late Hours,Late Deduction,Short Leave Hours,Short Leave Deduction,Bonuses,Manual Deductions,Unpaid Deductions,Gross Pay,Net Salary");

            foreach (var item in items)
            {
                csv.AppendLine($"{item.EmployeeId},{EscapeCsvField(item.EmployeeName)},{item.Month},{item.BaseSalary:F2},{item.EmployeeSocialSecurity:F2},{item.EmployerSocialSecurity:F2},{item.RegularOTHours:F2},{item.HolidayOTHours:F2},{item.OT125Amount:F2},{item.OT150Amount:F2},{item.AbsenceDays},{item.AbsenceDeduction:F2},{item.LateHours:F2},{item.LateDeduction:F2},{item.ShortLeaveHours:F2},{item.ShortLeaveDeduction:F2},{item.TotalBonuses:F2},{item.TotalDeductions:F2},{item.UnpaidDeductions:F2},{item.GrossPay:F2},{item.NetSalary:F2}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv; charset=utf-8", $"payroll_{month}.csv");
        }
        catch (FormatException)
        {
            return BadRequest(new { error = "Invalid month format. Use YYYY-MM format (e.g., 2024-11)" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to export payroll", details = ex.Message });
        }
    }

    [HttpGet("{employeeId}")]
    public async Task<ActionResult<PayrollItemDto>> GetEmployeeSalary(int employeeId, [FromQuery] string month)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(month))
                return BadRequest(new { error = "Month parameter is required (format: YYYY-MM)" });

            var salaryDetail = await _payrollService.GetEmployeeSalaryDetail(employeeId, month);
            
            if (salaryDetail == null)
                return NotFound(new { error = $"Employee with ID {employeeId} not found or is not active" });

            return Ok(salaryDetail);
        }
        catch (FormatException)
        {
            return BadRequest(new { error = "Invalid month format. Use YYYY-MM format (e.g., 2024-11)" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to retrieve employee salary details", details = ex.Message });
        }
    }

    private static string EscapeCsvField(string field)
    {
        if (string.IsNullOrEmpty(field))
            return field;

        // If field contains comma, quote, or newline, wrap it in quotes and escape internal quotes
        if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }

        return field;
    }
}
