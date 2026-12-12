using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class language_use_home
    {
        [Key]
        public int la_id { get; set; }
        public string la_language { get; set; }
    }
}
