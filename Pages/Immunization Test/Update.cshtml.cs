using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Immunization_Test
{
    [BindProperties]
    public class UpdateModel : PageModel
    {
        private readonly AppDbContext _db;

        public UpdateModel(AppDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public immunization_test Immunization_Test { get; set; }

        public async Task<IActionResult> OnGet(int id)
        {
            Immunization_Test = await _db.immunization_test.FindAsync(id);
            if (Immunization_Test == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _db.immunization_test.Update(Immunization_Test);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
