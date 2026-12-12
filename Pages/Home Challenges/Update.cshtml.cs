using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Home_Challenges
{
    [BindProperties]
    public class UpdateModel : PageModel
    {
        private readonly AppDbContext _db;
        public home_challenges Home_Challenges { get; set; }
        public UpdateModel(AppDbContext db)
        {
            _db = db;
        }


        public async Task<IActionResult> OnGet(int id)
        {
            Home_Challenges = await _db.home_challenges.FindAsync(id);

            if (Home_Challenges == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPost(int id)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var challengeFromDb = await _db.home_challenges.FindAsync(id);


            if (challengeFromDb == null)
            {
                return NotFound();
            }
            
            challengeFromDb.ho_learners_id = Home_Challenges.ho_learners_id;
            challengeFromDb.ho_home_challenges_id = Home_Challenges.ho_home_challenges_id;

            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }

}
