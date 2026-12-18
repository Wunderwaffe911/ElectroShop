using System.ComponentModel.DataAnnotations;

namespace ElectroShop.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите ФИО")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите Email")]
        [EmailAddress(ErrorMessage = "Некорректный Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "User"; // "User" или "Admin"

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}