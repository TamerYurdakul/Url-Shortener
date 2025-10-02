
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Url_Shortener_App.Data;

namespace Url_Shortener_App.Pages.Links
{
    [Authorize]
    public class ManageModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public ManageModel(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public record Row(int Id, string Short, string Original, long Clicks, DateTime? LastAccessedAt);
        public List<Row> Items { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User)!;
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            Items = await _db.ShortUrls
                .Where(x => x.CreatedByUserId == userId)
                .OrderByDescending(x => x.Id)
                .Select(x => new Row(
                    x.Id,
                    $"{baseUrl}/{x.Code}",
                    x.OriginalUrl,
                    x.Clicks,
                    x.LastAccessedAt))
                .ToListAsync();
        }

        public async Task OnPostDeleteAsync(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var entity = await _db.ShortUrls.FirstOrDefaultAsync(x => x.Id == id && x.CreatedByUserId == userId);
            if (entity != null)
            {
                _db.ShortUrls.Remove(entity);
                await _db.SaveChangesAsync();
            }
            await OnGetAsync(); // yenile
        }
    }
}