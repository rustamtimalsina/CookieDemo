using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CookieDemo.Controllers
{
    [Authorize]   // restrict access to logged-in users only
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
