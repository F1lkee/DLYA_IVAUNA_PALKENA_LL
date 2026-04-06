using System.ComponentModel.DataAnnotations;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Тип строительных работ
    /// </summary>
    public class WorkType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Единица измерения
        /// </summary>
        [MaxLength(20)]
        public string UnitOfMeasure { get; set; } = string.Empty;

        /// <summary>
        /// Базовая стоимость за единицу
        /// </summary>
        public decimal BaseCostPerUnit { get; set; }

        public virtual ICollection<WorkStage> WorkStages { get; set; } = new List<WorkStage>();
    }
}
