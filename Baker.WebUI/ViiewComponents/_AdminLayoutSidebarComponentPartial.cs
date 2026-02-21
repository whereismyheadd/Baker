using Microsoft.AspNetCore.Mvc;

namespace Baker.WebUI.ViiewComponents
{
    public class _AdminLayoutSidebarComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
