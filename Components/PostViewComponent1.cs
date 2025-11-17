using DA.Models;
using Microsoft.AspNetCore.Mvc;

namespace DA.Components
{
    [ViewComponent(Name = "PostView1")]
    public class PostViewComponent1: ViewComponent
    {
        private BanMayTinhContext _connect;
        public PostViewComponent1(BanMayTinhContext connect)
        {
            _connect = connect;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var mnList = _connect.TbPosts
                          .OrderByDescending(m => m.CreatedDate)
                          .Take(3)
                          .ToList();
            return View(mnList);
        }
    }
}
