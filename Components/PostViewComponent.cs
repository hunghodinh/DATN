using DA.Models;
using Microsoft.AspNetCore.Mvc;

namespace DA.Components
{
    [ViewComponent(Name = "PostView")]
    public class PostViewComponent:ViewComponent
    {
        private BanMayTinhContext _connect;
        public PostViewComponent(BanMayTinhContext connect)
        {
            _connect = connect;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var mnList = _connect.TbPosts.OrderBy(m => m.PostId).Take(2).ToList();
            return View(mnList);
        }
    }
}
