using CalId.Api.Data;
using CalId.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CalId.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MeetingTypesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MeetingTypesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(MeetingType mt)
        {
            _context.MeetingTypes.Add(mt);
            await _context.SaveChangesAsync();
            return Ok(mt);
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_context.MeetingTypes);
    }
}
