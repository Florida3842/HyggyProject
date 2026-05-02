using System.Security.Claims;
using HyggyProject.Data;
using HyggyProject.Models;
using HyggyProject.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Controllers
{
    [ApiController]
    [Route("orders")]
    public class OrdersController : ControllerBase
    {
        private const string DefaultWarehouse = "Main warehouse";

        private readonly ApplicationContext _context;

        public OrdersController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll(
            [FromQuery] string? userId,
            [FromQuery] string? email)
        {
            var query = _context.Orders
                .AsNoTracking()
                .Include(x => x.Items)
                .OrderByDescending(x => x.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(userId))
            {
                query = query.Where(x => x.UserId == userId.Trim());
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                var normalizedEmail = email.Trim().ToLowerInvariant();
                query = query.Where(x => x.Details.Address.Email != null && x.Details.Address.Email.ToLower() == normalizedEmail);
            }

            var orders = await query.ToListAsync();
            return Ok(orders.Select(MapOrder));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDto>> GetById(int id)
        {
            var order = await LoadOrderAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            if (!CanAccessOrder(order))
            {
                return Forbid();
            }

            return Ok(MapOrder(order));
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetMine()
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId == null)
            {
                return Unauthorized();
            }

            var orders = await _context.Orders
                .AsNoTracking()
                .Include(x => x.Items)
                .Where(x => x.UserId == currentUserId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return Ok(orders.Select(MapOrder));
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
            {
                return BadRequest("Order must contain at least one item.");
            }

            var validationError = ValidateOrder(dto);
            if (validationError != null)
            {
                return BadRequest(validationError);
            }

            var requestedProductIds = dto.Items
                .Where(x => x.ProductId.HasValue)
                .Select(x => x.ProductId!.Value)
                .Distinct()
                .ToList();

            var products = requestedProductIds.Count == 0
                ? new Dictionary<int, Product>()
                : await _context.Products
                    .AsNoTracking()
                    .Include(x => x.Category)
                    .Include(x => x.Images)
                    .Where(x => requestedProductIds.Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id);

            if (products.Count != requestedProductIds.Count)
            {
                return BadRequest("One or more ordered products do not exist.");
            }

            var items = dto.Items
                .Select(item => BuildOrderItem(item, products))
                .ToList();

            var totalAmount = items.Sum(x => x.LineAmount);
            if (dto.TotalAmount.HasValue && dto.TotalAmount.Value > totalAmount)
            {
                totalAmount = dto.TotalAmount.Value;
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var order = new Order
            {
                UserId = !string.IsNullOrWhiteSpace(currentUserId)
                    ? currentUserId
                    : string.IsNullOrWhiteSpace(dto.UserId) ? null : dto.UserId.Trim(),
                Status = string.IsNullOrWhiteSpace(dto.Status) ? "New" : dto.Status.Trim(),
                TotalAmount = totalAmount,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Details = new OrderDetails
                {
                    Address = new OrderAddress
                    {
                        FirstName = dto.Details.Address.FirstName?.Trim(),
                        LastName = dto.Details.Address.LastName?.Trim(),
                        City = dto.Details.Address.City?.Trim(),
                        Street = dto.Details.Address.Street?.Trim(),
                        Building = dto.Details.Address.Building?.Trim(),
                        Email = dto.Details.Address.Email?.Trim(),
                        Phone = dto.Details.Address.Phone?.Trim()
                    },
                    Delivery = new OrderDelivery
                    {
                        Type = dto.Details.Delivery.Type?.Trim(),
                        Branch = dto.Details.Delivery.Branch?.Trim()
                    },
                    Payment = new OrderPayment
                    {
                        Method = dto.Details.Payment.Method?.Trim(),
                        CardLast4 = ExtractLast4(dto.Details.Payment.CardNumber),
                        Expiry = dto.Details.Payment.Expiry?.Trim()
                    },
                    ClientOrderId = dto.Details.OrderId?.Trim()
                },
                Items = items
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            var created = await LoadOrderAsync(order.Id);
            return CreatedAtAction(nameof(GetById), new { id = order!.Id }, MapOrder(created!));
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<OrderDto>> UpdateStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            var order = await _context.Orders
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            order.Status = dto.Status.Trim();
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(MapOrder(order));
        }

        private async Task<Order?> LoadOrderAsync(int id)
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        private static string? ValidateOrder(CreateOrderDto dto)
        {
            static bool Missing(string? value) => string.IsNullOrWhiteSpace(value);

            var address = dto.Details?.Address;
            if (address == null ||
                Missing(address.FirstName) ||
                Missing(address.LastName) ||
                Missing(address.City) ||
                Missing(address.Street) ||
                Missing(address.Building) ||
                Missing(address.Email) ||
                Missing(address.Phone))
            {
                return "Address details are required.";
            }

            if (!address.Email!.Contains('@') || address.Email.Count(x => x == '@') != 1)
            {
                return "Valid email is required.";
            }

            if (new string(address.Phone!.Where(char.IsDigit).ToArray()).Length < 10)
            {
                return "Valid phone is required.";
            }

            var delivery = dto.Details?.Delivery;
            if (delivery == null || Missing(delivery.Type))
            {
                return "Delivery type is required.";
            }

            if (!string.Equals(delivery.Type, "nova-poshta-courier", StringComparison.OrdinalIgnoreCase) &&
                Missing(delivery.Branch))
            {
                return "Delivery branch is required.";
            }

            var payment = dto.Details?.Payment;
            if (payment == null ||
                Missing(payment.Method) ||
                Missing(payment.CardNumber) ||
                Missing(payment.Expiry) ||
                Missing(payment.Cvv))
            {
                return "Payment details are required.";
            }

            if (new string(payment.CardNumber!.Where(char.IsDigit).ToArray()).Length < 16)
            {
                return "Valid card number is required.";
            }

            if (new string(payment.Cvv!.Where(char.IsDigit).ToArray()).Length != 3)
            {
                return "Valid CVV is required.";
            }

            return null;
        }

        private bool CanAccessOrder(Order order)
        {
            if (User.IsInRole("Admin"))
            {
                return true;
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId != null && currentUserId == order.UserId)
            {
                return true;
            }

            return !(User.Identity?.IsAuthenticated ?? false);
        }

        private static OrderItem BuildOrderItem(CreateOrderItemDto dto, IReadOnlyDictionary<int, Product> products)
        {
            Product? product = null;
            if (dto.ProductId.HasValue)
            {
                products.TryGetValue(dto.ProductId.Value, out product);
            }

            var unitPrice = dto.UnitPrice
                ?? dto.Price
                ?? product?.Price
                ?? 0m;

            var quantity = dto.Quantity < 1 ? 1 : dto.Quantity;
            var image = dto.Image
                ?? dto.Images?.FirstOrDefault()
                ?? product?.Images.OrderByDescending(x => x.IsMain).ThenBy(x => x.SortOrder).Select(x => x.Url).FirstOrDefault();

            return new OrderItem
            {
                ProductId = product?.Id ?? dto.ProductId,
                ProductName = dto.ProductName?.Trim()
                    ?? dto.Name?.Trim()
                    ?? product?.Name
                    ?? "Product",
                Brand = dto.Brand?.Trim() ?? product?.Brand,
                Category = dto.Category?.Trim() ?? product?.Category?.Slug,
                Image = string.IsNullOrWhiteSpace(image) ? null : image.Trim(),
                Warehouse = string.IsNullOrWhiteSpace(dto.Warehouse) ? DefaultWarehouse : dto.Warehouse.Trim(),
                Quantity = quantity,
                UnitPrice = unitPrice,
                LineAmount = unitPrice * quantity,
                CostPrice = dto.CostPrice ?? product?.Price
            };
        }

        private static OrderDto MapOrder(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                Status = order.Status,
                Date = order.CreatedAt.ToString("dd.MM.yyyy, HH:mm"),
                CreatedAt = order.CreatedAt,
                TotalAmount = order.TotalAmount,
                Details = new OrderDetailsDto
                {
                    Address = new OrderAddressDto
                    {
                        FirstName = order.Details.Address.FirstName,
                        LastName = order.Details.Address.LastName,
                        City = order.Details.Address.City,
                        Street = order.Details.Address.Street,
                        Building = order.Details.Address.Building,
                        Email = order.Details.Address.Email,
                        Phone = order.Details.Address.Phone
                    },
                    Delivery = new OrderDeliveryDto
                    {
                        Type = order.Details.Delivery.Type,
                        Branch = order.Details.Delivery.Branch
                    },
                    Payment = new OrderPaymentDto
                    {
                        Method = order.Details.Payment.Method,
                        CardLast4 = order.Details.Payment.CardLast4,
                        Expiry = order.Details.Payment.Expiry
                    },
                    OrderId = order.Details.ClientOrderId ?? order.Id.ToString()
                },
                Items = order.Items
                    .OrderBy(x => x.Id)
                    .Select(item => new OrderItemDto
                    {
                        Id = item.Id,
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        Name = item.ProductName,
                        Brand = item.Brand,
                        Category = item.Category,
                        Image = item.Image,
                        Images = string.IsNullOrWhiteSpace(item.Image) ? new List<string>() : new List<string> { item.Image },
                        Warehouse = item.Warehouse,
                        Quantity = item.Quantity,
                        Price = item.UnitPrice,
                        UnitPrice = item.UnitPrice,
                        CostPrice = item.CostPrice,
                        LineAmount = item.LineAmount
                    })
                    .ToList()
            };
        }

        private static string? ExtractLast4(string? cardNumber)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
            {
                return null;
            }

            var digits = new string(cardNumber.Where(char.IsDigit).ToArray());
            if (digits.Length == 0)
            {
                return null;
            }

            return digits.Length <= 4 ? digits : digits[^4..];
        }
    }
}
