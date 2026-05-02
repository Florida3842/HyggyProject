using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        [Required]
        public string Status { get; set; } = "New";

        [Range(typeof(decimal), "0", "99999999")]
        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public OrderDetails Details { get; set; } = new();

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }

    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;

        public string? Brand { get; set; }
        public string? Category { get; set; }
        public string? Image { get; set; }
        public string? Warehouse { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;

        [Range(typeof(decimal), "0", "99999999")]
        public decimal UnitPrice { get; set; }

        [Range(typeof(decimal), "0", "99999999")]
        public decimal LineAmount { get; set; }

        [Range(typeof(decimal), "0", "99999999")]
        public decimal? CostPrice { get; set; }
    }

    [Owned]
    public class OrderDetails
    {
        public OrderAddress Address { get; set; } = new();
        public OrderDelivery Delivery { get; set; } = new();
        public OrderPayment Payment { get; set; } = new();
        public string? ClientOrderId { get; set; }
    }

    [Owned]
    public class OrderAddress
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Building { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }

    [Owned]
    public class OrderDelivery
    {
        public string? Type { get; set; }
        public string? Branch { get; set; }
    }

    [Owned]
    public class OrderPayment
    {
        public string? Method { get; set; }
        public string? CardLast4 { get; set; }
        public string? Expiry { get; set; }
    }
}
