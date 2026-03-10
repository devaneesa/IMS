using System.ComponentModel.DataAnnotations;

namespace IMS.Models
{
    public class StockTakeItemViewModel
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public int SystemQty { get; set; }
        public int? CountedQty { get; set; }
        public int Variance => (CountedQty ?? 0) - SystemQty;
    }

    public class StockTakeSubmissionViewModel
    {
        public List<StockTakeRow> Items { get; set; } = new();
    }

    public class StockTakeRow
    {
        public int ItemId { get; set; }
        public int CountedQty { get; set; }
        public int SystemQty { get; set; }
    }
}
