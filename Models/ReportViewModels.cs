using System;
using System.Collections.Generic;

namespace IMS.Models
{
    public class CurrentStockReportViewModel
    {
        public string ItemName { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public class StockTakeReportViewModel
    {
        public DateTime Date { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public int SystemQty { get; set; }
        public int CountedQty { get; set; }
        public int Variance { get; set; }
    }

    public class StockMovementReportViewModel
    {
        public DateTime Date { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string TransactionType { get; set; } = string.Empty; // In / Out
        public int Quantity { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }
}
