using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransitionTECH.Core.DTOs;
using TransitionTECH.Core.Models;
using TransitionTECH.Infrastructure.Data;

namespace TransitionTECH.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly HRDbContext _context;

    public EmployeesController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeDto>>> GetAll()
    {
        var employees = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Attendances)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Role = e.Role,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : null,
                SalaryBase = e.SalaryBase,
                StartDate = e.StartDate,
                Status = e.Status,
                PhoneNumber = e.PhoneNumber,
                Address1 = e.Address1,
                Address2 = e.Address2,
                SocialSecurityEnabled = e.SocialSecurityEnabled,
                IsHazardousJob = e.IsHazardousJob,
                ShortLeaveAllowanceHours = e.ShortLeaveAllowanceHours,
                AbsentDays = e.Attendances.Count(a => a.Status == "Absent"),
                LateDays = e.Attendances.Count(a => a.LateMinutes > 0)
            })
            .ToListAsync();

        return Ok(employees);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDto>> GetById(int id)
    {
        var employee = await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Attendances)
            .Where(e => e.Id == id)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Role = e.Role,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : null,
                SalaryBase = e.SalaryBase,
                StartDate = e.StartDate,
                Status = e.Status,
                PhoneNumber = e.PhoneNumber,
                Address1 = e.Address1,
                Address2 = e.Address2,
                SocialSecurityEnabled = e.SocialSecurityEnabled,
                IsHazardousJob = e.IsHazardousJob,
                ShortLeaveAllowanceHours = e.ShortLeaveAllowanceHours,
                AbsentDays = e.Attendances.Count(a => a.Status == "Absent"),
                LateDays = e.Attendances.Count(a => a.LateMinutes > 0)
            })
            .FirstOrDefaultAsync();

        if (employee == null) return NotFound(new { error = "Employee not found" });
        return Ok(employee);
    }

    [HttpPost]
    [Authorize(Roles = "HRAdmin")]
    public async Task<ActionResult<EmployeeDto>> Create(CreateEmployeeDto dto)
    {
        try
        {
            var employee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Role = dto.Role,
                DepartmentId = dto.DepartmentId,
                SalaryBase = dto.SalaryBase,
                StartDate = dto.StartDate,
                PhoneNumber = dto.PhoneNumber,
                Address1 = dto.Address1,
                Address2 = dto.Address2,
                SocialSecurityEnabled = dto.SocialSecurityEnabled,
                IsHazardousJob = dto.IsHazardousJob,
                ShortLeaveAllowanceHours = dto.ShortLeaveAllowanceHours,
                Status = "Active"
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to create employee. Please check if the email already exists." });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HRAdmin")]
    public async Task<IActionResult> Update(int id, CreateEmployeeDto dto)
    {
        try
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound(new { error = "Employee not found" });

            employee.FirstName = dto.FirstName;
            employee.LastName = dto.LastName;
            employee.Email = dto.Email;
            employee.Role = dto.Role;
            employee.DepartmentId = dto.DepartmentId;
            employee.SalaryBase = dto.SalaryBase;
            employee.StartDate = dto.StartDate;
            employee.PhoneNumber = dto.PhoneNumber;
            employee.Address1 = dto.Address1;
            employee.Address2 = dto.Address2;
            employee.SocialSecurityEnabled = dto.SocialSecurityEnabled;
            employee.IsHazardousJob = dto.IsHazardousJob;
            employee.ShortLeaveAllowanceHours = dto.ShortLeaveAllowanceHours;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to update employee. Please check if the email already exists." });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "HRAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound(new { error = "Employee not found" });

            employee.Status = "Inactive";
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to deactivate employee" });
        }
    }
}
