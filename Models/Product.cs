using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DukaanEase.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(150)]
        public string Name { get; set; }
        
        [MaxLength(100)]
        public string CompanyBrand { get; set; }
        
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal BuyingPrice { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; }
        
        public int StockQuantity { get; set; }
        
        public int LowStockThreshold { get; set; }
        
        public int? SupplierId { get; set; }
        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }
        
        public string QRCodeImagePath { get; set; }
        
        [MaxLength(100)]
        public string ManufacturerBarcode { get; set; }
    }
}
