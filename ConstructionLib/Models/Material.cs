using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Строительный материал
    /// </summary>
    public class Material
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Article { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Категория материала
        /// </summary>
        public int CategoryId { get; set; }
        public virtual MaterialCategory? Category { get; set; }

        /// <summary>
        /// Единица измерения (шт, кг, м и т.д.)
        /// </summary>
        [MaxLength(20)]
        public string? Unit { get; set; }

        /// <summary>
        /// Текущий остаток на складе
        /// </summary>
        [Column(TypeName = "decimal(18,3)")]
        public decimal StockQuantity { get; set; }

        /// <summary>
        /// Минимальный уровень запаса
        /// </summary>
        [Column(TypeName = "decimal(18,3)")]
        public decimal MinStockLevel { get; set; }

        /// <summary>
        /// Цена за единицу
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Общая стоимость (вычисляемое свойство)
        /// </summary>
        [NotMapped]
        public decimal TotalValue => StockQuantity * UnitPrice;

        // ✅ ПОСТАВЩИК
        public int? SupplierId { get; set; }
        public virtual MaterialSupplier? Supplier { get; set; }

        // Навигационные свойства
        public virtual ICollection<ProjectMaterial> ProjectMaterials { get; set; } = new List<ProjectMaterial>();
    }

    /// <summary>
    /// Категория материала
    /// </summary>
    public class MaterialCategory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        // Навигационное свойство
        public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
    }

    /// <summary>
    /// Поставщик материалов
    /// </summary>
    public class MaterialSupplier
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? ContactPerson { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        // Навигационное свойство
        public virtual ICollection<Material> Materials { get; set; } = new List<Material>();
    }
}