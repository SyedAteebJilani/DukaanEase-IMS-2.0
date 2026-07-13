using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DukaanEase.ViewModels
{
    public class CheckoutRequest
    {
        public int? CustomerId { get; set; }
        
        public decimal DiscountAmount { get; set; }
        
        [Required]
        public List<CartItem> Items { get; set; }
    }

    public class CartItem
    {
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        [Range(1, 10000)]
        public int Quantity { get; set; }
        
        public decimal UnitPrice { get; set; }
    }
}
