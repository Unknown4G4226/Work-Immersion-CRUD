using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Parents
{
    [BindProperties]
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _db;

        public DeleteModel(AppDbContext db)
        {
            _db = db;
        }

        public parents Parents { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Parents = await _db.parents.AsNoTracking().FirstOrDefaultAsync(p => p.pa_id == id);
            if (Parents == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var parentToDelete = await _db.parents.FindAsync(id);
            if (parentToDelete == null)
            {
                return NotFound();
            }

            _db.parents.Remove(parentToDelete);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
