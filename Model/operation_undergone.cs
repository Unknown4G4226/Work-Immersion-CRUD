using System.ComponentModel.DataAnnotations;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model
{
    public class operation_undergone
    {
        [Key]
        public int op_id { get; set; }
        public string op_operation { get; set; }
    }
}
