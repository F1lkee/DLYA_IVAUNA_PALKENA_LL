using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Этап работы по проекту
    /// </summary>
    public class WorkStage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// Проект
        /// </summary>
        public int ProjectId { get; set; }
        public virtual Project Project { get; set; } = null!;

        /// <summary>
        /// Тип работ
        /// </summary>
        public int WorkTypeId { get; set; }
        public virtual WorkType WorkType { get; set; } = null!;

        /// <summary>
        /// Плановая дата начала
        /// </summary>
        public DateTime PlannedStartDate { get; set; }

        /// <summary>
        /// Плановая дата окончания
        /// </summary>
        public DateTime PlannedEndDate { get; set; }

        /// <summary>
        /// Фактическая дата начала
        /// </summary>
        public DateTime? ActualStartDate { get; set; }

        /// <summary>
        /// Фактическая дата окончания
        /// </summary>
        public DateTime? ActualEndDate { get; set; }

        /// <summary>
        /// Плановая стоимость
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal PlannedCost { get; set; }

        /// <summary>
        /// Фактическая стоимость
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal ActualCost { get; set; }

        /// <summary>
        /// Процент выполнения
        /// </summary>
        public decimal CompletionPercentage { get; set; }

        public WorkStageStatus Status { get; set; }

        /// <summary>
        /// Исполнитель (подрядчик)
        /// </summary>
        public int? ContractorId { get; set; }
        public virtual Contractor? Contractor { get; set; }

        /// <summary>
        /// Родительский этап (для иерархии)
        /// </summary>
        public int? ParentStageId { get; set; }
        public virtual WorkStage? ParentStage { get; set; }

        public virtual ICollection<WorkStage> SubStages { get; set; } = new List<WorkStage>();
        public virtual ICollection<WorkReport> WorkReports { get; set; } = new List<WorkReport>();

        /// <summary>
        /// Зависимости: где этот этап — предшественник
        /// </summary>
        public virtual ICollection<WorkStageDependency> PredecessorDependencies { get; set; } = new List<WorkStageDependency>();

        /// <summary>
        /// Зависимости: где этот этап — последователь
        /// </summary>
        public virtual ICollection<WorkStageDependency> SuccessorDependencies { get; set; } = new List<WorkStageDependency>();

        /// <summary>
        /// Вложения (фото, акты, сертификаты)
        /// </summary>
        public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }

    public enum WorkStageStatus
    {
        NotStarted = 0,   // Не начат
        InProgress = 1,   // В работе
        Completed = 2,    // Завершён
        Delayed = 3,      // Отстаёт
        Cancelled = 4     // Отменён
    }
}
