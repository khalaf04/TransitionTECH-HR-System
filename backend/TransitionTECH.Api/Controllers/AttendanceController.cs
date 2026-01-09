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
public class AttendanceController : ControllerBase
{
    private readonly HRDbContext _context;

    public AttendanceController(HRDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<AttendanceDto>>> GetAll([FromQuery] int? employeeId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var query = _context.Attendances.Include(a => a.Employee).AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(a => a.EmployeeId == employeeId.Value);

        if (from.HasValue)
            query = query.Where(a => a.Date >= from.Value);

        if (to.HasValue)
            query = query.Where(a => a.Date <= to.Value);

        var attendances = await query
            .Select(a => new AttendanceDto
            {
                Id = a.Id,
                EmployeeId = a.EmployeeId,
                EmployeeName = $"{a.Employee.FirstName} {a.Employee.LastName}",
                Date = a.Date,
                CheckIn = a.CheckIn,
                CheckOut = a.CheckOut,
                Status = a.Status,
                LateMinutes = a.LateMinutes,
                ApprovedBy = a.ApprovedBy
            })
            .ToListAsync();

        return Ok(attendances);
    }

    [HttpPost]
    [Authorize(Roles = "HRAdmin,Manager")]
    public async Task<ActionResult<AttendanceDto>> Create(CreateAttendanceDto dto)
    {
        try
        {
            // Verify employee exists
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists)
                return NotFound(new { error = "Employee not found" });

            // Set status based on check-in and late minutes
            string status = "Present";
            if (!dto.CheckIn.HasValue)
            {
                status = "Absent";
            }
            else if (dto.LateMinutes > 0)
            {
                status = "Late";
            }

            var attendance = new Attendance
            {
                EmployeeId = dto.EmployeeId,
                Date = dto.Date,
                CheckIn = dto.CheckIn,
                CheckOut = dto.CheckOut,
                Status = status,
                LateMinutes = dto.LateMinutes,
                ApprovedBy = User.Identity?.Name
            };

            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = attendance.Id }, attendance);
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to create attendance record" });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HRAdmin,Manager")]
    public async Task<IActionResult> Update(int id, CreateAttendanceDto dto)
    {
        try
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance == null) return NotFound(new { error = "Attendance record not found" });

            // Set status based on check-in and late minutes
            string status = "Present";
            if (!dto.CheckIn.HasValue)
            {
                status = "Absent";
            }
            else if (dto.LateMinutes > 0)
            {
                status = "Late";
            }

            attendance.CheckIn = dto.CheckIn;
            attendance.CheckOut = dto.CheckOut;
            attendance.Status = status;
            attendance.LateMinutes = dto.LateMinutes;
            attendance.ApprovedBy = User.Identity?.Name;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException)
        {
            return BadRequest(new { error = "Failed to update attendance record" });
        }
    }
}
