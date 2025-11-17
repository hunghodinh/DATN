using DA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Thêm thư viện này
using X.PagedList;

namespace DA.Controllers
{
    public class BlogController : Controller
    {
        private readonly BanMayTinhContext _context;

        public BlogController(BanMayTinhContext context)
        {
            _context = context;
        }

        public IActionResult Index(int? page, int? categoryId)
        {
            int pageNumber = (page.HasValue && page.Value > 0) ? page.Value : 1;
            int pageSize = 4;
            var postsQuery = _context.TbPosts
                .Include(p => p.CategoryPost) // Tương tự .Include(p => p.Category)
                .Where(p => p.IsActive == true); // Lọc các bài viết active

            if (categoryId.HasValue)
            {
                postsQuery = postsQuery.Where(p => p.CategoryPostId.HasValue && p.CategoryPostId == categoryId.Value);
            }
            var pagedPosts = postsQuery.OrderBy(p => p.PostId) // Tương tự .OrderBy(p => p.ProductId)
                                       .ToPagedList(pageNumber, pageSize);

            var categoriesWithCount = _context.TbCategoryPosts
                .Select(c => new {
                    Category = c, // Đối tượng TbCategoryPost
                    PostCount = c.TbPosts.Count(p => p.IsActive == true) // Đếm TbPosts
                }).ToList();
            ViewBag.Categories = categoriesWithCount;
            ViewBag.CurrentCategory = categoryId;

            return View(pagedPosts);
        }
        // Action Details đã được tối ưu (bỏ LoadCategories)
        public IActionResult Details(int id)
        {
            var post = _context.TbPosts
                .Include(p => p.CategoryPost)
                .FirstOrDefault(p => p.PostId == id && p.IsActive == true);
; 

            return View(post);
        }

    }
}