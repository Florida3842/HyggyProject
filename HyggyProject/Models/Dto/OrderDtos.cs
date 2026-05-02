using System.ComponentModel.DataAnnotations;

namespace HyggyProject.Models.Dto
{
    public class CreateOrderDto
    {
        public string? UserId { get; set; }
        public string? Status { get; set; }
        public decimal? TotalAmount { get; set; }
        public OrderDetailsInputDto Details { get; set; } = new();
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }

    public class CreateOrderItemDto
    {
        public int? ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? Name { get; set; }
        public string? Brand { get; set; }
        public string? Category { get; set; }
        public string? Image { get; set; }
        public List<string>? Images { get; set; }
        public string? Warehouse { get; set; }
        public decimal? Price { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? CostPrice { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;
    }

    public class OrderDetailsInputDto
    {
        public OrderAddressDto Address { get; set; } = new();
        public OrderDeliveryDto Delivery { get; set; } = new();
        public OrderPaymentInputDto Payment { get; set; } = new();
        public string? OrderId { get; set; }
    }

    public class OrderAddressDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Building { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }

    public class OrderDeliveryDto
    {
        public string? Type { get; set; }
        public string? Branch { get; set; }
    }

    public class OrderPaymentInputDto
    {
        public string? Method { get; set; }
        public string? CardNumber { get; set; }
        public string? Expiry { get; set; }
        public string? Cvv { get; set; }
    }

    public class OrderPaymentDto
    {
        public string? Method { get; set; }
        public string? CardLast4 { get; set; }
        public string? Expiry { get; set; }
    }

    public class OrderItemDto
    {
        public int Id { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? Brand { get; set; }
        public string? Category { get; set; }
        public string? Image { get; set; }
        public List<string> Images { get; set; } = new();
        public string? Warehouse { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? CostPrice { get; set; }
        public decimal LineAmount { get; set; }
    }

    public class OrderDetailsDto
    {
        public OrderAddressDto Address { get; set; } = new();
        public OrderDeliveryDto Delivery { get; set; } = new();
        public OrderPaymentDto Payment { get; set; } = new();
        public string? OrderId { get; set; }
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderDetailsDto Details { get; set; } = new();
        public List<OrderItemDto> Items { get; set; } = new();
    }

    public class UpdateOrderStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
