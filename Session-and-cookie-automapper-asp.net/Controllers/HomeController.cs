using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Session_and_cookie_automapper_asp.net.Interfaces;
using Session_and_cookie_automapper_asp.net.Models.ViewModels;

namespace Session_and_cookie_automapper_asp.net.Controllers
{
    public class HomeController : Controller
    {
        private readonly INews _newsRepository;
        private readonly IMapper _mapper;

        public HomeController(INews newsRepository, IMapper mapper)
        {
            _newsRepository = newsRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var articles = await _newsRepository.GetAllArticlesAsync();
            var viewModel = _mapper.Map<IEnumerable<ArticleViewModel>>(articles);
            return View(viewModel);
        }


        [HttpPost]
        public IActionResult SaveSettings(string theme)
        {
            var allowedThemes = new[] { "light", "dark", "sepia" };

            if (!string.IsNullOrEmpty(theme) && allowedThemes.Contains(theme))
            {
                CookieOptions options = new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    HttpOnly = true,
                    IsEssential = true
                };

                Response.Cookies.Append("ThemePreference", theme, options);
            }

            return Redirect(Request.Headers["Referer"]);
        }
    }
}