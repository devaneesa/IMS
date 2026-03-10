using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//using IMS.Data;
using IMS.Models;

namespace IMS.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult ManageReports()
        {
            return View();
        }

        public async Task<IActionResult> CurrentStock()
        {
            var report = await _context.Items
                .Select(i => new CurrentStockReportViewModel
                {
                    ItemName = i.ItemName,
                    ItemCode = i.ItemCode,
                    Price = i.Price,
                    Quantity = i.Quantity
                })
                .ToListAsync();

            return View(report);
        }

        public async Task<IActionResult> StockTakeReport()
        {
            var report = await _context.StockTakes
                .Include(st => st.Item)
                .OrderByDescending(st => st.StockTakeDate)
                .Select(st => new StockTakeReportViewModel
                {
                    Date = st.StockTakeDate,
                    ItemName = st.Item != null ? st.Item.ItemName : "Unknown",
                    ItemCode = st.Item != null ? st.Item.ItemCode : "N/A",
                    SystemQty = st.SystemQty,
                    CountedQty = st.CountedQty,
                    Variance = st.Variance
                })
                .ToListAsync();

            return View(report);
        }

        public async Task<IActionResult> StockMovement(DateTime? startDate, DateTime? endDate)
        {
            var query = _context.StockTransactions
                .Include(st => st.Item)
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(st => st.TransactionDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(st => st.TransactionDate <= endDate.Value);
            }

            var report = await query
                .OrderByDescending(st => st.TransactionDate)
                .Select(st => new StockMovementReportViewModel
                {
                    Date = st.TransactionDate,
                    ItemName = st.Item != null ? st.Item.ItemName : "Unknown",
                    ItemCode = st.Item != null ? st.Item.ItemCode : "N/A",
                    TransactionType = st.TransactionType,
                    Quantity = st.Quantity,
                    Reference = st.Reference ?? "",
                    Remarks = st.Remarks ?? ""
                })
                .ToListAsync();

            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View(report);
        }
    }
}
