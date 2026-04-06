using System.ComponentModel.DataAnnotations;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Заказчик (клиент)
    /// </summary>
    public class Client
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

        [MaxLength(300)]
        public string? LegalAddress { get; set; }

        [MaxLength(300)]
        public string? ActualAddress { get; set; }

        [MaxLength(100)]
        public string? ContactPerson { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public ClientType Type { get; set; }

        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    }

    public enum ClientType
    {
        Individual = 0,    // Физическое лицо
        LegalEntity = 1,   // Юридическое лицо
        Government = 2     // Государственный заказчик
    }
}
