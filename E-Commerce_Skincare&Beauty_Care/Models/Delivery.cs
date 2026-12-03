using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce_Skincare_Beauty_Care.Models
{
    public class Delivery
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal charges { get; set; }
        public bool is_active { get; set; }
    }
}
