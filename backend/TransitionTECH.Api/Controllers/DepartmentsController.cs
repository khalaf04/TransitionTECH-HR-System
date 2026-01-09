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
public class DepartmentsController : ControllerBase
{
    private readonly HRDbContext _context;

    public DepartmentsController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<DepartmentDto>>> GetAll()
    {
        var departments = await _context.Departments
            .Include(d => d.Employees)
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Manager = d.Manager,
                CreatedAt = d.CreatedAt,
                EmployeeCount = d.Employees.Count
            })
            .ToListAsync();

        return Ok(departments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DepartmentDto>> GetById(int id)
    {
        var department = await _context.Departments
            .Include(d => d.Employees)
            .Where(d => d.Id == id)
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Manager = d.Manager,
                CreatedAt = d.CreatedAt,
                EmployeeCount = d.Employees.Count
            })
            .FirstOrDefaultAsync();

        if (department == null) return NotFound(new { error = "Department not found" });
        return Ok(department);
    }

    [HttpGet("{id}/employees")]
    public async Task<ActionResult<List<EmployeeDto>>> GetEmployees(int id)
    {
        var employees = await _context.Employees
            .Where(e => e.DepartmentId == id)
            .Include(e => e.Attendances)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Role = e.Role,
                DepartmentId = e.DepartmentId,
                SalaryBase = e.SalaryBase,
                StartDate = e.StartDate,
                Status = e.Status,
                AbsentDays = e.Attendances.Count(a => a.Status == "Absent"),
                LateDays = e.Attendances.Count(a => a.LateMinutes > 0)
            })
            .ToListAsync();

        return Ok(employees);
    }

    [HttpPost]
    [Authorize(Roles = "HRAdmin")]
    public async Task<ActionResult<DepartmentDto>> Create(CreateDepartmentDto dto)
    {
        try
        {
            var department = new Department
            {
                Name = dto.Name,
                Manager = dto.Manager,
                CreatedAt = DateTime.UtcNow
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to create department" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HRAdmin")]
    public async Task<IActionResult> Update(int id, CreateDepartmentDto dto)
    {
        try
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return NotFound(new { error = "Department not found" });

            department.Name = dto.Name;
            department.Manager = dto.Manager;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to update department" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "HRAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null) return NotFound(new { error = "Department not found" });

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to delete department" });
        }
    }
}
