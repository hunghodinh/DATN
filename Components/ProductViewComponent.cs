using DA.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DA.Components
{
    [ViewComponent(Name ="ProductView")]
    public class ProductViewComponent:ViewComponent
    {
        private BanMayTinhContext _connect;
        public ProductViewComponent(BanMayTinhContext connect)
        {
            _connect = connect;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var mnList = _connect.TbProducts.OrderBy(m => m.ProductId).ToList();
            return View(mnList);
        }
    }
    

}
