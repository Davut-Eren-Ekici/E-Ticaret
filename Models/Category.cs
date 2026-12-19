using System.ComponentModel.DataAnnotations;

namespace E_Ticaret.Models
{
    public class Category
    {
        // Veritabanında birincil anahtar (Primary Key) olur; her kayda benzersiz numara verir.
        public int Id { get; set; }

        // [Required] bu alanın boş geçilemeyeceğini, [StringLength] en fazla 100 karakter olacağını belirtir.
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(120)]
        public string Slug { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        // Bir kategorinin birden fazla ürünü olabilir (bire-çok ilişki).
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}