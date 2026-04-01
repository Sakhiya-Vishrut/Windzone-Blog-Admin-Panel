using Microsoft.AspNetCore.Mvc;

namespace MetacortexITAdminPanel.Controllers
{
    public class DashboardController : Controller
    {
        [HttpGet]
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
