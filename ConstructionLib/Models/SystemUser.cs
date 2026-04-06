using System.ComponentModel.DataAnnotations;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Пользователь системы (для авторизации и аудита)
    /// </summary>
    public class SystemUser
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(50)]
        public string? Phone { get; set; }

        /// <summary>
        /// Привязанный сотрудник (если есть)
        /// </summary>
        public int? EmployeeId { get; set; }
        public virtual Employee? Employee { get; set; }

        /// <summary>
        /// Роль
        /// </summary>
        public UserRole Role { get; set; } = UserRole.User;

        /// <summary>
        /// Активен ли пользователь
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Дата последней авторизации
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public enum UserRole
    {
        Admin = 0,         // Полный доступ
        Manager = 1,       // Управление проектами
        Foreman = 2,       // Прораб — только свои этапы + фотоотчёты
        Accountant = 3,    // Финансы КС-2/КС-3
        Client = 4,        // Заказчик — просмотр прогресса
        User = 5           // Обычный (наблюдатель)
    }
}
