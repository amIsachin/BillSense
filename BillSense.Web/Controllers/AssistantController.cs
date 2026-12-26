using BillSense.Application.Chat;
using Microsoft.AspNetCore.Mvc;

namespace BillSense.Web.Controllers
{
    public class AssistantController(IAssistantService assistant) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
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
