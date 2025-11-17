using DA.Models;
using Microsoft.AspNetCore.Mvc;

namespace DA.Controllers
{
    public class CustomerController : Controller
    {
        private readonly BanMayTinhContext _context;

        public CustomerController(BanMayTinhContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(TbCustomer user)
        {
            if (user == null)
            {
                return NotFound();

            }
            var check =_context.TbCustomers.Where(m=>m.UserName == user.UserName).FirstOrDefault();
            if (check != null) {
                return RedirectToAction("Register", "Customer");
            }
            user.Password = user.Password;
            _context.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Login", "Customer");
        }
    }
}
