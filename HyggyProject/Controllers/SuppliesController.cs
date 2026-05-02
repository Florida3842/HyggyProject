using HyggyProject.Data;
using HyggyProject.Models;
using HyggyProject.Models.Dto;
using HyggyProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("supplies")]
    [Authorize(Roles = "Admin")]
    public class SuppliesController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private readonly InventoryService _inventoryService;

        public SuppliesController(ApplicationContext context, InventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SupplyDto>>> GetAll()
        {
            var supplies = await LoadQuery()
                .OrderByDescending(x => x.Date)
                .ToListAsync();

            return Ok(supplies.Select(MapSupply));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SupplyDto>> GetById(int id)
        {
            var supply = await LoadQuery().FirstOrDefaultAsync(x => x.Id == id);
            return supply == null ? NotFound() : Ok(MapSupply(supply));
        }

        [HttpPost]
        public async Task<ActionResult<SupplyDto>> Create([FromBody] SupplySaveDto dto)
        {
            var supply = new SupplyRecord();
            ApplySupply(supply, dto);

            _context.Supplies.Add(supply);
            await _context.SaveChangesAsync();

            await _inventoryService.ApplySupplyAsync(supply, 1);
            await _context.SaveChangesAsync();

            var created = await LoadQuery().FirstAsync(x => x.Id == supply.Id);
            return CreatedAtAction(nameof(GetById), new { id = supply.Id }, MapSupply(created));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<SupplyDto>> Update(int id, [FromBody] SupplySaveDto dto)
        {
            var supply = await _context.Supplies
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (supply == null)
            {
                return NotFound();
            }

            await _inventoryService.ApplySupplyAsync(supply, -1);

            ApplySupply(supply, dto);
            await _context.SaveChangesAsync();

            await _inventoryService.ApplySupplyAsync(supply, 1);
            await _context.SaveChangesAsync();

            var updated = await LoadQuery().FirstAsync(x => x.Id == id);
            return Ok(MapSupply(updated));
        }

        private IQueryable<SupplyRecord> LoadQuery()
        {
            return _context.Supplies
                .AsNoTracking()
                .Include(x => x.Items)
                .OrderByDescending(x => x.Date);
        }

        private static void ApplySupply(SupplyRecord supply, SupplySaveDto dto)
        {
            supply.Date = ParseDate(dto.Date);
            supply.Supplier = dto.Supplier.Trim();
            supply.Warehouse = dto.Warehouse.Trim();
            supply.Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim();
            supply.Status = string.IsNullOrWhiteSpace(dto.Status) ? "Неоплачено" : dto.Status.Trim();
            supply.Amount = dto.Amount > 0 ? dto.Amount : dto.Items.Sum(x => x.TotalAmount);
            supply.ProductName = string.IsNullOrWhiteSpace(dto.ProductName)
                ? string.Join(", ", dto.Items.Select(x => !string.IsNullOrWhiteSpace(x.ProductName) ? x.ProductName : x.Name).Where(x => !string.IsNullOrWhiteSpace(x)))
                : dto.ProductName.Trim();

            supply.Items.Clear();
            foreach (var item in dto.Items.Where(x => x.ProductId.HasValue || !string.IsNullOrWhiteSpace(x.ProductName) || !string.IsNullOrWhiteSpace(x.Name)))
            {
                var productName = !string.IsNullOrWhiteSpace(item.ProductName) ? item.ProductName : item.Name;
                supply.Items.Add(new SupplyItem
                {
                    ProductId = item.ProductId,
                    ProductName = productName.Trim(),
                    Packaging = item.Packaging.Trim(),
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    AmountWithoutTax = item.AmountWithoutTax,
                    Tax = item.Tax,
                    TotalAmount = item.TotalAmount > 0 ? item.TotalAmount : item.AmountWithoutTax + item.Tax
                });
            }
        }

        private static SupplyDto MapSupply(SupplyRecord supply)
        {
            var items = supply.Items.Select(item => new SupplyItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Name = item.ProductName,
                Packaging = item.Packaging,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                AmountWithoutTax = item.AmountWithoutTax,
                Tax = item.Tax,
                TotalAmount = item.TotalAmount
            }).ToList();

            return new SupplyDto
            {
                Id = supply.Id.ToString(),
                Date = supply.Date.ToString("dd.MM.yyyy, HH:mm"),
                Supplier = supply.Supplier,
                Warehouse = supply.Warehouse,
                Comment = supply.Comment,
                Status = supply.Status,
                Amount = supply.Amount,
                ProductName = supply.ProductName,
                Items = items,
                Products = items
            };
        }

        private static DateTime ParseDate(string value)
        {
            if (DateTime.TryParse(value, out var parsed))
            {
                return parsed;
            }

            if (DateTime.TryParseExact(value, "dd.MM.yyyy, HH:mm", null, System.Globalization.DateTimeStyles.None, out parsed))
            {
                return parsed;
            }

            return DateTime.UtcNow;
        }
    }
}
