using System.ComponentModel.DataAnnotations;

namespace HyggyProject.Models
{
    public class Review
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        [Required]
        public string Author { get; set; } = null!;

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        public string Text { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
