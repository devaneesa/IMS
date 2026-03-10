using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IMS.Models
{
    public class StockTransactionViewModel
    {
        [Required(ErrorMessage = "Please select an item")]
        [DisplayName("Item")]
        public int ItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? Reference { get; set; }

        [StringLength(200)]
        public string? Remarks { get; set; }

        public string? TransactionType { get; set; } // "IN" or "OUT"
    }

    public class StockBalanceViewModel
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public int StockIn { get; set; }
        public int StockOut { get; set; }
        public int CurrentQuantity { get; set; }
        public int Balance => CurrentQuantity;
    }

    public class StockGraphViewModel
    {
        public DateTime TransactionDate { get; set; }
        public int TotalStockIn { get; set; }
        public int TotalStockOut { get; set; }
    }

    public class StockStatusViewModel
    {
        public int TotalItems { get; set; }
        public int LowStockCount { get; set; }
        public List<StockBalanceViewModel> ItemBalances { get; set; } = new();
        public List<StockGraphViewModel> GraphData { get; set; } = new();
    }
}
