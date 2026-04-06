using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;  // ← Добавьте эту строку

namespace ConstructionLib.Models
{
    /// <summary>
    /// Сотрудник
    /// </summary>
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? MiddleName { get; set; }

        [NotMapped]  // Теперь этот атрибут будет найден
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        /// <summary>
        /// Должность
        /// </summary>
        public int PositionId { get; set; }
        public virtual Position Position { get; set; } = null!;

        /// <summary>
        /// Дата приёма на работу
        /// </summary>
        public DateTime HireDate { get; set; } = DateTime.UtcNow;  

        /// <summary>
        /// Дата увольнения
        /// </summary>
        public DateTime? TerminationDate { get; set; }

        public EmployeeStatus Status { get; set; }

        public virtual ICollection<Project> ManagedProjects { get; set; } = new List<Project>();
        public virtual ICollection<ProjectEmployee> ProjectAssignments { get; set; } = new List<ProjectEmployee>();
    }

    public enum EmployeeStatus
    {
        Active = 0,      // Работает
        OnVacation = 1,  // В отпуске
        OnSickLeave = 2, // На больничном
        Terminated = 3   // Уволен
    }
}