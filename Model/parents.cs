using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class parents
    {
        [Key]
        public int pa_id { get; set; }
        public string pa_mother_name { get; set; }
        public string pa_father_name { get; set; }
        public int pa_mother_educ_attain_id { get; set; }
        public int pa_father_educ_attain_id { get; set; }
        public int pa_mother_religion_id { get; set; }
        public int pa_father_religion_id { get; set; }
        public DateTime pa_mother_deceased_date { get; set; }
        public DateTime pa_father_deceased_date { get; set; }
        public string pa_mother_cause_death { get; set; }
        public string pa_father_cause_death { get; set; }
    }
}
