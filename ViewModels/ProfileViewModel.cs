using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace DukaanEase.ViewModels
{
    public class ProfileViewModel
    {
        public string Username { get; set; }
        
        [MaxLength(100)]
        public string Name { get; set; }
        
        [EmailAddress]
        public string Email { get; set; }
        
        [MaxLength(100)]
        public string ShopName { get; set; }
        
        public string ProfilePicPath { get; set; }
        
        public IFormFile ProfilePic { get; set; }
        
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }
        
        [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
