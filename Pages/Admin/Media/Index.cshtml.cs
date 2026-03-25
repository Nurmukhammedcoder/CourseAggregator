using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CourseAggregator.Data;
using CourseAggregator.Models;
using System.Security.Claims;

namespace CourseAggregator.Pages.Admin.Media
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public IndexModel(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public List<MediaFile> MediaList { get; set; } = new();

        [BindProperty]
        public IFormFile? UploadFile { get; set; }

        public async Task OnGetAsync()
        {
            MediaList = await _context.MediaFiles.OrderByDescending(m => m.UploadedAt).ToListAsync();
        }

        public async Task<IActionResult> OnPostUploadAsync()
        {
            if (UploadFile == null || UploadFile.Length == 0)
            {
                ModelState.AddModelError("UploadFile", "Âûבונטעו פאיכ");
                return Page();
            }

            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(UploadFile.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await UploadFile.CopyToAsync(stream);
            }

            var media = new MediaFile
            {
                FileName = UploadFile.FileName,
                FilePath = "/uploads/" + uniqueFileName,
                FileSize = UploadFile.Length,
                ContentType = UploadFile.ContentType,
                UploadedAt = DateTime.UtcNow,
                UploadedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown"
            };
            _context.MediaFiles.Add(media);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var media = await _context.MediaFiles.FindAsync(id);
            if (media == null) return NotFound();

            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, media.FilePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }

            _context.MediaFiles.Remove(media);
            await _context.SaveChangesAsync();
            return RedirectToPage();
        }
    }
}