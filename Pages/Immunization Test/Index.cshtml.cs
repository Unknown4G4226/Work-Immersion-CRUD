using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Immunization_Test
{
    [BindProperties]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IEnumerable<immunization_test> Immunization_Test { get; set; }

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }
        public void OnGet()
        {
            Immunization_Test = _db.immunization_test;
        }
    }
}
