using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Immunization_Test
{
    [BindProperties]
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _db;
        public immunization_test Immunization_Test { get; set; }

        public DeleteModel(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Immunization_Test = await _db.immunization_test.AsNoTracking().FirstOrDefaultAsync(e => e.em_id == id);
            if (Immunization_Test == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var immunizationtestToDelete = await _db.immunization_test.FindAsync(id);
            if (immunizationtestToDelete == null)
            {
                return NotFound();
            }
            _db.immunization_test.Remove(immunizationtestToDelete);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}

