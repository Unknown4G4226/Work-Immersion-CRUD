using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Scholastic_Achievement
{
    [BindProperties]
    public class UpdateModel : PageModel
    {
        private readonly AppDbContext _db;
        public scholastic_achievement Scholastic_Achievement { get; set; }
        public List<teachers> Teachers { get; set; }

        public UpdateModel(AppDbContext db)
        {
            _db = db;
        }

        public async Task OnGet(int id)
        {
            Scholastic_Achievement =  _db.scholastic_achievement.FirstOrDefault(sc => sc.sc_id == id);
            Teachers = await _db.teachers.ToListAsync();

        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            _db.scholastic_achievement.Update(Scholastic_Achievement);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
