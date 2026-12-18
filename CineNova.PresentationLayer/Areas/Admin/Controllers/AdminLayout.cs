using Microsoft.AspNetCore.Mvc;

namespace CineNova.PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminLayout : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
