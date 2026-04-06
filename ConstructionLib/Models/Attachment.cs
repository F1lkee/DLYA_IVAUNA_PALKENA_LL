using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Вложение/документ (исполнительная документация, фото, сертификаты)
    /// </summary>
    public class Attachment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(300)]
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// MIME-тип файла
        /// </summary>
        [MaxLength(100)]
        public string ContentType { get; set; } = string.Empty;

        /// <summary>
        /// Размер в байтах
        /// </summary>
        public long FileSize { get; set; }

        /// <summary>
        /// Путь к файлу (относительный или абсолютный)
        /// </summary>
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// Тип вложения
        /// </summary>
        public AttachmentType Type { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>
        /// Дата загрузки
        /// </summary>
        public DateTime UploadedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Кто загрузил
        /// </summary>
        public int? UploadedByEmployeeId { get; set; }
        public virtual Employee? UploadedByEmployee { get; set; }

        // --- Привязки к разным сущностям (одна из них) ---
        public int? ProjectId { get; set; }
        public virtual Project? Project { get; set; }

        public int? WorkStageId { get; set; }
        public virtual WorkStage? WorkStage { get; set; }

        public int? WorkReportId { get; set; }
        public virtual WorkReport? WorkReport { get; set; }

        public int? KS2DocumentId { get; set; }
        public virtual KS2Document? KS2Document { get; set; }
    }

    public enum AttachmentType
    {
        Photo = 0,              // Фотография
        HiddenWorkAct = 1,      // Акт скрытых работ (АОСР)
        Certificate = 2,        // Сертификат материалов
        Drawing = 3,            // Чертёж/схема
        Specification = 4,      // Спецификация
        Protocol = 5,           // Протокол испытаний
        Instruction = 6,        // Предписание
        Other = 7               // Другое
    }
}
