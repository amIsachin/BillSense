using BillSense.Application.Chat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BillSense.Web.Controllers
{
    [Authorize]
    public class AssistantController(IAssistantService assistant) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [EnableRateLimiting("limited")]
        public async Task<IActionResult> Index(string question, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(question))
            {
                ViewBag.Answer = await assistant.AskAsync(question, cancellationToken);
            }

            return View();
        }
    }
}
