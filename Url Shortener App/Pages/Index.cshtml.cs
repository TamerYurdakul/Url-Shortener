using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Url_Shortener_App.Data;

namespace Url_Shortener_App.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public IndexModel(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [BindProperty]
        [Required(ErrorMessage = "URL zorunludur.")]
        [Url(ErrorMessage = "Geçerli bir URL giriniz.")]
        public string OriginalUrl { get; set; } = string.Empty;

        public string? ShortUrlResult { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            if (!OriginalUrl.StartsWith("http://") && !OriginalUrl.StartsWith("https://"))
            {
                ModelState.AddModelError(nameof(OriginalUrl), "URL 'http://' veya 'https://' ile baþlamalý.");
                return Page();
            }

            var code = await GenerateUniqueCodeAsync(6);
            var userId = _userManager.GetUserId(User);

            var entity = new ShortUrl
            {
                Code = code,
                OriginalUrl = OriginalUrl,
                CreatedByUserId = userId
            };

            _db.ShortUrls.Add(entity);
            await _db.SaveChangesAsync();

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            ShortUrlResult = $"{baseUrl}/{code}";

            ModelState.Clear();
            return Page();
        }

        private async Task<string> GenerateUniqueCodeAsync(int length)
        {
            const string alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var rnd = new Random();

            while (true)
            {
                var code = new string(Enumerable.Repeat(alphabet, length)
                    .Select(s => s[rnd.Next(s.Length)]).ToArray());

                var exists = await _db.ShortUrls.AnyAsync(x => x.Code == code);
                if (!exists) return code;
            }
        }
    }
}