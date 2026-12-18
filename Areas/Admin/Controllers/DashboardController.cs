using Microsoft.AspNetCore.Mvc;

namespace MakerStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index() => View();
    }

}