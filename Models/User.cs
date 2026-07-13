using System.ComponentModel.DataAnnotations;

namespace DukaanEase.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Username { get; set; }
        
        [Required]
        public string PasswordHash { get; set; }
        
        [Required]
        public string Salt { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string Role { get; set; } // "Admin" or "Cashier"
        
        public bool IsActive { get; set; } = true;
        
        [MaxLength(100)]
        public string Name { get; set; }
        
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }
        
        [MaxLength(100)]
        public string ShopName { get; set; }
        
        public string ProfilePicPath { get; set; }
    }
}
