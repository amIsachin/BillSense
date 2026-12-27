using BillSense.Application.Chat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Http.Features;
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
        public async Task Index(string question, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(question))
            {
                return;
            }

            var turns = Load();
            turns.Add(new ChatTurn("user", question));
            Save(turns);

            Response.ContentType = "text/plain; charset=utf-8";

            // Don't hold the output back; send it as it arrives.
            HttpContext.Features.Get<IHttpResponseBodyFeature>()?.DisableBuffering();

            var answer = "";
            await foreach (var chunk in assistant.StreamAsync(turns, cancellationToken))
            {
                answer += chunk;
                await Response.WriteAsync(chunk, cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);
            }

            turns.Add(new ChatTurn("assistant", answer));
            Save(turns);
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

        private void Save(List<ChatTurn> turns) =>
            HttpContext.Session.SetString(Key, JsonSerializer.Serialize(turns));

    }
}
