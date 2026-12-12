using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Learners
{
    [BindProperties]
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _db;
        public learners Learners { get; set; }
        public IList<department> Departments { get; set; }
        public IList<grade_level> Grade_Levels { get; set; }
        public IList<section> Sections { get; set; }
        public IList<religion> Religions { get; set; }
        public IList<nationality> Nationalities { get; set; }
        public IList<parents> Parents { get; set; }
        public IList<home_challenges> Home_Challenges { get; set; }
        public IList<challenges> Challenges { get; set; }
        public IList<economic_status> Economic_Statuses { get; set; }
        public IList<language_use_home> Languages_Used_Home { get; set; }
        public IList<health_status> Health_Statuses { get; set; }
        public IList<health_exam> Health_Exams { get; set; }
        public IList<diseases_sickness_since_birth> Diseases_Sickness_Since_Births { get; set; }
        public IList<immunization_test> Immunization_Tests { get; set; }
        public IList<operation_undergone> Operation_Undergones { get; set; }
        public IList<physical_defects> Physical_Defects { get; set; }
        public IList<scholastic_achievement> Scholastic_Achievements { get; set; }

        public CreateModel(AppDbContext db)
        {
            _db = db;
        }

        public async Task OnGetAsync()
        {
            Departments =  _db.department.ToList();
            Grade_Levels =  _db.grade_level.ToList();
            Sections =  _db.section.ToList();
            Religions = _db.religion.ToList();
            Nationalities =  _db.nationality.ToList();
            Parents =  _db.parents.ToList();
            Home_Challenges =  _db.home_challenges.ToList();
            Challenges = _db.challenges.ToList();
            Economic_Statuses = _db.economic_status.ToList();
            Languages_Used_Home = _db.language_use_home.ToList();
            Health_Statuses = _db.health_status.ToList();
            Health_Exams = _db.health_exam.ToList();
            Diseases_Sickness_Since_Births = _db.diseases_sickness_since_birth.ToList();
            Immunization_Tests = _db.immunization_test.ToList();
            Operation_Undergones = _db.operation_undergone.ToList();
            Physical_Defects = _db.physical_defects.ToList();
            Scholastic_Achievements = _db.scholastic_achievement.ToList();
        }


        public async Task<IActionResult> OnPostAsync()
        {
            await _db.learners.AddAsync(Learners);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
