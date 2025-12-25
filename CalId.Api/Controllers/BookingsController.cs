using CalId.Api.Data;
using CalId.Api.DTOs;
using CalId.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CalId.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookingsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Book(BookingDto dto)
        {
            var meeting = _context.MeetingTypes.Find(dto.MeetingTypeId);
            if (meeting == null) return BadRequest();

            var endTime = dto.StartTime.AddMinutes(meeting.DurationMinutes);

            bool conflict = _context.Bookings.Any(b =>
                dto.StartTime < b.EndTime && endTime > b.StartTime);

            if (conflict)
                return BadRequest("Slot already booked");

            var booking = new Booking
            {
                StartTime = dto.StartTime,
                EndTime = endTime,
                VisitorEmail = dto.VisitorEmail,
                Notes = dto.Notes,
                MeetingTypeId = dto.MeetingTypeId,
                VideoLink = "https://meet.google.com/" + Guid.NewGuid()
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return Ok(booking);
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_context.Bookings);
    }
}
