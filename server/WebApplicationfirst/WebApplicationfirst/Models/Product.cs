using System.ComponentModel.DataAnnotations;

namespace WebApplicationfirst.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 1)]
        public string Name { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price Must be Greater than 0")]
        public decimal Price { get; set; }

        [StringLength(50)]
        public string Category { get; set; }
    }
}
