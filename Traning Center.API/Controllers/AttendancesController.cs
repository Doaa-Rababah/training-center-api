using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Traning_Center.API.Data;
using Traning_Center.API.DTOs;
using Traning_Center.API.Models;

namespace Traning_Center.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AttendancesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AttendancesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("enrollment/{enrollmentId}")]
        public async Task<ActionResult<List<Attendance>>> GetByEnrollment(int enrollmentId)
        {
            return await _context.Attendances
                .Where(a => a.EnrollmentId == enrollmentId)
                .ToListAsync();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Attendance>> Create(AttendanceDto dto)
        {
            var enrollmentExists = await _context.Enrollments
                .AnyAsync(e => e.Id == dto.EnrollmentId);
            if (!enrollmentExists)
                return BadRequest("Enrollment not found");

            var alreadyRecorded = await _context.Attendances
                .AnyAsync(a => a.EnrollmentId == dto.EnrollmentId
                            && a.Date.Date == dto.Date.Date);
            if (alreadyRecorded)
                return BadRequest("Attendance already recorded for this date");

            var attendance = new Attendance
            {
                EnrollmentId = dto.EnrollmentId,
                Date = dto.Date,
                IsPresent = dto.IsPresent
            };

            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();

            return Ok(attendance);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AttendanceDto dto)
        {
            var attendance = await _context.Attendances.FindAsync(id);

            if (attendance == null)
                return NotFound();

            attendance.Date = dto.Date;
            attendance.IsPresent = dto.IsPresent;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);

            if (attendance == null)
                return NotFound();

            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}