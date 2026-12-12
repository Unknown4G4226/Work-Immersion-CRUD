using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Scholastic_Achievement
{
    [BindProperties]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IEnumerable<scholastic_achievement> Scholastic_Achievement { get; set; }
        public List<teachers> Teachers { get; set; }

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            Scholastic_Achievement = _db.scholastic_achievement;
            Teachers = _db.teachers.ToList();
        }
    }
}

