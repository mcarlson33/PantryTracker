using Microsoft.AspNetCore.Mvc;
using PantryTracker.Data;

namespace PantryTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TestController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/test/items
        [HttpGet("items")]
        public IActionResult GetItems()
        {
            var items = _context.InventoryItems.ToList();
            return Ok(items);
        }
    }
}
