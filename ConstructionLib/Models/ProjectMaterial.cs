using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Связь проекта с материалами
    /// </summary>
    public class ProjectMaterial
    {
        [Key]
        public int Id { get; set; }

        public int ProjectId { get; set; }
        public virtual Project Project { get; set; } = null!;

        public int MaterialId { get; set; }
        public virtual Material Material { get; set; } = null!;

        /// <summary>
        /// Плановое количество
        /// </summary>
        public decimal PlannedQuantity { get; set; }

        /// <summary>
        /// Фактическое количество
        /// </summary>
        public decimal ActualQuantity { get; set; }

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
        /// Дата поставки
        /// </summary>
        public DateTime? DeliveryDate { get; set; }

        public MaterialStatus Status { get; set; }
    }

    public enum MaterialStatus
    {
        Planned = 0,      // Запланирован
        Ordered = 1,      // Заказан
        Delivered = 2,    // Доставлен
        Used = 3,         // Использован
        Cancelled = 4     // Отменён
    }
}
