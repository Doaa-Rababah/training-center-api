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
    public class PaymentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PaymentsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("enrollment/{enrollmentId}")]
        public async Task<ActionResult<List<Payment>>> GetByEnrollment(int enrollmentId)
        {
            return await _context.Payments
                .Where(p => p.EnrollmentId == enrollmentId)
                .ToListAsync();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Payment>> Create(PaymentDto dto)
        {
            if (dto.Amount <= 0)
                return BadRequest("Amount must be greater than zero");

            var enrollment = await _context.Enrollments
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == dto.EnrollmentId);
            if (enrollment == null || enrollment.Course == null)
                return BadRequest("Enrollment not found");

            var totalPaid = await _context.Payments
                .Where(p => p.EnrollmentId == dto.EnrollmentId)
                .SumAsync(p => p.Amount);

            if (totalPaid + dto.Amount > enrollment.Course.Price)
                return BadRequest("Payment exceeds the course price");

            var payment = new Payment
            {
                EnrollmentId = dto.EnrollmentId,
                Amount = dto.Amount
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return Ok(payment);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var payment = await _context.Payments.FindAsync(id);

            if (payment == null)
                return NotFound();

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}