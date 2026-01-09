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
public class BonusController : ControllerBase
{
    private readonly HRDbContext _context;

    public BonusController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<BonusDto>>> GetAll([FromQuery] int? employeeId, [FromQuery] string? month)
    {
        var query = _context.Bonuses.Include(b => b.Employee).AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(b => b.EmployeeId == employeeId.Value);

        if (!string.IsNullOrEmpty(month))
            query = query.Where(b => b.Month == month);

        var bonuses = await query
            .Select(b => new BonusDto
            {
                Id = b.Id,
                EmployeeId = b.EmployeeId,
                EmployeeName = $"{b.Employee.FirstName} {b.Employee.LastName}",
                Amount = b.Amount,
                Reason = b.Reason,
                Date = b.Date,
                Month = b.Month,
                CreatedBy = b.CreatedBy,
                CreatedAt = b.CreatedAt
            })
            .OrderByDescending(b => b.Date)
            .ToListAsync();

        return Ok(bonuses);
    }

    [HttpPost]
    [Authorize(Roles = "HRAdmin")]
    public async Task<ActionResult<BonusDto>> Create(CreateBonusDto dto)
    {
        try
        {
            // Verify employee exists
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists)
                return NotFound(new { error = "Employee not found" });

            // Calculate month from date (YYYY-MM format)
            var month = dto.Date.ToString("yyyy-MM");

            var bonus = new Bonus
            {
                EmployeeId = dto.EmployeeId,
                Amount = dto.Amount,
                Reason = dto.Reason,
                Date = dto.Date,
                Month = month,
                CreatedBy = User.Identity?.Name ?? "System",
                CreatedAt = DateTime.UtcNow
            };

            _context.Bonuses.Add(bonus);
            await _context.SaveChangesAsync();

            // Load employee for response
            var employee = await _context.Employees.FindAsync(dto.EmployeeId);
            var bonusDto = new BonusDto
            {
                Id = bonus.Id,
                EmployeeId = bonus.EmployeeId,
                EmployeeName = $"{employee!.FirstName} {employee.LastName}",
                Amount = bonus.Amount,
                Reason = bonus.Reason,
                Date = bonus.Date,
                Month = bonus.Month,
                CreatedBy = bonus.CreatedBy,
                CreatedAt = bonus.CreatedAt
            };

            return CreatedAtAction(nameof(GetAll), new { id = bonus.Id }, bonusDto);
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new { error = "Failed to create bonus", details = ex.InnerException?.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HRAdmin")]
    public async Task<IActionResult> Update(int id, CreateBonusDto dto)
    {
        try
        {
            var bonus = await _context.Bonuses.FindAsync(id);
            if (bonus == null) 
                return NotFound(new { error = "Bonus not found" });

            // Verify employee exists
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists)
                return NotFound(new { error = "Employee not found" });

            // Calculate month from date (YYYY-MM format)
            var month = dto.Date.ToString("yyyy-MM");

            bonus.EmployeeId = dto.EmployeeId;
            bonus.Amount = dto.Amount;
            bonus.Reason = dto.Reason;
            bonus.Date = dto.Date;
            bonus.Month = month;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new { error = "Failed to update bonus", details = ex.InnerException?.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "HRAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var bonus = await _context.Bonuses.FindAsync(id);
            if (bonus == null)
                return NotFound(new { error = "Bonus not found" });

            _context.Bonuses.Remove(bonus);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            return BadRequest(new { error = "Failed to delete bonus", details = ex.InnerException?.Message });
        }
    }
}
