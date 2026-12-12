using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Scholastic_Achievement
{
    [BindProperties]
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _db;
        public scholastic_achievement Scholastic_Achievement { get; set; }
        public List<teachers> Teachers { get; set; }

        public DeleteModel(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Scholastic_Achievement = await _db.scholastic_achievement.AsNoTracking().FirstOrDefaultAsync(s => s.sc_id == id);

            if (Scholastic_Achievement == null)
            {
                return NotFound();
            }

            Teachers = await _db.teachers.AsNoTracking().ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var scholasticAchievementToDelete = await _db.scholastic_achievement.FindAsync(id);

            if (scholasticAchievementToDelete == null)
            {
                return NotFound();
            }

            _db.scholastic_achievement.Remove(scholasticAchievementToDelete);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
