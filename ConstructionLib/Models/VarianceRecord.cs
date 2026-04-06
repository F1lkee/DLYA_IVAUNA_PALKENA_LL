using System.ComponentModel.DataAnnotations;

namespace ConstructionLib.Models
{
    /// <summary>
    /// План/факт отклонение по этапу или проекту
    /// </summary>
    public class VarianceRecord
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Дата записи
        /// </summary>
        public DateTime Date { get; set; } = DateTime.Now;

        // --- Привязка ---
        public int? ProjectId { get; set; }
        public virtual Project? Project { get; set; }

        public int? WorkStageId { get; set; }
        public virtual WorkStage? WorkStage { get; set; }

        // --- Сроки ---
        public DateTime? PlannedDate { get; set; }
        public DateTime? ActualDate { get; set; }

        /// <summary>
        /// Отклонение по сроку (дни) — положительное = отставание
        /// </summary>
        public int ScheduleVarianceDays { get; set; }

        // --- Стоимость ---
        public decimal PlannedCost { get; set; }
        public decimal ActualCost { get; set; }

        /// <summary>
        /// Отклонение по стоимости (положительное = перерасход)
        /// </summary>
        public decimal CostVariance { get; set; }

        /// <summary>
        /// Процент отклонения по стоимости
        /// </summary>
        public decimal CostVariancePercent { get; set; }

        // --- Объёмы ---
        public decimal PlannedQuantity { get; set; }
        public decimal ActualQuantity { get; set; }

        [MaxLength(1000)]
        public string? AnalysisNotes { get; set; }

        /// <summary>
        /// Серьёзность
        /// </summary>
        public VarianceSeverity Severity { get; set; }
    }

    public enum VarianceSeverity
    {
        Green = 0,       // В пределах нормы (< 5%)
        Yellow = 1,      // Небольшое отклонение (5-15%)
        Orange = 2,      // Значительное (15-30%)
        Red = 3          // Критическое (> 30%)
    }
}
