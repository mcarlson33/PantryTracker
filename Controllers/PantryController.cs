using Microsoft.AspNetCore.Mvc;

namespace PantryTracker.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PantryController : ControllerBase
    {
        // GET: api/pantry/ping
        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok("Pantry API is alive!");
        }
    }
}
