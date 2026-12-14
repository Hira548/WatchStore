using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WatchStore.Models
{
    public class Watch
    {
        [Key]
        public int WatchID { get; set; }

        [Required(ErrorMessage = "Brand is required")]
        [Column(TypeName = "nvarchar(50)")]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model name is required")]
        [Display(Name = "Model Name")]
        [Column(TypeName = "nvarchar(100)")]
        public string ModelName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Color is required")]
        [Column(TypeName = "nvarchar(30)")]
        public string Color { get; set; } = string.Empty;

        [Range(1, 10000000, ErrorMessage = "Price must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Release Date")]
        public DateTime ReleaseDate { get; set; }

        [Column(TypeName = "nvarchar(300)")]
        public string? ImagePath { get; set; }
    }
}