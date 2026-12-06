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
    public class EnrollmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EnrollmentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Enrollment>>> GetAll()
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Enrollment>> Create(EnrollmentDto dto)
        {
            var studentExists = await _context.Students.AnyAsync(s => s.Id == dto.StudentId);
            if (!studentExists)
                return BadRequest("Student not found");

            var course = await _context.Courses.FindAsync(dto.CourseId);
            if (course == null)
                return BadRequest("Course not found");

            var alreadyEnrolled = await _context.Enrollments
                .AnyAsync(e => e.StudentId == dto.StudentId && e.CourseId == dto.CourseId);
            if (alreadyEnrolled)
                return BadRequest("Student is already enrolled in this course");

            var enrolledCount = await _context.Enrollments
                .CountAsync(e => e.CourseId == dto.CourseId);
            if (enrolledCount >= course.MaxSeats)
                return BadRequest("No seats available");

            var enrollment = new Enrollment
            {
                StudentId = dto.StudentId,
                CourseId = dto.CourseId
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            return Ok(enrollment);
        }

        [HttpGet("{id}/balance")]
        public async Task<IActionResult> GetBalance(int id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id);
            if (enrollment == null || enrollment.Course == null)
                return NotFound();

            var totalPaid = await _context.Payments
                .Where(p => p.EnrollmentId == id)
                .SumAsync(p => p.Amount);

            return Ok(new
            {
                CoursePrice = enrollment.Course.Price,
                TotalPaid = totalPaid,
                Remaining = enrollment.Course.Price - totalPaid
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);

            if (enrollment == null)
                return NotFound();

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}