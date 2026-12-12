using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class section
    {
        [Key]
        public int se_id { get; set; }
        public string se_section { get; set; }
    }
}
