using Microsoft.AspNetCore.Mvc;

namespace Baker.WebUI.ViiewComponents
{
    public class _DefaultHeadComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    
    }
}
