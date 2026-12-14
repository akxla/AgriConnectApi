using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnectApi.Models;

        public class Quotation
    {
        [Key]
        public int QuotationID { get; set; }

        [Required]
        public int RequestID { get; set; }
        [ForeignKey(nameof(RequestID))]
        public SupplyRequest? Request { get; set; }

        [Required]
        public int SupplierID { get; set; }

        [ForeignKey(nameof(SupplierID))]
        public User? Supplier { get; set; }
        
        [Required]
        public int ProductID { get; set; }

        [ForeignKey(nameof(ProductID))]
        public Product? Product { get; set; }

        [Required]
        public decimal PricePerUnit { get; set; }

        [Required]
        public decimal StockQuantity { get; set; }
        
        [Required]
        public DateTime EstimatedDate { get; set; }

        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

        [Required]
        [MaxLength(20)]
        public string VerificationStatus { get; set; } = string.Empty;
        // By Agri-Officer: Pending, Approved, Rejected

        public string OrderSelectionStatus  { get; set; } = string.Empty;
        // Farmers decision about ordering: No, Pending, Yes
    }