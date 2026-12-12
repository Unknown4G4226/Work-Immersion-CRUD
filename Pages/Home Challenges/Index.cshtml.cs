using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Home_Challenges
{
    [BindProperties]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IEnumerable<home_challenges> Home_Challenges { get; set; }

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            Home_Challenges = _db.home_challenges.ToList();
        }
    }

}
