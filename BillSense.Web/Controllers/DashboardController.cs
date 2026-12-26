using Microsoft.AspNetCore.Mvc;

namespace BillSense.Web.Controllers
{
    public class DashboardController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
