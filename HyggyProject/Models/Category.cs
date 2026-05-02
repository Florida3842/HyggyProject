using System.ComponentModel.DataAnnotations;

namespace HyggyProject.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
        public string? Image { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
