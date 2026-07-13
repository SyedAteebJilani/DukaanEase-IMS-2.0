using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DukaanEase.Models
{
    public class Customer
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        
        [MaxLength(50)]
        public string Phone { get; set; }
        
        [EmailAddress]
        public string Email { get; set; }
        
        public ICollection<Sale> Sales { get; set; }
    }
}
