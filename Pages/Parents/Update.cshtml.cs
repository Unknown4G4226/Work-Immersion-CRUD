using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Parents
{
    [BindProperties]
    public class UpdateModel : PageModel
    {
        private readonly AppDbContext _db;
        public parents Parents { get; set; }

        public UpdateModel(AppDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Parents = await _db.parents.FindAsync(id);
            if (Parents == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _db.parents.Update(Parents);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
