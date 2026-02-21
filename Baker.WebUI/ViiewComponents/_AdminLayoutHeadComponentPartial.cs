using Microsoft.AspNetCore.Mvc;

namespace Baker.WebUI.ViiewComponents
{
    public class _AdminLayoutHeadComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}

//ViewComponents -> class
//shared-component-aynı isimle klasör - default view
//@await Component.InvokeAsync("_AdminLayoutComponentPartial")