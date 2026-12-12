using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class scholastic_achievement
    {
        [Key]
        public int sc_id { get; set; }
        public string sc_school_attended { get; set; }
        public int sc_grade_level_id { get; set; }
        public string sc_subject_done_well { get; set; }
        public string sc_subject_done_poorly { get; set; }
        public int sc_general_average { get; set; }
        public int sc_teacher_id { get; set; }
        [ForeignKey("sc_teacher_id")]
        public teachers teachers { get; set; }
    }
}
