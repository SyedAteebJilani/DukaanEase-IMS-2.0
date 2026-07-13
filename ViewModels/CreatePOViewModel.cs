using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DukaanEase.ViewModels
{
    public class CreatePOViewModel
    {
        [Required]
        public int SupplierId { get; set; }
        
        [Required]
        public List<POItemViewModel> Items { get; set; }
    }

    public class POItemViewModel
    {
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        [Range(1, 10000)]
        public int Quantity { get; set; }
        
        [Required]
        public decimal UnitPrice { get; set; }
    }
}
