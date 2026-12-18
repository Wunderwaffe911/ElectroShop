using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectroShop.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название товара")]
        [StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Range(1, 10000000, ErrorMessage = "Цена должна быть больше 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Range(0, 100000, ErrorMessage = "Остаток не может быть отрицательным")]
        public int StockQuantity { get; set; }

        public string ImageUrl { get; set; } = "/images/no-image.png";

        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}