using ConstructionLib.Data;
using ConstructionLib.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Производственный календарь
    /// </summary>
    public class ProductionCalendarService
    {
        private readonly ConstructionDbContext _context;

        public ProductionCalendarService(ConstructionDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить рабочий день
        /// </summary>
        public async Task<ProductionCalendar?> GetDayAsync(DateOnly date)
        {
            return await _context.ProductionCalendars.FindAsync(date);
        }

        /// <summary>
        /// Инициализировать календарь на год (рабочие дни + праздники РФ)
        /// </summary>
        public async Task InitializeYearAsync(int year)
        {
            var existing = await _context.ProductionCalendars
                .Where(pc => pc.Date.Year == year)
                .ToListAsync();

            if (existing.Count > 0) return; // Уже инициализирован

            var days = new List<ProductionCalendar>();
            var startDate = new DateOnly(year, 1, 1);
            var endDate = new DateOnly(year, 12, 31);

            // Праздники РФ (фиксированные)
            var holidays = new Dictionary<DateOnly, string>
            {
                { new DateOnly(year, 1, 1), "Новый год" },
                { new DateOnly(year, 1, 2), "Новогодние каникулы" },
                { new DateOnly(year, 1, 3), "Новогодние каникулы" },
                { new DateOnly(year, 1, 4), "Новогодние каникулы" },
                { new DateOnly(year, 1, 5), "Новогодние каникулы" },
                { new DateOnly(year, 1, 6), "Новогодние каникулы" },
                { new DateOnly(year, 1, 7), "Рождество Христово" },
                { new DateOnly(year, 1, 8), "Новогодние каникулы" },
                { new DateOnly(year, 2, 23), "День защитника Отечества" },
                { new DateOnly(year, 3, 8), "Международный женский день" },
                { new DateOnly(year, 5, 1), "Праздник Весны и Труда" },
                { new DateOnly(year, 5, 9), "День Победы" },
                { new DateOnly(year, 6, 12), "День России" },
                { new DateOnly(year, 11, 4), "День народного единства" }
            };

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                var day = new ProductionCalendar { Date = date };

                if (holidays.TryGetValue(date, out var name))
                {
                    day.DayType = ProductionDayType.Holiday;
                    day.Name = name;
                    day.WorkFactor = 0m;
                }
                else if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                {
                    day.DayType = ProductionDayType.Weekend;
                    day.WorkFactor = 0m;
                }
                else
                {
                    day.DayType = ProductionDayType.Working;
                    day.WorkFactor = 1m;
                }

                days.Add(day);
            }

            await _context.ProductionCalendars.AddRangeAsync(days);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Рассчитать рабочую дату (с учётом календаря)
        /// </summary>
        public async Task<DateTime> AddWorkingDaysAsync(DateTime startDate, int workingDays)
        {
            var current = DateOnly.FromDateTime(startDate);
            int daysAdded = 0;

            while (daysAdded < workingDays)
            {
                var day = await GetDayAsync(current);
                if (day != null && day.WorkFactor > 0)
                {
                    daysAdded++;
                }
                current = current.AddDays(1);
            }

            return current.ToDateTime(TimeOnly.MinValue);
        }

        /// <summary>
        /// Подсчитать рабочие дни между датами
        /// </summary>
        public async Task<int> CountWorkingDaysAsync(DateOnly start, DateOnly end)
        {
            return await _context.ProductionCalendars
                .Where(pc => pc.Date >= start && pc.Date <= end && pc.WorkFactor > 0)
                .CountAsync();
        }

        /// <summary>
        /// Установить погодные ограничения на период
        /// </summary>
        public async Task SetWeatherConditionsAsync(DateOnly start, DateOnly end, WeatherCondition weather, string? description)
        {
            var days = await _context.ProductionCalendars
                .Where(pc => pc.Date >= start && pc.Date <= end)
                .ToListAsync();

            foreach (var day in days)
            {
                day.Weather = weather;
                day.WeatherDescription = description;

                if (weather == WeatherCondition.HeavyRain || weather == WeatherCondition.HeavySnow ||
                    weather == WeatherCondition.Storm)
                {
                    day.DayType = ProductionDayType.WeatherBlocked;
                    day.WorkFactor = 0m;
                }
                else if (weather == WeatherCondition.Rain || weather == WeatherCondition.Snow)
                {
                    day.WorkFactor = 0.5m;
                }
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Получить все дни с погодными ограничениями
        /// </summary>
        public async Task<List<ProductionCalendar>> GetWeatherBlockedDaysAsync(DateOnly start, DateOnly end)
        {
            return await _context.ProductionCalendars
                .Where(pc => pc.Date >= start && pc.Date <= end && pc.DayType == ProductionDayType.WeatherBlocked)
                .ToListAsync();
        }
    }
}
