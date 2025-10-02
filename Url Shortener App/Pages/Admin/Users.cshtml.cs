using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Url_Shortener_App.Data;

namespace Url_Shortener_App.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public UsersModel(ApplicationDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public record Row(string UserId, string? Email, int LinkCount);
        public List<Row> Users { get; set; } = new();

        public async Task OnGetAsync()
        {
            var data = await _db.Users
                .Select(u => new
                {
                    u.Id,
                    u.Email,
                    LinkCount = _db.ShortUrls.Count(s => s.CreatedByUserId == u.Id)
                })
                .OrderByDescending(x => x.LinkCount)
                .ToListAsync();

            Users = data.Select(x => new Row(x.Id, x.Email, x.LinkCount)).ToList();
        }
    }
}


