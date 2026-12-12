using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class health_status
    {
        [Key]
        public int he_id { get; set; }
        public string he_status { get; set; }
    }
}
