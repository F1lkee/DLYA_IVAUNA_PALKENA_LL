using System.ComponentModel.DataAnnotations;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Должность сотрудника
    /// </summary>
    public class Position
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Базовая ставка
        /// </summary>
        public decimal BaseSalary { get; set; }

        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
