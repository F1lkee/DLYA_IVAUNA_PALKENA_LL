using System.ComponentModel.DataAnnotations;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Документ отчёта о работах
    /// </summary>
    public class WorkReportDocument
    {
        [Key]
        public int Id { get; set; }

        public int WorkReportId { get; set; }
        public virtual WorkReport WorkReport { get; set; } = null!;

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? FilePath { get; set; }

        public DateTime UploadedDate { get; set; }
    }
}
