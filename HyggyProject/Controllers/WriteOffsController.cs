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
    [Route("write-offs")]
    [Authorize(Roles = "Admin")]
    public class WriteOffsController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private readonly InventoryService _inventoryService;

        public WriteOffsController(ApplicationContext context, InventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<WriteOffDto>>> GetAll()
        {
            var writeOffs = await LoadQuery()
                .OrderByDescending(x => x.Date)
                .ToListAsync();

            return Ok(writeOffs.Select(MapWriteOff));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<WriteOffDto>> GetById(int id)
        {
            var writeOff = await LoadQuery().FirstOrDefaultAsync(x => x.Id == id);
            return writeOff == null ? NotFound() : Ok(MapWriteOff(writeOff));
        }

        [HttpPost]
        public async Task<ActionResult<WriteOffDto>> Create([FromBody] WriteOffSaveDto dto)
        {
            var writeOff = new WriteOffRecord();
            ApplyWriteOff(writeOff, dto);

            _context.WriteOffs.Add(writeOff);
            await _context.SaveChangesAsync();

            await _inventoryService.ApplyWriteOffAsync(writeOff, 1);
            await _context.SaveChangesAsync();

            var created = await LoadQuery().FirstAsync(x => x.Id == writeOff.Id);
            return CreatedAtAction(nameof(GetById), new { id = writeOff.Id }, MapWriteOff(created));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<WriteOffDto>> Update(int id, [FromBody] WriteOffSaveDto dto)
        {
            var writeOff = await _context.WriteOffs
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (writeOff == null)
            {
                return NotFound();
            }

            await _inventoryService.ApplyWriteOffAsync(writeOff, -1);

            ApplyWriteOff(writeOff, dto);
            await _context.SaveChangesAsync();

            await _inventoryService.ApplyWriteOffAsync(writeOff, 1);
            await _context.SaveChangesAsync();

            var updated = await LoadQuery().FirstAsync(x => x.Id == id);
            return Ok(MapWriteOff(updated));
        }

        private IQueryable<WriteOffRecord> LoadQuery()
        {
            return _context.WriteOffs
                .AsNoTracking()
                .Include(x => x.Items);
        }

        private static void ApplyWriteOff(WriteOffRecord writeOff, WriteOffSaveDto dto)
        {
            writeOff.Date = ParseDate(dto.Date);
            writeOff.Warehouse = dto.Warehouse.Trim();
            writeOff.Reason = dto.Reason.Trim();
            writeOff.Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim();
            writeOff.Employee = string.IsNullOrWhiteSpace(dto.Employee) ? "Адміністратор" : dto.Employee.Trim();
            writeOff.Amount = dto.Amount > 0 ? dto.Amount : dto.Items.Sum(x => x.LineAmount);
            writeOff.ProductName = string.IsNullOrWhiteSpace(dto.ProductName)
                ? string.Join(", ", dto.Items.Select(x => !string.IsNullOrWhiteSpace(x.ProductName) ? x.ProductName : x.Name).Where(x => !string.IsNullOrWhiteSpace(x)))
                : dto.ProductName.Trim();

            writeOff.Items.Clear();
            foreach (var item in dto.Items.Where(x => x.ProductId.HasValue || !string.IsNullOrWhiteSpace(x.ProductName) || !string.IsNullOrWhiteSpace(x.Name)))
            {
                var productName = !string.IsNullOrWhiteSpace(item.ProductName) ? item.ProductName : item.Name;
                writeOff.Items.Add(new WriteOffItem
                {
                    ProductId = item.ProductId,
                    ProductName = productName.Trim(),
                    Packing = item.Packing.Trim(),
                    Quantity = item.Quantity,
                    Details = string.IsNullOrWhiteSpace(item.Details) ? null : item.Details.Trim(),
                    UnitPrice = item.UnitPrice,
                    LineAmount = item.LineAmount > 0 ? item.LineAmount : item.Quantity * item.UnitPrice
                });
            }
        }

        private static WriteOffDto MapWriteOff(WriteOffRecord writeOff)
        {
            var items = writeOff.Items.Select(item => new WriteOffItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Name = item.ProductName,
                Packing = item.Packing,
                Quantity = item.Quantity,
                Details = item.Details,
                UnitPrice = item.UnitPrice,
                LineAmount = item.LineAmount
            }).ToList();

            return new WriteOffDto
            {
                Id = writeOff.Id.ToString(),
                Date = writeOff.Date.ToString("yyyy-MM-ddTHH:mm:ss"),
                Warehouse = writeOff.Warehouse,
                Reason = writeOff.Reason,
                Comment = writeOff.Comment,
                Employee = writeOff.Employee,
                Amount = writeOff.Amount,
                ProductName = writeOff.ProductName,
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
