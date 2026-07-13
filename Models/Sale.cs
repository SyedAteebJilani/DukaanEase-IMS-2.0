using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DukaanEase.Models
{
    public class Sale
    {
        public int Id { get; set; }
        
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }
        
        public int CashierId { get; set; }
        [ForeignKey("CashierId")]
        public User Cashier { get; set; }
        
        public int? CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }
        
        public string ReceiptQRCodePath { get; set; }
        
        public ICollection<SaleItem> SaleItems { get; set; }
    }
}
