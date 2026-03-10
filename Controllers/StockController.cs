using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using IMS.Models;

namespace IMS.Controllers
{
    public class StockController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Stock/ManageStock
        public IActionResult ManageStock()
        {
            return RedirectToAction(nameof(StockBalance));
        }

        // GET: Stock/StockIn
        public async Task<IActionResult> StockIn()
        {
            ViewBag.Items = new SelectList(await _context.Items.ToListAsync(), "ItemId", "ItemName");
            return View(new StockTransactionViewModel { TransactionType = "IN" });
        }

        // POST: Stock/StockIn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StockIn(StockTransactionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var transaction = new StockTransaction
                {
                    ItemId = model.ItemId,
                    Quantity = model.Quantity,
                    TransactionType = "IN",
                    TransactionDate = model.Date,
                    Reference = model.Reference,
                    Remarks = model.Remarks
                };

                _context.Add(transaction);

                // Update Item quantity
                var item = await _context.Items.FindAsync(model.ItemId);
                if (item != null)
                {
                    item.Quantity += model.Quantity;
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(StockBalance));
            }

            ViewBag.Items = new SelectList(await _context.Items.ToListAsync(), "ItemId", "ItemName", model.ItemId);
            return View(model);
        }

        // GET: Stock/StockOut
        public async Task<IActionResult> StockOut()
        {
            ViewBag.Items = new SelectList(await _context.Items.ToListAsync(), "ItemId", "ItemName");
            return View(new StockTransactionViewModel { TransactionType = "OUT" });
        }

        // POST: Stock/StockOut
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StockOut(StockTransactionViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if sufficient stock exists
                var balance = await GetItemBalance(model.ItemId);
                if (balance < model.Quantity)
                {
                    ModelState.AddModelError("Quantity", $"Insufficient stock. Current balance: {balance}");
                }
                else
                {
                    var transaction = new StockTransaction
                    {
                        ItemId = model.ItemId,
                        Quantity = model.Quantity,
                        TransactionType = "OUT",
                        TransactionDate = model.Date,
                        Reference = model.Reference,
                        Remarks = model.Remarks
                    };

                    _context.Add(transaction);

                    // Update Item quantity
                    var item = await _context.Items.FindAsync(model.ItemId);
                    if (item != null)
                    {
                        item.Quantity -= model.Quantity;
                    }

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(StockBalance));
                }
            }

            ViewBag.Items = new SelectList(await _context.Items.ToListAsync(), "ItemId", "ItemName", model.ItemId);
            return View(model);
        }

        // GET: Stock/StockBalance
        public async Task<IActionResult> StockBalance()
        {
            var items = await _context.Items.ToListAsync();
            var transactions = await _context.StockTransactions.ToListAsync();

            var model = items.Select(item => new StockBalanceViewModel
            {
                ItemId = item.ItemId,
                ItemName = item.ItemName,
                SKU = item.ItemCode,
                CurrentQuantity = item.Quantity,
                StockIn = transactions.Where(t => t.ItemId == item.ItemId && t.TransactionType == "IN").Sum(t => t.Quantity),
                StockOut = transactions.Where(t => t.ItemId == item.ItemId && t.TransactionType == "OUT").Sum(t => t.Quantity)
            }).ToList();

            return View(model);
        }

        // GET: Stock/StockStatus
        public async Task<IActionResult> StockStatus()
        {
            var items = await _context.Items.ToListAsync();
            var transactions = await _context.StockTransactions.ToListAsync();
            
            var graphData = await _context.StockGraphData
                .FromSqlRaw("EXEC GetStockGraphData")
                .ToListAsync();

            var itemBalances = items.Select(item => new StockBalanceViewModel
            {
                ItemId = item.ItemId,
                ItemName = item.ItemName,
                SKU = item.ItemCode,
                CurrentQuantity = item.Quantity,
                StockIn = transactions.Where(t => t.ItemId == item.ItemId && t.TransactionType == "IN").Sum(t => t.Quantity),
                StockOut = transactions.Where(t => t.ItemId == item.ItemId && t.TransactionType == "OUT").Sum(t => t.Quantity)
            }).ToList();

            var viewModel = new StockStatusViewModel
            {
                TotalItems = items.Count,
                LowStockCount = itemBalances.Count(b => b.Balance < 10), // Threshold = 10
                ItemBalances = itemBalances,
                GraphData = graphData
            };

            return View(viewModel);
        }

        private async Task<int> GetItemBalance(int itemId)
        {
            var transactions = await _context.StockTransactions
                .Where(t => t.ItemId == itemId)
                .ToListAsync();

            int stockIn = transactions.Where(t => t.TransactionType == "IN").Sum(t => t.Quantity);
            int stockOut = transactions.Where(t => t.TransactionType == "OUT").Sum(t => t.Quantity);

            return stockIn - stockOut;
        }
    }
}
