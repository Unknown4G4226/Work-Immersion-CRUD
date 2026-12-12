using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class grade_level
    {
        [Key]
        public int gr_id { get; set; }
        public string gr_grade_level { get; set; }
    }
}
