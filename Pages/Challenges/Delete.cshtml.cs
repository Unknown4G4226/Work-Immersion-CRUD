using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Challenges
{
    [BindProperties]
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _db;
        public challenges Challenges { get; set; }

        public DeleteModel(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Challenges = await _db.challenges.AsNoTracking().FirstOrDefaultAsync(c => c.ch_id == id);
            if (Challenges == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var challengesToDelete = await _db.challenges.FindAsync(id);
            if (challengesToDelete == null)
            {
                return NotFound();
            }

            _db.challenges.Remove(challengesToDelete);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}

