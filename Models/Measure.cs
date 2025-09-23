using System.ComponentModel.DataAnnotations;

namespace InventoryBeginners.Models
{
    public class Measure
    {
        [Key]
        public int MeasureID { get; set; }

        [Required]
        [MaxLength(50)]
        public string MeasureName { get; set; }

        [Required]
        [MaxLength(10)]
        public string MeasureCode { get; set; }
    }
}
