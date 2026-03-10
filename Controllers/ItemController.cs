using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//using IMS.Data;
using IMS.Models;

namespace IMS.Controllers
{
    public class ItemController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ItemController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Item/ManageItem
        public async Task<IActionResult> ManageItem()
        {
            List<ItemModel> Itemlist = new List<ItemModel>();
            var items = await _context.Items.ToListAsync();
            if(items != null && items.Count > 0)
            {
                foreach (var item in items) 
                {
                    ItemModel newItem = new ItemModel();
                    newItem.Id = item.ItemId;
                    newItem.Name = item.ItemName;
                    newItem.ItemCode = item.ItemCode;
                    newItem.Description = item.Category;
                    newItem.Price = item.Price;
                    newItem.Quantity = item.Quantity;
                    Itemlist.Add(newItem);
                }
            }
            return View(Itemlist);
        }

        // GET: Item/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Item/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,ItemCode,Description,Price")] ItemModel item)
        {
            if (ModelState.IsValid)
            {
                // Duplication check
                if (await _context.Items.AnyAsync(i => i.ItemCode == item.ItemCode))
                {
                    ModelState.AddModelError("ItemCode", "Item Code already exists.");
                    return View(item);
                }

                Item newItem = new Item();
                newItem.ItemName = item.Name.Trim();
                newItem.ItemCode = item.ItemCode.Trim();
                newItem.Category = item.Description?.Trim();
                newItem.Price = item.Price;
                newItem.Quantity = 0; // Quantity starts at 0, updated via Stock movements
                newItem.CreatedDate = DateTime.Now;
                _context.Add(newItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(ManageItem));
            }
            return View(item);
        }

        // GET: Item/Edit/5
        public async Task<IActionResult> EditItem(int? id)
        {
            if (id == null) return NotFound();
            ItemModel model = new ItemModel();
            var item = await _context.Items.FindAsync(id);
            if (item != null) 
            {
                model.Id = item.ItemId;
                model.Name = item.ItemName;
                model.ItemCode = item.ItemCode;
                model.Description = item.Category;
                model.Price = item.Price;
                model.Quantity = item.Quantity;
            }

            if (item == null) return NotFound();

            return View(model);
        }

        // POST: Item/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditItem(int id, [Bind("Id,Name,ItemCode,Description,Price")] ItemModel item)
        {
            if (id != item.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(item);
            }

            try
            {
                // Duplication check (excluding current item)
                if (await _context.Items.AnyAsync(i => i.ItemCode == item.ItemCode && i.ItemId != id))
                {
                    ModelState.AddModelError("ItemCode", "Item Code already exists.");
                    return View(item);
                }

                var updateItem = await _context.Items.FindAsync(id);

                if (updateItem == null)
                {
                    return NotFound();
                }

                updateItem.ItemName = item.Name;
                updateItem.ItemCode = item.ItemCode;
                updateItem.Category = item.Description;
                updateItem.Price = item.Price;
                // updateItem.Quantity remains unchanged here

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(ManageItem));
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Unable to update item. Please try again.");
                return View(item);
            }

        }

        // GET: Item/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.Items
                .FirstOrDefaultAsync(m => m.ItemId == id);
            if (item == null) return NotFound();

            return View(item);
        }

        // POST: Item/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item != null)
            {
                _context.Items.Remove(item);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ManageItem));
        }

        private bool ItemExists(int id)
        {
            return _context.Items.Any(e => e.ItemId == id);
        }
    }
}
