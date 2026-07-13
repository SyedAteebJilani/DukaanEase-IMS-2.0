using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DukaanEase.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string CompanyName { get; set; }
        
        [MaxLength(100)]
        public string ContactPerson { get; set; }
        
        [MaxLength(50)]
        public string Phone { get; set; }
        
        [EmailAddress]
        public string Email { get; set; }
        
        public string Address { get; set; }
        
        public ICollection<Product> Products { get; set; }
    }
}
