using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class home_challenges
    {
        [Key]
        public int ho_id { get; set; }
        public int ho_learners_id { get; set; }
        public int ho_home_challenges_id { get; set; }
    }
}
