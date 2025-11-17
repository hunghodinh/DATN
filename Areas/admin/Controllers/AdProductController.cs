using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DA.Models;
using X.PagedList;

namespace DA.Areas.admin.Controllers
{
    [Area("admin")]
    public class AdProductController : Controller
    {
        private readonly BanMayTinhContext _context;

        public AdProductController(BanMayTinhContext context)
        {
            _context = context;
        }
        // GET: admin/AdProduct
        public async Task<IActionResult> Index(int? page, string searchString)
        {
            // 1. Lưu lại từ khóa tìm kiếm
            ViewData["CurrentFilter"] = searchString;

            // 2. Cấu hình trang
            int pageNumber = page ?? 1;
            int pageSize = 5;

            // 3. Lấy query gốc
            // Khai báo tường minh kiểu dữ liệu để "kích hoạt" System.Linq
            IQueryable<TbProduct> productsQuery = _context.TbProducts
                                                            .AsNoTracking()
                                                            .Where(t => t.IsActive)
                                                            .Include(t => t.Category)
                                                            .OrderBy(t => t.ProductId);

            if (!String.IsNullOrEmpty(searchString))
            {
                string searchLower = searchString.ToLower();
                productsQuery = productsQuery.Where(p =>
                    p.Description != null && // 1. Kiểm tra null
                    p.Description.ToLower().Contains(searchLower) // 2. So sánh
                );
            }
            var pagedProducts = await productsQuery.ToPagedListAsync(pageNumber, pageSize);
            return View(pagedProducts);
        }

        // GET: admin/AdProduct/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbProduct = await _context.TbProducts
                .Include(t => t.Category)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (tbProduct == null)
            {
                return NotFound();
            }

            return View(tbProduct);
        }

        // GET: admin/AdProduct/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.TbProductCategories, "CategoryId", "CategoryId");
            return View();
        }

        // POST: admin/AdProduct/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,Title,ProductCode,Description,Detail,Image,Price,PriceSale,Quantity,IsHome,IsSale,IsHot,CategoryId,SeoTitle,SeoDescription,SeoKeywords,Modifiedby,CreatedBy,CreatedDate,ModifiedDate,Alias,IsActive,ViewCount")] TbProduct tbProduct)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tbProduct);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.TbProductCategories, "CategoryId", "CategoryId", tbProduct.CategoryId);
            return View(tbProduct);
        }

        // GET: admin/AdProduct/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbProduct = await _context.TbProducts.FindAsync(id);
            if (tbProduct == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.TbProductCategories, "CategoryId", "CategoryId", tbProduct.CategoryId);
            return View(tbProduct);
        }

        // POST: admin/AdProduct/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,Title,ProductCode,Description,Detail,Image,Price,PriceSale,Quantity,IsHome,IsSale,IsHot,CategoryId,SeoTitle,SeoDescription,SeoKeywords,Modifiedby,CreatedBy,CreatedDate,ModifiedDate,Alias,IsActive,ViewCount")] TbProduct tbProduct)
        {
            if (id != tbProduct.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tbProduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TbProductExists(tbProduct.ProductId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.TbProductCategories, "CategoryId", "CategoryId", tbProduct.CategoryId);
            return View(tbProduct);
        }

        // GET: admin/AdProduct/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var mn = _context.TbProducts.Find(id);
            if (mn == null)
            {
                return NotFound();
            }
            return View(mn);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var pr = _context.TbProducts.Find(id);
            if (pr == null)
            {
                return NotFound();
            }

            _context.TbProducts.Remove(pr);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // Add this private method to the AdProductController class to fix the CS0103 error.
        private bool TbProductExists(int id)
        {
            return _context.TbProducts.Any(e => e.ProductId == id);
        }

    }
}
