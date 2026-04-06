using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Отчёт о выполненных работах (форма КС-2)
    /// </summary>
    public class WorkReport
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Номер акта
        /// </summary>
        [MaxLength(50)]
        public string ReportNumber { get; set; } = string.Empty;

        /// <summary>
        /// Дата акта
        /// </summary>
        public DateTime ReportDate { get; set; }

        /// <summary>
        /// Этап работ
        /// </summary>
        public int WorkStageId { get; set; }
        public virtual WorkStage WorkStage { get; set; } = null!;

        /// <summary>
        /// Объём выполненных работ
        /// </summary>
        public decimal CompletedVolume { get; set; }

        /// <summary>
        /// Стоимость выполненных работ
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal CompletedCost { get; set; }

        /// <summary>
        /// Период с
        /// </summary>
        public DateTime PeriodStart { get; set; }

        /// <summary>
        /// Период по
        /// </summary>
        public DateTime PeriodEnd { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        /// <summary>
        /// Подписан заказчиком
        /// </summary>
        public bool IsApprovedByClient { get; set; }

        /// <summary>
        /// Дата подписания заказчиком
        /// </summary>
        public DateTime? ClientApprovalDate { get; set; }

        public virtual ICollection<WorkReportDocument> Documents { get; set; } = new List<WorkReportDocument>();
    }
}
