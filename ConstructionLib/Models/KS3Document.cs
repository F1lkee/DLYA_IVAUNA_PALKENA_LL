using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Справка о стоимости выполненных работ (КС-3)
    /// </summary>
    public class KS3Document
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Номер справки
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string DocumentNumber { get; set; } = string.Empty;

        /// <summary>
        /// Дата составления
        /// </summary>
        public DateTime DocumentDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Связанный акт КС-2
        /// </summary>
        public int KS2DocumentId { get; set; }
        public virtual KS2Document KS2Document { get; set; } = null!;

        /// <summary>
        /// Проект
        /// </summary>
        public int ProjectId { get; set; }
        public virtual Project Project { get; set; } = null!;

        /// <summary>
        /// Сумма без НДС
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// НДС %
        /// </summary>
        public decimal VatPercent { get; set; } = 20m;

        /// <summary>
        /// Сумма НДС
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal VatAmount { get; set; }

        /// <summary>
        /// Итого с НДС
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalWithVat { get; set; }

        /// <summary>
        /// Накопительный итог с начала строительства
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal CumulativeTotal { get; set; }

        /// <summary>
        /// Удержания (аванс, гарантия и т.п.)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Deductions { get; set; }

        /// <summary>
        /// К оплате
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal ToPay { get; set; }

        /// <summary>
        /// Статус оплаты
        /// </summary>
        public PaymentStatus PaymentStatus { get; set; }

        /// <summary>
        /// Дата оплаты
        /// </summary>
        public DateTime? PaymentDate { get; set; }

        [MaxLength(1000)]
        public string? Comments { get; set; }
    }

    public enum PaymentStatus
    {
        NotPaid = 0,
        Pending = 1,
        PartiallyPaid = 2,
        Paid = 3,
        Overdue = 4
    }
}
