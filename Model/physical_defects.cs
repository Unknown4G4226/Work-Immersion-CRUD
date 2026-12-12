using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class physical_defects
    {
        [Key]
        public int ph_id { get; set; }
        public string ph_physical_defects { get; set; }
    }
}
