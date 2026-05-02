using HyggyProject.Data;
using HyggyProject.Models;
using HyggyProject.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("warehouses")]
    [Authorize(Roles = "Admin")]
    public class WarehousesController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public WarehousesController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WarehouseDto>>> GetAll()
        {
            var totals = await _context.StockItems
                .AsNoTracking()
                .GroupBy(x => x.Warehouse)
                .Select(group => new
                {
                    Warehouse = group.Key,
                    Total = group.Sum(x => x.Quantity * x.CostPrice)
                })
                .ToDictionaryAsync(x => x.Warehouse, x => x.Total);

            var warehouses = await _context.Warehouses
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            return Ok(warehouses.Select(x => MapWarehouse(x, totals)));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<WarehouseDto>> GetById(int id)
        {
            var warehouse = await _context.Warehouses.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (warehouse == null)
            {
                return NotFound();
            }

            var total = await _context.StockItems
                .Where(x => x.Warehouse == warehouse.Name)
                .SumAsync(x => x.Quantity * x.CostPrice);

            return Ok(new WarehouseDto
            {
                Id = warehouse.Id,
                Name = warehouse.Name,
                Address = warehouse.Address,
                TotalSum = Math.Round(total, 2)
            });
        }

        [HttpPost]
        public async Task<ActionResult<WarehouseDto>> Create([FromBody] WarehouseSaveDto dto)
        {
            var warehouse = new Warehouse
            {
                Name = dto.Name.Trim(),
                Address = dto.Address.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = warehouse.Id }, new WarehouseDto
            {
                Id = warehouse.Id,
                Name = warehouse.Name,
                Address = warehouse.Address,
                TotalSum = 0
            });
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<WarehouseDto>> Update(int id, [FromBody] WarehouseSaveDto dto)
        {
            var warehouse = await _context.Warehouses.FirstOrDefaultAsync(x => x.Id == id);
            if (warehouse == null)
            {
                return NotFound();
            }

            var previousName = warehouse.Name;
            warehouse.Name = dto.Name.Trim();
            warehouse.Address = dto.Address.Trim();
            warehouse.UpdatedAt = DateTime.UtcNow;

            if (!string.Equals(previousName, warehouse.Name, StringComparison.Ordinal))
            {
                await RenameWarehouseReferencesAsync(previousName, warehouse.Name);
            }

            await _context.SaveChangesAsync();

            var total = await _context.StockItems
                .Where(x => x.Warehouse == warehouse.Name)
                .SumAsync(x => x.Quantity * x.CostPrice);

            return Ok(new WarehouseDto
            {
                Id = warehouse.Id,
                Name = warehouse.Name,
                Address = warehouse.Address,
                TotalSum = Math.Round(total, 2)
            });
        }

        private async Task RenameWarehouseReferencesAsync(string previousName, string nextName)
        {
            var stores = await _context.Stores.Where(x => x.Warehouse == previousName).ToListAsync();
            stores.ForEach(store => store.Warehouse = nextName);

            var stockItems = await _context.StockItems.Where(x => x.Warehouse == previousName).ToListAsync();
            stockItems.ForEach(item => item.Warehouse = nextName);

            var supplies = await _context.Supplies.Where(x => x.Warehouse == previousName).ToListAsync();
            supplies.ForEach(item => item.Warehouse = nextName);

            var transfersFrom = await _context.Transfers.Where(x => x.WarehouseFrom == previousName).ToListAsync();
            transfersFrom.ForEach(item => item.WarehouseFrom = nextName);

            var transfersTo = await _context.Transfers.Where(x => x.WarehouseTo == previousName).ToListAsync();
            transfersTo.ForEach(item => item.WarehouseTo = nextName);

            var writeOffs = await _context.WriteOffs.Where(x => x.Warehouse == previousName).ToListAsync();
            writeOffs.ForEach(item => item.Warehouse = nextName);
        }

        private static WarehouseDto MapWarehouse(Warehouse warehouse, IReadOnlyDictionary<string, decimal> totals)
        {
            totals.TryGetValue(warehouse.Name, out var total);

            return new WarehouseDto
            {
                Id = warehouse.Id,
                Name = warehouse.Name,
                Address = warehouse.Address,
                TotalSum = Math.Round(total, 2)
            };
        }
    }
}
