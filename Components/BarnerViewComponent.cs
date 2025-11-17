using DA.Models;
using Microsoft.AspNetCore.Mvc;

namespace DA.Components
{
    [ViewComponent(Name = "BarnerView")]
    public class BarnerViewComponent:ViewComponent
    {
        private BanMayTinhContext _connect;
        public BarnerViewComponent(BanMayTinhContext connect)
        {
            _connect = connect;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var mnList = _connect.TbImageQcs.OrderBy(m=>m.Id).ToList(); 
            return View(mnList);
        }
    }
}
