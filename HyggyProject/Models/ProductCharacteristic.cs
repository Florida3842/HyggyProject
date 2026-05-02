using System.ComponentModel.DataAnnotations;

namespace HyggyProject.Models
{
    public class ProductCharacteristic
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        [Required]
        public string Label { get; set; } = null!;

        [Required]
        public string Value { get; set; } = null!;

        public int SortOrder { get; set; }
    }
}
