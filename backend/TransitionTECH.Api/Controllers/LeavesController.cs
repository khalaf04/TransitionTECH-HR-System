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
public class LeavesController : ControllerBase
{
    private readonly HRDbContext _context;

    public LeavesController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<LeaveDto>>> GetAll([FromQuery] int? employeeId)
    {
        var query = _context.Leaves.Include(l => l.Employee).AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(l => l.EmployeeId == employeeId.Value);

        var leaves = await query
            .Select(l => new LeaveDto
            {
                Id = l.Id,
                EmployeeId = l.EmployeeId,
                EmployeeName = $"{l.Employee.FirstName} {l.Employee.LastName}",
                Type = l.Type,
                StartDate = l.StartDate,
                EndDate = l.EndDate,
                ApprovedBy = l.ApprovedBy,
                Notes = l.Notes
            })
            .ToListAsync();

        return Ok(leaves);
    }

    [HttpPost]
    [Authorize(Roles = "HRAdmin")]
    public async Task<ActionResult<LeaveDto>> Create(CreateLeaveDto dto)
    {
        try
        {
            // Verify employee exists
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists)
                return NotFound(new { error = "Employee not found" });

            // Validate date range
            if (dto.EndDate < dto.StartDate)
                return BadRequest(new { error = "End date must be after start date" });

            var leave = new Leave
            {
                EmployeeId = dto.EmployeeId,
                Type = dto.Type,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Notes = dto.Notes,
                ApprovedBy = User.Identity?.Name
            };

            _context.Leaves.Add(leave);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = leave.Id }, leave);
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to create leave request" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HRAdmin")]
    public async Task<IActionResult> Update(int id, CreateLeaveDto dto)
    {
        try
        {
            var leave = await _context.Leaves.FindAsync(id);
            if (leave == null) return NotFound(new { error = "Leave request not found" });

            // Validate date range
            if (dto.EndDate < dto.StartDate)
                return BadRequest(new { error = "End date must be after start date" });

            leave.EmployeeId = dto.EmployeeId;
            leave.Type = dto.Type;
            leave.StartDate = dto.StartDate;
            leave.EndDate = dto.EndDate;
            leave.Notes = dto.Notes;
            leave.ApprovedBy = User.Identity?.Name;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to update leave request" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "HRAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var leave = await _context.Leaves.FindAsync(id);
            if (leave == null) return NotFound(new { error = "Leave request not found" });

            _context.Leaves.Remove(leave);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to delete leave request" });
        }
    }
}
