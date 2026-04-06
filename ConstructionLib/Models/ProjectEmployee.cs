using System.ComponentModel.DataAnnotations;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Связь сотрудника с проектом
    /// </summary>
    public class ProjectEmployee
    {
        [Key]
        public int Id { get; set; }

        public int ProjectId { get; set; }
        public virtual Project Project { get; set; } = null!;

        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; } = null!;

        /// <summary>
        /// Роль на проекте
        /// </summary>
        [MaxLength(100)]
        public string Role { get; set; } = string.Empty;

        /// <summary>
        /// Дата назначения
        /// </summary>
        public DateTime AssignedDate { get; set; }

        /// <summary>
        /// Дата окончания участия
        /// </summary>
        public DateTime? EndDate { get; set; }
    }
}
