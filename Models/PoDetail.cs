using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryBeginners.Models
{
    public class PoDetail
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("PoHeader")]
        public int PoHeaderId { get; set; }

        public virtual PoHeader PoHeader { get; private set; }

        [Required]
        [ForeignKey("Product")]
        public string ProductCode { get; set; }

        public virtual Product Product { get; private set; }

        public decimal Quantity { get; set; }


        [DisplayFormat(DataFormatString = "{0:0.000}", ApplyFormatInEditMode = true)]
        [Column(TypeName = "smallmoney")]
        [Required]
        public decimal Fob { get; set; }

        [DisplayFormat(DataFormatString = "{0:0.000}", ApplyFormatInEditMode = true)]
        [Column(TypeName = "smallmoney")]
        [Required]
        public decimal PrcInBaseCurr { get; set; }

        [MaxLength(75)]
        [NotMapped]
        public string Description { get; set; } = "";

        [MaxLength(25)]
        [NotMapped]
        public string UnitName { get; set; } = "";

        [NotMapped]
        public bool IsDeleted { get; set; } = false;
    }
}
