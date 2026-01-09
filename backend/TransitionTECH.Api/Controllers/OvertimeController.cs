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
public class OvertimeController : ControllerBase
{
    private readonly HRDbContext _context;

    public OvertimeController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<OvertimeDto>>> GetAll([FromQuery] int? employeeId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var query = _context.Overtimes.Include(o => o.Employee).AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(o => o.EmployeeId == employeeId.Value);

        if (from.HasValue)
            query = query.Where(o => o.Date >= from.Value);

        if (to.HasValue)
            query = query.Where(o => o.Date <= to.Value);

        var overtimes = await query
            .Select(o => new OvertimeDto
            {
                Id = o.Id,
                EmployeeId = o.EmployeeId,
                EmployeeName = $"{o.Employee.FirstName} {o.Employee.LastName}",
                Date = o.Date,
                Hours = o.Hours,
                Type = o.Type,
                ApprovedBy = o.ApprovedBy
            })
            .ToListAsync();

        return Ok(overtimes);
    }

    [HttpPost]
    [Authorize(Roles = "HRAdmin,Manager")]
    public async Task<ActionResult<OvertimeDto>> Create(CreateOvertimeDto dto)
    {
        try
        {
            // Verify employee exists
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists)
                return NotFound(new { error = "Employee not found" });

            var overtime = new Overtime
            {
                EmployeeId = dto.EmployeeId,
                Date = dto.Date,
                Hours = dto.Hours,
                Type = dto.Type,
                ApprovedBy = User.Identity?.Name
            };

            _context.Overtimes.Add(overtime);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = overtime.Id }, overtime);
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to create overtime record" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HRAdmin,Manager")]
    public async Task<IActionResult> Update(int id, CreateOvertimeDto dto)
    {
        try
        {
            var overtime = await _context.Overtimes.FindAsync(id);
            if (overtime == null) return NotFound(new { error = "Overtime record not found" });

            overtime.EmployeeId = dto.EmployeeId;
            overtime.Date = dto.Date;
            overtime.Hours = dto.Hours;
            overtime.Type = dto.Type;
            overtime.ApprovedBy = User.Identity?.Name;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to update overtime record" });
        }
    }
}
