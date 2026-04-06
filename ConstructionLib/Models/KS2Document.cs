using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Акт выполненных работ (КС-2)
    /// </summary>
    public class KS2Document
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Номер акта
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string DocumentNumber { get; set; } = string.Empty;

        /// <summary>
        /// Дата составления
        /// </summary>
        public DateTime DocumentDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Проект
        /// </summary>
        public int ProjectId { get; set; }
        public virtual Project Project { get; set; } = null!;

        /// <summary>
        /// Подрядчик
        /// </summary>
        public int ContractorId { get; set; }
        public virtual Contractor Contractor { get; set; } = null!;

        /// <summary>
        /// Период с
        /// </summary>
        public DateTime PeriodStart { get; set; }

        /// <summary>
        /// Период по
        /// </summary>
        public DateTime PeriodEnd { get; set; }

        /// <summary>
        /// Строки акта
        /// </summary>
        public virtual ICollection<KS2Line> Lines { get; set; } = new List<KS2Line>();

        /// <summary>
        /// Итого по акту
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
        /// Статус
        /// </summary>
        public KS2Status Status { get; set; }

        /// <summary>
        /// Подписан заказчиком
        /// </summary>
        public bool IsSignedByClient { get; set; }

        /// <summary>
        /// Дата подписи заказчиком
        /// </summary>
        public DateTime? SignedDate { get; set; }

        [MaxLength(1000)]
        public string? Comments { get; set; }
    }

    /// <summary>
    /// Строка акта КС-2
    /// </summary>
    public class KS2Line
    {
        [Key]
        public int Id { get; set; }

        public int KS2DocumentId { get; set; }
        public virtual KS2Document Document { get; set; } = null!;

        /// <summary>
        /// Номер по порядку
        /// </summary>
        public int LineNumber { get; set; }

        /// <summary>
        /// Этап работ (ссылка на WorkStage)
        /// </summary>
        public int? WorkStageId { get; set; }
        public virtual WorkStage? WorkStage { get; set; }

        /// <summary>
        /// Наименование работ
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string WorkDescription { get; set; } = string.Empty;

        /// <summary>
        /// Единица измерения
        /// </summary>
        [MaxLength(20)]
        public string UnitOfMeasure { get; set; } = string.Empty;

        /// <summary>
        /// Объём по договору
        /// </summary>
        [Column(TypeName = "decimal(18,3)")]
        public decimal ContractQuantity { get; set; }

        /// <summary>
        /// Выполнено в текущем акте
        /// </summary>
        [Column(TypeName = "decimal(18,3)")]
        public decimal CurrentQuantity { get; set; }

        /// <summary>
        /// Всего выполнено нарастающим итогом
        /// </summary>
        [Column(TypeName = "decimal(18,3)")]
        public decimal TotalQuantity { get; set; }

        /// <summary>
        /// Цена за единицу
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Сумма = CurrentQuantity * UnitPrice
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
    }

    public enum KS2Status
    {
        Draft = 0,         // Черновик
        Sent = 1,          // Отправлен заказчику
        Approved = 2,      // Согласован
        Signed = 3,        // Подписан
        Rejected = 4       // Возвращён на доработку
    }
}
