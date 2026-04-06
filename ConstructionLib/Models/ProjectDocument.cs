using System.ComponentModel.DataAnnotations;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Документ проекта
    /// </summary>
    public class ProjectDocument
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Тип документа
        /// </summary>
        public DocumentType Type { get; set; }

        /// <summary>
        /// Путь к файлу
        /// </summary>
        [MaxLength(500)]
        public string? FilePath { get; set; }

        /// <summary>
        /// Проект
        /// </summary>
        public int ProjectId { get; set; }
        public virtual Project Project { get; set; } = null!;

        /// <summary>
        /// Дата создания
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Дата изменения
        /// </summary>
        public DateTime? ModifiedDate { get; set; }

        [MaxLength(100)]
        public string? CreatedBy { get; set; }
    }

    public enum DocumentType
    {
        Contract = 0,           // Договор
        Estimate = 1,           // Смета
        Drawing = 2,            // Чертёж
        Specification = 3,      // Спецификация
        Permit = 4,             // Разрешение
        Certificate = 5,        // Сертификат
        Act = 6,                // Акт
        Other = 7               // Прочее
    }
}
