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
    public class TrainersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TrainersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Trainer>>> GetAll()
        {
            return await _context.Trainers.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Trainer>> GetById(int id)
        {
            var trainer = await _context.Trainers.FindAsync(id);

            if (trainer == null)
                return NotFound();

            return Ok(trainer);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Trainer>> Create(TrainerDto dto)
        {
            var trainer = new Trainer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Specialty = dto.Specialty
            };

            _context.Trainers.Add(trainer);
            await _context.SaveChangesAsync();

            return Ok(trainer);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TrainerDto dto)
        {
            var trainer = await _context.Trainers.FindAsync(id);

            if (trainer == null)
                return NotFound();

            trainer.FullName = dto.FullName;
            trainer.Email = dto.Email;
            trainer.Specialty = dto.Specialty;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var trainer = await _context.Trainers.FindAsync(id);

            if (trainer == null)
                return NotFound();

            _context.Trainers.Remove(trainer);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}