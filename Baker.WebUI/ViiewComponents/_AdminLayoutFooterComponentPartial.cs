using Microsoft.AspNetCore.Mvc;

namespace Baker.WebUI.ViiewComponents
{
    public class _AdminLayoutFooterComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
