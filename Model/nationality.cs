using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class nationality
    {
        [Key]
        public int na_id { get; set; }
        public string na_nationality { get; set; }
    }
}
