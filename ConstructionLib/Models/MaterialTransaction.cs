using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Журнал учёта материалов (приход/расход/остатки)
    /// </summary>
    public class MaterialTransaction
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Материал
        /// </summary>
        public int MaterialId { get; set; }
        public virtual Material Material { get; set; } = null!;

        /// <summary>
        /// Проект (куда/откуда)
        /// </summary>
        public int? ProjectId { get; set; }
        public virtual Project? Project { get; set; }

        /// <summary>
        /// Тип операции
        /// </summary>
        public TransactionType Type { get; set; }

        /// <summary>
        /// Количество (> 0 = приход, < 0 = расход)
        /// </summary>
        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        /// <summary>
        /// Единица измерения
        /// </summary>
        [MaxLength(20)]
        public string UnitOfMeasure { get; set; } = string.Empty;

        /// <summary>
        /// Цена за единицу
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Общая сумма
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Дата операции
        /// </summary>
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Номер документа (накладная, акт и т.п.)
        /// </summary>
        [MaxLength(100)]
        public string? DocumentNumber { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        /// <summary>
        /// Кто провёл операцию
        /// </summary>
        public int? PerformedByEmployeeId { get; set; }
        public virtual Employee? PerformedByEmployee { get; set; }

        /// <summary>
        /// Остаток после операции (склад)
        /// </summary>
        [Column(TypeName = "decimal(18,3)")]
        public decimal StockAfter { get; set; }
    }

    public enum TransactionType
    {
        Purchase = 0,       // Закупка (приход на склад)
        Return = 1,         // Возврат на склад
        Issue = 2,          // Выдача в работу (расход)
        WriteOff = 3,       // Списание (брак, потеря)
        TransferIn = 4,     // Перемещение со другого объекта
        TransferOut = 5,    // Перемещение на другой объект
        Inventory = 6       // Инвентаризация (корректировка)
    }
}
