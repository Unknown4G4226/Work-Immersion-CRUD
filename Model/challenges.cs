using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class challenges
    {
            [Key]
            public int ch_id { get; set; }
            public string ch_challenges { get; set; }
            public int ch_status_id { get; set; }
            public int ch_grade_level_id { get; set; }
            public string ch_remarks { get; set; }
    }
}
