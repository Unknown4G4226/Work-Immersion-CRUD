using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class department
    {
        [Key]
        public int de_id { get; set; }
        public string de_department { get; set; }
    }
}
