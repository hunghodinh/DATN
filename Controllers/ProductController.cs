using DA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList;

namespace DA.Controllers
{
    public class ProductController : Controller
    {
        private readonly BanMayTinhContext _context;

        public ProductController(BanMayTinhContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? page, int? categoryId, string? searchString)
        {
            int pageNumber = page ?? 1;
            int pageSize = 6;
            var productsQuery = _context.TbProducts
                .Include(p => p.Category)
                .Where(p => p.IsActive);
            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                string searchLower = searchString.ToLower();
                productsQuery = productsQuery.Where(p =>
                    p.Title != null && p.Title.ToLower().Contains(searchLower)
                );
            }
            var pagedProducts = productsQuery.OrderBy(p => p.ProductId).ToPagedList(pageNumber, pageSize);
            var categoriesWithCount = _context.TbProductCategories
                .Select(c => new {
                    Category = c, // Đối tượng Category
                    ProductCount = c.TbProducts.Count(p => p.IsActive)
                }).ToList();

            ViewBag.Categories = categoriesWithCount; 

            ViewBag.CurrentCategory = categoryId;
            ViewBag.CurrentFilter = searchString;

            return View(pagedProducts);
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // ĐÂY LÀ PHẦN CẦN SỬA:
            var tbProduct = await _context.TbProducts
                .Include(t => t.Category)      // Tải danh mục
                .Include(p => p.TbProductImgs) // <--- DÒNG NÀY QUAN TRỌNG NHẤT
                .FirstOrDefaultAsync(m => m.ProductId == id);

            if (tbProduct == null)
            {
                return NotFound();
            }

            return View(tbProduct);
        }
    }
}
