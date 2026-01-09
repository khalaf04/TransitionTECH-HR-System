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
public class DeductionController : ControllerBase
{
    private readonly HRDbContext _context;

    public DeductionController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<DeductionDto>>> GetAll([FromQuery] int? employeeId, [FromQuery] string? month)
    {
        var query = _context.Deductions.Include(d => d.Employee).AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(d => d.EmployeeId == employeeId.Value);

        if (!string.IsNullOrEmpty(month))
            query = query.Where(d => d.Month == month);

        var deductions = await query
            .Select(d => new DeductionDto
            {
                Id = d.Id,
                EmployeeId = d.EmployeeId,
                EmployeeName = $"{d.Employee.FirstName} {d.Employee.LastName}",
                Amount = d.Amount,
                Type = d.Type,
                Reason = d.Reason,
                Date = d.Date,
                Month = d.Month,
                CreatedBy = d.CreatedBy,
                CreatedAt = d.CreatedAt
            })
            .OrderByDescending(d => d.Date)
            .ToListAsync();

        return Ok(deductions);
    }

    [HttpPost]
    [Authorize(Roles = "HRAdmin")]
    public async Task<ActionResult<DeductionDto>> Create(CreateDeductionDto dto)
    {
        try
        {
            // Verify employee exists
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists)
                return NotFound(new { error = "Employee not found" });

            // Calculate month from date (YYYY-MM format)
            var month = dto.Date.ToString("yyyy-MM");

            var deduction = new Deduction
            {
                EmployeeId = dto.EmployeeId,
                Amount = dto.Amount,
                Type = dto.Type,
                Reason = dto.Reason,
                Date = dto.Date,
                Month = month,
                CreatedBy = User.Identity?.Name ?? "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Deductions.Add(deduction);
            await _context.SaveChangesAsync();

            // Load employee for response
            var employee = await _context.Employees.FindAsync(dto.EmployeeId);
            var deductionDto = new DeductionDto
            {
                Id = deduction.Id,
                EmployeeId = deduction.EmployeeId,
                EmployeeName = $"{employee!.FirstName} {employee.LastName}",
                Amount = deduction.Amount,
                Type = deduction.Type,
                Reason = deduction.Reason,
                Date = deduction.Date,
                Month = deduction.Month,
                CreatedBy = deduction.CreatedBy,
                CreatedAt = deduction.CreatedAt
            };

            return CreatedAtAction(nameof(GetAll), new { id = deduction.Id }, deductionDto);
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new { error = "Failed to create deduction", details = ex.InnerException?.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HRAdmin")]
    public async Task<IActionResult> Update(int id, CreateDeductionDto dto)
    {
        try
        {
            var deduction = await _context.Deductions.FindAsync(id);
            if (deduction == null) 
                return NotFound(new { error = "Deduction not found" });

            // Verify employee exists
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists)
                return NotFound(new { error = "Employee not found" });

            // Calculate month from date (YYYY-MM format)
            var month = dto.Date.ToString("yyyy-MM");

            deduction.EmployeeId = dto.EmployeeId;
            deduction.Amount = dto.Amount;
            deduction.Type = dto.Type;
            deduction.Reason = dto.Reason;
            deduction.Date = dto.Date;
            deduction.Month = month;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new { error = "Failed to update deduction", details = ex.InnerException?.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "HRAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deduction = await _context.Deductions.FindAsync(id);
            if (deduction == null)
                return NotFound(new { error = "Deduction not found" });

            _context.Deductions.Remove(deduction);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new { error = "Failed to delete deduction", details = ex.InnerException?.Message });
        }
    }
}
