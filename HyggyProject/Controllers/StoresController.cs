using HyggyProject.Data;
using HyggyProject.Models;
using HyggyProject.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("stores")]
    public class StoresController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public StoresController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StoreDto>>> Get()
        {
            var warehouseTotals = await _context.StockItems
                .AsNoTracking()
                .GroupBy(x => x.Warehouse)
                .Select(group => new
                {
                    Warehouse = group.Key,
                    Total = group.Sum(x => x.Quantity * x.CostPrice)
                })
                .ToDictionaryAsync(x => x.Warehouse, x => x.Total);

            var stores = await _context.Stores
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            return Ok(stores.Select(store => MapStore(store, warehouseTotals)));
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StoreDto>> GetById(int id)
        {
            var store = await _context.Stores.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (store == null)
            {
                return NotFound();
            }

            var total = await GetWarehouseTotalAsync(store.Warehouse);
            return Ok(MapStore(store, new Dictionary<string, decimal> { [store.Warehouse] = total }));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StoreDto>> Create([FromBody] StoreSaveDto dto)
        {
            var validationError = ValidateStore(dto);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var store = new StoreLocation();
            ApplyStore(store, dto);

            _context.Stores.Add(store);
            await _context.SaveChangesAsync();

            var total = await GetWarehouseTotalAsync(store.Warehouse);
            return CreatedAtAction(nameof(GetById), new { id = store.Id }, MapStore(store, new Dictionary<string, decimal> { [store.Warehouse] = total }));
        }

        [HttpPatch("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<StoreDto>> Update(int id, [FromBody] StoreSaveDto dto)
        {
            var validationError = ValidateStore(dto);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var store = await _context.Stores.FirstOrDefaultAsync(x => x.Id == id);
            if (store == null)
            {
                return NotFound();
            }

            ApplyStore(store, dto);
            await _context.SaveChangesAsync();

            var total = await GetWarehouseTotalAsync(store.Warehouse);
            return Ok(MapStore(store, new Dictionary<string, decimal> { [store.Warehouse] = total }));
        }

        private static string? ValidateStore(StoreSaveDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return "Store name is required.";
            }

            if (string.IsNullOrWhiteSpace(dto.City))
            {
                return "Store city is required.";
            }

            if (string.IsNullOrWhiteSpace(dto.Address))
            {
                return "Store address is required.";
            }

            if (string.IsNullOrWhiteSpace(dto.Warehouse))
            {
                return "Store warehouse is required.";
            }

            return null;
        }

        private static void ApplyStore(StoreLocation store, StoreSaveDto dto)
        {
            store.Name = dto.Name.Trim();
            store.City = dto.City.Trim();
            store.Address = dto.Address.Trim();
            store.Warehouse = dto.Warehouse.Trim();
            store.Image = string.IsNullOrWhiteSpace(dto.Image) ? "/images/office.png" : dto.Image.Trim();
            store.Schedule = MapSchedule(dto.Schedule);
            store.UpdatedAt = DateTime.UtcNow;
        }

        private static StoreDto MapStore(StoreLocation store, IReadOnlyDictionary<string, decimal> warehouseTotals)
        {
            warehouseTotals.TryGetValue(store.Warehouse, out var total);

            return new StoreDto
            {
                Id = store.Id.ToString(),
                Name = store.Name,
                City = store.City,
                Address = store.Address,
                Warehouse = store.Warehouse,
                Image = store.Image,
                Schedule = MapSchedule(store.Schedule),
                TotalProductsSum = Math.Round(total, 2)
            };
        }

        private static StoreScheduleDto MapSchedule(StoreSchedule schedule)
        {
            return new StoreScheduleDto
            {
                Mon = MapEntry(schedule.Mon),
                Tue = MapEntry(schedule.Tue),
                Wed = MapEntry(schedule.Wed),
                Thu = MapEntry(schedule.Thu),
                Fri = MapEntry(schedule.Fri),
                Sat = MapEntry(schedule.Sat),
                Sun = MapEntry(schedule.Sun)
            };
        }

        private static StoreSchedule MapSchedule(StoreScheduleDto schedule)
        {
            return new StoreSchedule
            {
                Mon = MapEntry(schedule.Mon),
                Tue = MapEntry(schedule.Tue),
                Wed = MapEntry(schedule.Wed),
                Thu = MapEntry(schedule.Thu),
                Fri = MapEntry(schedule.Fri),
                Sat = MapEntry(schedule.Sat),
                Sun = MapEntry(schedule.Sun)
            };
        }

        private static StoreScheduleEntryDto MapEntry(ScheduleEntry entry)
        {
            return new StoreScheduleEntryDto
            {
                Start = entry.Start,
                End = entry.End
            };
        }

        private static ScheduleEntry MapEntry(StoreScheduleEntryDto entry)
        {
            return new ScheduleEntry
            {
                Start = string.IsNullOrWhiteSpace(entry.Start) ? "10:00" : entry.Start.Trim(),
                End = string.IsNullOrWhiteSpace(entry.End) ? "19:00" : entry.End.Trim()
            };
        }

        private async Task<decimal> GetWarehouseTotalAsync(string warehouse)
        {
            return await _context.StockItems
                .Where(x => x.Warehouse == warehouse)
                .SumAsync(x => x.Quantity * x.CostPrice);
        }
    }
}
