using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CalId.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalendarSyncController : ControllerBase
    {
        [HttpGet("status")]
        public IActionResult Status()
        {
            return Ok("Calendar sync connected (mock)");
        }
    }
}
