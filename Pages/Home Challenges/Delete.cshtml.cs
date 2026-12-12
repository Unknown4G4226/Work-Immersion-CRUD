using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Home_Challenges
{
    [BindProperties]
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _db;
        public home_challenges Home_Challenges { get; set; }

        public DeleteModel(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Home_Challenges = await _db.home_challenges.AsNoTracking().FirstOrDefaultAsync(ho => ho.ho_id == id);
            if(Home_Challenges == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var homechallengesToDelete = await _db.home_challenges.FindAsync(id);
            if (homechallengesToDelete == null)
            {
                return NotFound();
            }
            _db.home_challenges.Remove(homechallengesToDelete);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
