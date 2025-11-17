using DA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DA.Controllers
{
    public class ContactController : Controller
    {
        private readonly BanMayTinhContext _context;

        public ContactController(BanMayTinhContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(new TbContact());
        }

        [HttpPost]
        public IActionResult Index(TbContact contact)
        {
            if (ModelState.IsValid)
            {
                
                    contact.CreatedDate = DateTime.Now;
                    contact.ModifiedDate = DateTime.Now; // ✅ Gán thêm dòng này
                    contact.IsRead = false;

                    _context.TbContacts.Add(contact);
                    _context.SaveChanges();

                    return RedirectToAction("Index");
                
            }

            return View(contact);
        }

    }
}
