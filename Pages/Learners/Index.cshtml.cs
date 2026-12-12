using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Pages.Learners
{
    [BindProperties]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _db;
        public IEnumerable<learners> Learners { get; set; }
        public List<department> Departments { get; set; }
        public List<grade_level> Grade_Levels { get; set; }
        public List<section> Sections { get; set; }
        public List<religion> Religions { get; set; }
        public List<nationality> Nationalities { get; set; }
        public List<parents> Parents { get; set; }
        public List<home_challenges> Home_Challenges { get; set; }
        public List<challenges> Challenges { get; set; }
        public List<economic_status> Economic_Statuses { get; set; }
        public List<language_use_home> Languages_Used_Home { get; set; }
        public List<health_status> Health_Statuses { get; set; }
        public List<health_exam> Health_Exams { get; set; }
        public List<diseases_sickness_since_birth> Diseases_Sickness_Since_Births { get; set; }
        public List<immunization_test> Immunization_Tests { get; set; }
        public List<operation_undergone> Operation_Undergones { get; set; }
        public List<physical_defects> Physical_Defects { get; set; }
        public List<scholastic_achievement> Scholastic_Achievements { get; set; }

        public IndexModel(AppDbContext db)
        {
            _db = db;
        }

        public void OnGet()
        {
            Learners = _db.learners;
            Departments = _db.department.ToList();
            Grade_Levels = _db.grade_level.ToList();
            Sections = _db.section.ToList();
            Religions = _db.religion.ToList();
            Nationalities = _db.nationality.ToList();
            Parents = _db.parents.ToList();
            Home_Challenges = _db.home_challenges.ToList();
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
    }
}
