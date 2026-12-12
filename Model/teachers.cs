using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class teachers
    {
        [Key]
        public int te_id { get; set; }
        public string te_name { get; set; }
        public int te_position_id { get; set; }
        public int te_department_id { get; set; }
        public int te_grade_level_id { get; set; }
        public int te_section_id { get; set; }
        public string te_contact { get; set; }
        public string te_address { get; set; }
        public string te_username { get; set; }
        public string te_password { get; set; }
    }
}
