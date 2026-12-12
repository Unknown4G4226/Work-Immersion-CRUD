using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class immunization_test
    {
        [Key]
        public int em_id { get; set; }
        public string em_kind { get; set; }
        public DateTime em_date_given { get; set; }
        public string em_remarks { get; set; }
    }
}
