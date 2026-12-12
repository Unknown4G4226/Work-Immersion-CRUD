using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class diseases_sickness_since_birth
    {
        [Key]
        public int di_id { get; set; }
        public string di_disease_sickness { get; set; }
    }
}
