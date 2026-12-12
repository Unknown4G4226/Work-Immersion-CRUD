using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class health_exam
    {
        [Key]
        public int ex_id { get; set; }
        public string ex_list { get; set; }
    }
}
