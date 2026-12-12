using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class economic_status
    {
        [Key]
        public int ec_id { get; set; }
        public string ec_status { get; set; }
    }
}
