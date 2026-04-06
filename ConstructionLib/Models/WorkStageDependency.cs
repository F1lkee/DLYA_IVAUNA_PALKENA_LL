using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Зависимость между этапами работ (FS/SS/FF/SF)
    /// </summary>
    public class WorkStageDependency
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Предшествующий этап (от которого зависит)
        /// </summary>
        public int PredecessorStageId { get; set; }
        public virtual WorkStage PredecessorStage { get; set; } = null!;

        /// <summary>
        /// Последующий этап (который зависит)
        /// </summary>
        public int SuccessorStageId { get; set; }
        public virtual WorkStage SuccessorStage { get; set; } = null!;

        /// <summary>
        /// Тип зависимости
        /// </summary>
        public DependencyType Type { get; set; } = DependencyType.FinishToStart;

        /// <summary>
        /// Задержка (дни) — положительная = задержка, отрицательная = опережение
        /// </summary>
        public int LagDays { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
    }

    public enum DependencyType
    {
        FinishToStart = 0,  // FS: Предшественник должен закончиться, прежде чем последователь начнётся
        StartToStart = 1,   // SS: Оба начинаются одновременно
        FinishToFinish = 2, // FF: Оба заканчиваются одновременно
        StartToFinish = 3   // SF: Предшественник должен начаться, прежде чем последователь закончится
    }
}
