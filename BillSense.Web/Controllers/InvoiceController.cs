using BillSense.Application.Invoices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BillSense.Web.Controllers
{
    [Authorize]
    public class InvoiceController(IInvoiceExtractor extractor) : Controller
    {
        // 2 MB, to save server memory
        private const long MaxSize = 2 * 1024 * 1024;
        private const long MaxSizeInBytes = 3 * 1024 * 1024;

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxSizeInBytes)]
        [EnableRateLimiting("limited")]
        public async Task<IActionResult> Index(IFormFile? file, CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0 || file.Length > MaxSize)
            {
                ViewBag.Error = "Choose an image up to 2 MB.";
                return View();
            }

            // Copy the file into memory; we don't save it to disk yet.
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream, cancellationToken);
            var bytes = memoryStream.ToArray();

            // Check the first bytes, because a file name can lie.
            var type = GetImageType(bytes);
            if (type is null)
            {
                ViewBag.Error = "Only JPG and PNG images are allowed.";
                return View();
            }

            // A data URL lets the browser show the image directly.
            ViewBag.Preview = $"data:{type};base64,{Convert.ToBase64String(bytes)}";

            try
            {
                ViewBag.Invoice = await extractor.ExtractAsync(bytes, type, cancellationToken);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Could not read the invoice: " + ex.Message;
            }

            return View();
        }

        private static string? GetImageType(byte[] b)
        {
            if (b.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF })) return "image/jpeg";
            if (b.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 })) return "image/png";
            return null;
        }
    }
}
