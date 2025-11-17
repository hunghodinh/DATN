using Microsoft.AspNetCore.Mvc;

namespace DA.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
