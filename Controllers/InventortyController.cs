using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PantryTracker.Controllers
{
    [Authorize] // requires user to be logged in
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetInventory()
        {
            return Ok(new { message = "This is a protected API endpoint." });
        }

        [AllowAnonymous] // anyone can hit this one
        [HttpGet("public")]
        public IActionResult PublicEndpoint()
        {
            return Ok("This endpoint is public.");
        }
    }
}
