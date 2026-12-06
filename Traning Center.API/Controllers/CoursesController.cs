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
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Course>>> GetAll()
        {
            return await _context.Courses.Include(c => c.Trainer).ToListAsync();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Course>> Create(CourseDto dto)
        {
            var trainerExists = await _context.Trainers.AnyAsync(t => t.Id == dto.TrainerId);

            if (!trainerExists)
                return BadRequest("Trainer not found");

            var course = new Course
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                MaxSeats = dto.MaxSeats,
                TrainerId = dto.TrainerId
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return Ok(course);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CourseDto dto)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            var trainerExists = await _context.Trainers.AnyAsync(t => t.Id == dto.TrainerId);

            if (!trainerExists)
                return BadRequest("Trainer not found");

            course.Title = dto.Title;
            course.Description = dto.Description;
            course.Price = dto.Price;
            course.MaxSeats = dto.MaxSeats;
            course.TrainerId = dto.TrainerId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}