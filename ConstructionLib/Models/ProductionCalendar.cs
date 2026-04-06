using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionLib.Models
{
    /// <summary>
    /// Производственный календарь (рабочие/праздничные/погодные дни)
    /// </summary>
    public class ProductionCalendar
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateOnly Date { get; set; }

        /// <summary>
        /// Тип дня
        /// </summary>
        public ProductionDayType DayType { get; set; } = ProductionDayType.Working;

        /// <summary>
        /// Название (если праздник или особый день)
        /// </summary>
        [MaxLength(200)]
        public string? Name { get; set; }

        /// <summary>
        /// Коэффициент производительности (0 = не работаем, 0.5 = пол-дня, 1.0 = полный)
        /// </summary>
        public decimal WorkFactor { get; set; } = 1m;

        /// <summary>
        /// Погодные условия (влияют на работы)
        /// </summary>
        public WeatherCondition? Weather { get; set; }

        /// <summary>
        /// Описание погоды
        /// </summary>
        [MaxLength(500)]
        public string? WeatherDescription { get; set; }
    }

    public enum ProductionDayType
    {
        Working = 0,       // Рабочий день
        Weekend = 1,       // Выходной
        Holiday = 2,       // Праздник
        ShortDay = 3,      // Сокращённый день
        WeatherBlocked = 4 // Погодные ограничения
    }

    public enum WeatherCondition
    {
        Clear = 0,         // Ясно
        Cloudy = 1,        // Облачно
        Rain = 2,          // Дождь
        HeavyRain = 3,     // Сильный дождь
        Snow = 4,          // Снег
        HeavySnow = 5,     // Сильный снег
        Storm = 6,         // Шторм
        Frost = 7,         // Мороз (< -15°C)
        Heat = 8           // Жара (> +35°C)
    }
}
