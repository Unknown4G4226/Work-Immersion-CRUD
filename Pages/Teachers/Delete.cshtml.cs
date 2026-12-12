using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Teachers
{
    [BindProperties]
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _db;
        public teachers Teachers { get; set; }

        public DeleteModel(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Teachers = await _db.teachers.AsNoTracking().FirstOrDefaultAsync(t => t.te_id == id);
            if (Teachers == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var teacherToDelete = await _db.teachers.FindAsync(id);
            if (teacherToDelete == null)
            {
                return NotFound();
            }
            _db.teachers.Remove(teacherToDelete);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
