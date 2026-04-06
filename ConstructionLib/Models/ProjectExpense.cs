using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Расход по проекту
    /// </summary>
    public class ProjectExpense
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Проект
        /// </summary>
        public int ProjectId { get; set; }
        public virtual Project Project { get; set; } = null!;

        /// <summary>
        /// Категория расхода
        /// </summary>
        public ExpenseCategory Category { get; set; }

        /// <summary>
        /// Сумма
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        /// <summary>
        /// Дата расхода
        /// </summary>
        public DateTime ExpenseDate { get; set; }

        /// <summary>
        /// Плановый или фактический
        /// </summary>
        public bool IsPlanned { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }

    public enum ExpenseCategory
    {
        Materials = 0,      // Материалы
        Labor = 1,          // Работа
        Equipment = 2,      // Оборудование
        Subcontractor = 3,  // Субподряд
        Overhead = 4,       // Накладные расходы
        Other = 5           // Прочее
    }
}
