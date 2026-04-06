using System.ComponentModel.DataAnnotations;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Подрядчик (исполнитель работ)
    /// </summary>
    public class Contractor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Inn { get; set; }

        [MaxLength(20)]
        public string? Kpp { get; set; }

        [MaxLength(50)]
        public string? Ogrn { get; set; }

        [MaxLength(300)]
        public string? LegalAddress { get; set; }

        [MaxLength(100)]
        public string? ContactPerson { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        /// <summary>
        /// Рейтинг подрядчика (1-5)
        /// </summary>
        public int Rating { get; set; }

        /// <summary>
        /// Специализация
        /// </summary>
        [MaxLength(200)]
        public string? Specialization { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
        public virtual ICollection<WorkStage> WorkStages { get; set; } = new List<WorkStage>();
        public virtual ICollection<KS2Document> KS2Documents { get; set; } = new List<KS2Document>();
    }
}
