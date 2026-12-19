using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_Ticaret.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(180)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(60)]
        public string Sku { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string? Description { get; set; }

        public string? TechnicalSpecs { get; set; }

        [StringLength(300)]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}