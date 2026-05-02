using System.ComponentModel.DataAnnotations;

namespace HyggyProject.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Article { get; set; } = null!;

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Slug { get; set; } = null!;

        [Required]
        public string Brand { get; set; } = null!;

        [Range(typeof(decimal), "0", "99999999")]
        public decimal Price { get; set; }

        public decimal? OldPrice { get; set; }

        public bool IsNew { get; set; }
        public bool IsAlwaysLowPrice { get; set; }
        public bool IsGreatDeal { get; set; }
        public bool HasDelivery { get; set; }
        public bool InStock { get; set; }

        public string? ShortDescription { get; set; }
        public string? Description { get; set; }
        public DateTime? PromoEndDate { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ProductCharacteristic> Characteristics { get; set; } = new List<ProductCharacteristic>();
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
