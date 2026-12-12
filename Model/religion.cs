using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class religion
    {
        [Key]
        public int re_id { get; set; }
        public string re_religion { get; set; }
    }
}
