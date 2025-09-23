using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryBeginners.Models
{
    public class Journal
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(15)]
        public string PoNumber { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime PoDate { get; set; } = DateTime.Now.Date;

        [Required]
        [ForeignKey("Supplier")]
        public int SupplierId { get; set; }

        public virtual Supplier Supplier { get; private set; }

        [Required]
        [ForeignKey("Currency")]
        public int BaseCurrencyId { get; set; }

        public virtual Currency Currency { get; private set; }

        [Required]
        [ForeignKey("POCurrency")]
        public int PoCurrencyId { get; set; }

        public virtual Currency POCurrency { get; private set; }

        [Required]
        [Column(TypeName = "smallmoney")]
        [DisplayFormat(DataFormatString = "{0:0.000}", ApplyFormatInEditMode = true)]
        [Range(1, 1000000, ErrorMessage = "Should be greater than 0")]
        public decimal ExchangeRate { get; set; }

        [Required]
        [Column(TypeName = "smallmoney")]
        public decimal DiscountPercentage { get; set; }

        [Required]
        [MaxLength(100)]
        public string QuotationNumber { get; set; }


        [Required]
        [DataType(DataType.DateTime)]
        public DateTime QuotationDate { get; set; } = DateTime.Now.Date;

        [Required]
        [MaxLength(500)]
        public string PaymentTerms { get; set; }

        [Required]
        [MaxLength(500)]
        public string Remarks { get; set; }

        public virtual List<JournalBS> JournalBSs { get; set; } = new List<JournalBS>();

        public virtual List<JournalPL> JournalPLs { get; set; } = new List<JournalPL>();
    }
}
