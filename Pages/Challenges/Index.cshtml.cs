using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Challenges
{
    [BindProperties]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IEnumerable<challenges> Challenges { get; set; }

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }
        public void OnGet()
        {
            Challenges = _db.challenges;
        }
    }
}
