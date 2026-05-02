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
    [Route("transfers")]
    [Authorize(Roles = "Admin")]
    public class TransfersController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private readonly InventoryService _inventoryService;

        public TransfersController(ApplicationContext context, InventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransferDto>>> GetAll()
        {
            var transfers = await LoadQuery()
                .OrderByDescending(x => x.Date)
                .ToListAsync();

            return Ok(transfers.Select(MapTransfer));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TransferDto>> GetById(int id)
        {
            var transfer = await LoadQuery().FirstOrDefaultAsync(x => x.Id == id);
            return transfer == null ? NotFound() : Ok(MapTransfer(transfer));
        }

        [HttpPost]
        public async Task<ActionResult<TransferDto>> Create([FromBody] TransferSaveDto dto)
        {
            var transfer = new TransferRecord();
            ApplyTransfer(transfer, dto);

            _context.Transfers.Add(transfer);
            await _context.SaveChangesAsync();

            await _inventoryService.ApplyTransferAsync(transfer, 1);
            await _context.SaveChangesAsync();

            var created = await LoadQuery().FirstAsync(x => x.Id == transfer.Id);
            return CreatedAtAction(nameof(GetById), new { id = transfer.Id }, MapTransfer(created));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<TransferDto>> Update(int id, [FromBody] TransferSaveDto dto)
        {
            var transfer = await _context.Transfers
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (transfer == null)
            {
                return NotFound();
            }

            await _inventoryService.ApplyTransferAsync(transfer, -1);

            ApplyTransfer(transfer, dto);
            await _context.SaveChangesAsync();

            await _inventoryService.ApplyTransferAsync(transfer, 1);
            await _context.SaveChangesAsync();

            var updated = await LoadQuery().FirstAsync(x => x.Id == id);
            return Ok(MapTransfer(updated));
        }

  

        private IQueryable<TransferRecord> LoadQuery()
        {
            return _context.Transfers
                .AsNoTracking()
                .Include(x => x.Items);
        }

        private static void ApplyTransfer(TransferRecord transfer, TransferSaveDto dto)
        {
            transfer.Date = ParseDate(dto.Date);
            transfer.WarehouseFrom = dto.WarehouseFrom.Trim();
            transfer.WarehouseTo = dto.WarehouseTo.Trim();
            transfer.Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim();
            transfer.Employee = string.IsNullOrWhiteSpace(dto.Employee) ? "Адміністратор" : dto.Employee.Trim();
            transfer.Amount = dto.Amount > 0 ? dto.Amount : dto.Items.Sum(x => x.LineAmount);
            transfer.ProductName = string.IsNullOrWhiteSpace(dto.ProductName)
                ? string.Join(", ", dto.Items.Select(x => !string.IsNullOrWhiteSpace(x.ProductName) ? x.ProductName : x.Name).Where(x => !string.IsNullOrWhiteSpace(x)))
                : dto.ProductName.Trim();

            transfer.Items.Clear();
            foreach (var item in dto.Items.Where(x => x.ProductId.HasValue || !string.IsNullOrWhiteSpace(x.ProductName) || !string.IsNullOrWhiteSpace(x.Name)))
            {
                var productName = !string.IsNullOrWhiteSpace(item.ProductName) ? item.ProductName : item.Name;
                transfer.Items.Add(new TransferItem
                {
                    ProductId = item.ProductId,
                    ProductName = productName.Trim(),
                    Packing = item.Packing.Trim(),
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    LineAmount = item.LineAmount > 0 ? item.LineAmount : item.Quantity * item.UnitPrice
                });
            }
        }

        private static TransferDto MapTransfer(TransferRecord transfer)
        {
            var items = transfer.Items.Select(item => new TransferItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Name = item.ProductName,
                Packing = item.Packing,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineAmount = item.LineAmount
            }).ToList();

            return new TransferDto
            {
                Id = transfer.Id.ToString(),
                Date = transfer.Date.ToString("yyyy-MM-ddTHH:mm:ss"),
                WarehouseFrom = transfer.WarehouseFrom,
                WarehouseTo = transfer.WarehouseTo,
                Comment = transfer.Comment,
                Employee = transfer.Employee,
                Amount = transfer.Amount,
                ProductName = transfer.ProductName,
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
