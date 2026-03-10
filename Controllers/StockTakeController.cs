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
    public class StockTakeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockTakeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: StockTake
        public async Task<IActionResult> Index()
        {
            var items = await _context.Items
                .Select(i => new StockTakeItemViewModel
                {
                    ItemId = i.ItemId,
                    ItemName = i.ItemName,
                    ItemCode = i.ItemCode,
                    SystemQty = i.Quantity
                })
                .ToListAsync();

            return View(items);
        }

        // POST: StockTake/Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(StockTakeSubmissionViewModel model)
        {
            if (model == null || model.Items == null || !model.Items.Any())
            {
                return RedirectToAction(nameof(Index));
            }

            foreach (var itemRow in model.Items)
            {
                // 1. Create StockTake record
                var stockTake = new StockTake
                {
                    ItemId = itemRow.ItemId,
                    SystemQty = itemRow.SystemQty,
                    CountedQty = itemRow.CountedQty,
                    Variance = itemRow.CountedQty - itemRow.SystemQty,
                    StockTakeDate = DateTime.Now
                };
                _context.StockTakes.Add(stockTake);

                // 2. Update Item stock quantity
                var item = await _context.Items.FindAsync(itemRow.ItemId);
                if (item != null)
                {
                    item.Quantity = itemRow.CountedQty;
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Stock take saved successfully and inventory updated.";
            
            return RedirectToAction(nameof(Index));
        }
    }
}
