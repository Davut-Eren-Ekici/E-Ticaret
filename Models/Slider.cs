using System.ComponentModel.DataAnnotations;

namespace E_Ticaret.Models
{
    public class Slider
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Subtitle { get; set; }

        [StringLength(300)]
        public string? TargetUrl { get; set; }

        [StringLength(300)]
        public string? ImageUrl { get; set; }

        public int SortOrder { get; set; } = 1;

        public bool IsActive { get; set; } = true;
    }
}