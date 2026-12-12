using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Scholastic_Achievement
{
    [BindProperties]
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _db;
        public scholastic_achievement Scholastic_Achievement { get; set; }
        public IList<teachers> Teachers { get; set; }

        public CreateModel(AppDbContext db)
        {
            _db = db;
        }
        
        public async Task OnGetAsync()
        {
            Teachers = _db.teachers.ToList();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _db.scholastic_achievement.AddAsync(Scholastic_Achievement);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
