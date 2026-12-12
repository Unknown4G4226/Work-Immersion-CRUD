using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Challenges
{
    [BindProperties]
    public class UpdateModel : PageModel
    {
        private readonly AppDbContext _db;

        public UpdateModel(AppDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public challenges Challenges { get; set; }

        public async Task<IActionResult> OnGet(int id)
        {
            Challenges = await _db.challenges.FindAsync(id);
            if (Challenges == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _db.challenges.Update(Challenges);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
