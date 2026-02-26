using Microsoft.AspNetCore.Mvc;

namespace Session_and_cookie_automapper_asp.net.ViewComponents
{
    public class ThemeSettingsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            string currentTheme = Request.Cookies["ThemePreference"] ?? "light";
            return View("Default", currentTheme);
        }
    }
}