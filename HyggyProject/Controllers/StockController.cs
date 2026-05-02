using HyggyProject.Data;
using HyggyProject.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("stock")]
    [Authorize(Roles = "Admin")]
    public class StockController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public StockController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StockItemDto>>> GetAll()
        {
            var items = await _context.StockItems
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ThenBy(x => x.Warehouse)
                .ToListAsync();

            return Ok(items.Select(item => new StockItemDto
            {
                Id = item.Id.ToString(),
                ProductId = item.ProductId,
                Name = item.Name,
                Category = item.Category,
                Quantity = item.Quantity,
                CostPrice = item.CostPrice,
                TotalValue = Math.Round(item.Quantity * item.CostPrice, 2),
                Limit = item.MinimumLimit,
                Warehouse = item.Warehouse
            }));
        }
    }
}
