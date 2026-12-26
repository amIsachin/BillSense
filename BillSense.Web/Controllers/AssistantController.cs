using BillSense.Application.Chat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;

namespace BillSense.Web.Controllers
{
    [Authorize]
    public class AssistantController(IAssistantService assistant) : Controller
    {
        private const string Key = "chat";


        [HttpGet]
        public IActionResult Index()
        {
            return View(Load());
        }

        [HttpPost]
        [EnableRateLimiting("limited")]
        public async Task<IActionResult> Index(string question, CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(question))
            {
                var turns = Load();
                turns.Add(new ChatTurn("user", question));
                turns.Add(new ChatTurn("assistant", await assistant.AskAsync(turns, cancellationToken)));
                HttpContext.Session.SetString(Key, JsonSerializer.Serialize(turns));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(Key);
            return RedirectToAction(nameof(Index));
        }

        private List<ChatTurn> Load() =>
            JsonSerializer.Deserialize<List<ChatTurn>>(HttpContext.Session.GetString(Key) ?? "[]")!;

    }
}
