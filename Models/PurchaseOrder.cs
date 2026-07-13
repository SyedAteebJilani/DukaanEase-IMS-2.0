using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DukaanEase.Models
{
    public enum POStatus
    {
        Pending,
        PartiallyReceived,
        Received
    }

    public class PurchaseOrder
    {
        public int Id { get; set; }
        
        public int SupplierId { get; set; }
        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }
        
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        
        public POStatus Status { get; set; } = POStatus.Pending;
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        
        public ICollection<PurchaseOrderItem> Items { get; set; }
    }
}
