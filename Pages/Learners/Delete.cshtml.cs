using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Learners
{
    [BindProperties]
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _db;
        public learners Learners { get; set; }
        public List<department> Departments { get; private set; }
        public List<grade_level> Grade_Levels { get; private set; }
        public List<section> Sections { get; private set; }
        public List<religion> Religions { get; private set; }
        public List<nationality> Nationalities { get; private set; }
        public List<parents> Parents { get; private set; }
        public List<home_challenges> Home_Challenges { get; private set; }
        public List<challenges> Challenges { get; private set; }
        public List<economic_status> Economic_Statuses { get; private set; }
        public List<language_use_home> Languages_Used_Home { get; private set; }
        public List<health_status> Health_Statuses { get; private set; }
        public List<health_exam> Health_Exams { get; private set; }
        public List<diseases_sickness_since_birth> Diseases_Sickness_Since_Births { get; private set; }
        public List<immunization_test> Immunization_Tests { get; private set; }
        public List<operation_undergone> Operation_Undergones { get; private set; }
        public List<physical_defects> Physical_Defects { get; private set; }
        public List<scholastic_achievement> Scholastic_Achievements { get; private set; }

        public DeleteModel(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Learners = await _db.learners.AsNoTracking().FirstOrDefaultAsync(l => l.le_id == id);
            if (Learners == null) 
            {
                return NotFound();
            }

            Departments = await _db.department.ToListAsync();
            Grade_Levels = await _db.grade_level.ToListAsync();
            Sections = await _db.section.ToListAsync();
            Religions = await _db.religion.ToListAsync();
            Nationalities = await _db.nationality.ToListAsync();
            Parents = await _db.parents.ToListAsync();
            Home_Challenges = await _db.home_challenges.ToListAsync();
            Challenges = await _db.challenges.ToListAsync();
            Economic_Statuses = await _db.economic_status.ToListAsync();
            Languages_Used_Home = await _db.language_use_home.ToListAsync();
            Health_Statuses = await _db.health_status.ToListAsync();
            Health_Exams = await _db.health_exam.ToListAsync();
            Diseases_Sickness_Since_Births = await _db.diseases_sickness_since_birth.ToListAsync();
            Immunization_Tests = await _db.immunization_test.ToListAsync();
            Operation_Undergones = await _db.operation_undergone.ToListAsync();
            Physical_Defects = await _db.physical_defects.ToListAsync();
            Scholastic_Achievements = await _db.scholastic_achievement.ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var learnersToDelete = await _db.learners.FindAsync(id);
            if(learnersToDelete == null)
            {
                return NotFound();
            }

            _db.learners.Remove(learnersToDelete);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
