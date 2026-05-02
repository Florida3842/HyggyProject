using HyggyProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("panel")]
    public class PanelController : Controller
    {
        private readonly ApplicationContext _context;

        public PanelController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("products")]
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Include(x => x.Category)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            return View(products);
        }

        [HttpGet("product/{id:int}")]
        public async Task<IActionResult> ProductEdit(int id)
        {
            var product = await _context.Products
                .Include(x => x.Characteristics)
                .Include(x => x.Images)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}
