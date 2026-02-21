using Microsoft.AspNetCore.Mvc;

namespace Baker.WebUI.ViiewComponents
{
    public class _AdminLayoutNavbarComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke ()
        {
            return View();
                
        }
    }
}
