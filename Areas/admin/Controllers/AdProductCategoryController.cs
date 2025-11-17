using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DA.Models;

namespace DA.Areas.admin.Controllers
{
    [Area("admin")]
    public class AdProductCategoryController : Controller
    {
        private readonly BanMayTinhContext _context;

        public AdProductCategoryController(BanMayTinhContext context)
        {
            _context = context;
        }

        // GET: admin/AdProductCategory
        public async Task<IActionResult> Index()
        {
            return View(await _context.TbProductCategories.ToListAsync());
        }

        // GET: admin/AdProductCategory/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbProductCategory = await _context.TbProductCategories
                .FirstOrDefaultAsync(m => m.CategoryId == id);
            if (tbProductCategory == null)
            {
                return NotFound();
            }

            return View(tbProductCategory);
        }

        // GET: admin/AdProductCategory/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: admin/AdProductCategory/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryId,Title,Description,Icon,SeoTitle,SeoDescription,SeoKeywords,CreatedBy,CreatedDate,ModifiedDate,Modifiedby")] TbProductCategory tbProductCategory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tbProductCategory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tbProductCategory);
        }

        // GET: admin/AdProductCategory/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbProductCategory = await _context.TbProductCategories.FindAsync(id);
            if (tbProductCategory == null)
            {
                return NotFound();
            }
            return View(tbProductCategory);
        }

        // POST: admin/AdProductCategory/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoryId,Title,Description,Icon,SeoTitle,SeoDescription,SeoKeywords,CreatedBy,CreatedDate,ModifiedDate,Modifiedby")] TbProductCategory tbProductCategory)
        {
            if (id != tbProductCategory.CategoryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tbProductCategory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TbProductCategoryExists(tbProductCategory.CategoryId))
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
            return View(tbProductCategory);
        }

        // GET: admin/AdProductCategory/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tbProductCategory = await _context.TbProductCategories
                .FirstOrDefaultAsync(m => m.CategoryId == id);
            if (tbProductCategory == null)
            {
                return NotFound();
            }

            return View(tbProductCategory);
        }

        // POST: admin/AdProductCategory/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tbProductCategory = await _context.TbProductCategories.FindAsync(id);
            if (tbProductCategory != null)
            {
                _context.TbProductCategories.Remove(tbProductCategory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TbProductCategoryExists(int id)
        {
            return _context.TbProductCategories.Any(e => e.CategoryId == id);
        }
    }
}
