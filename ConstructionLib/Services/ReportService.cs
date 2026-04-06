using ConstructionLib.Data;
using ConstructionLib.Models;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Генерация отчётов (Excel/PDF)
    /// </summary>
    public class ReportService
    {
        private readonly ConstructionDbContext _context;

        public ReportService(ConstructionDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Отчёт по проекту (общий)
        /// </summary>
        public async Task<string> GenerateProjectReportAsync(int projectId, string outputPath)
        {
            var project = await _context.Projects
                .Include(p => p.Client)
                .Include(p => p.GeneralContractor)
                .Include(p => p.ProjectManager)
                .Include(p => p.ProjectType)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null) throw new ArgumentException("Проект не найден");

            var stages = await _context.WorkStages
                .Where(ws => ws.ProjectId == projectId)
                .OrderBy(ws => ws.PlannedStartDate)
                .ToListAsync();

            using var workbook = new XLWorkbook();

            // --- Лист 1: Общая информация ---
            var ws1 = workbook.Worksheets.Add("Проект");
            ws1.Cell(1, 1).Value = "Проект";
            ws1.Cell(1, 1).Style.Font.Bold = true;
            ws1.Cell(2, 1).Value = "Название:";
            ws1.Cell(2, 2).Value = project.Name;
            ws1.Cell(3, 1).Value = "Тип:";
            ws1.Cell(3, 2).Value = project.ProjectType?.Name;
            ws1.Cell(4, 1).Value = "Заказчик:";
            ws1.Cell(4, 2).Value = project.Client?.Name;
            ws1.Cell(5, 1).Value = "Подрядчик:";
            ws1.Cell(5, 2).Value = project.GeneralContractor?.Name;
            ws1.Cell(6, 1).Value = "Менеджер:";
            ws1.Cell(6, 2).Value = project.ProjectManager?.FullName;
            ws1.Cell(7, 1).Value = "Бюджет:";
            ws1.Cell(7, 2).Value = project.Budget;
            ws1.Cell(7, 2).Style.NumberFormat.Format = "#,##0.00 ₽";
            ws1.Cell(8, 1).Value = "Статус:";
            ws1.Cell(8, 2).Value = project.Status.ToString();
            ws1.Cell(9, 1).Value = "Дата начала:";
            ws1.Cell(9, 2).Value = project.StartDate.ToString("dd.MM.yyyy");
            ws1.Cell(10, 1).Value = "Дата окончания:";
            ws1.Cell(10, 2).Value = project.EndDate?.ToString("dd.MM.yyyy") ?? "Не указана";

            // --- Лист 2: Этапы ---
            var ws2 = workbook.Worksheets.Add("Этапы");
            ws2.Cell(1, 1).Value = "Название";
            ws2.Cell(1, 2).Value = "Статус";
            ws2.Cell(1, 3).Value = "План начало";
            ws2.Cell(1, 4).Value = "План окончание";
            ws2.Cell(1, 5).Value = "Факт начало";
            ws2.Cell(1, 6).Value = "Факт окончание";
            ws2.Cell(1, 7).Value = "План стоимость";
            ws2.Cell(1, 8).Value = "Факт стоимость";
            ws2.Cell(1, 9).Value = "Прогресс %";

            for (int i = 0; i < stages.Count; i++)
            {
                var s = stages[i];
                var row = i + 2;
                ws2.Cell(row, 1).Value = s.Name;
                ws2.Cell(row, 2).Value = s.Status.ToString();
                ws2.Cell(row, 3).Value = s.PlannedStartDate.ToString("dd.MM.yyyy");
                ws2.Cell(row, 4).Value = s.PlannedEndDate.ToString("dd.MM.yyyy");
                ws2.Cell(row, 5).Value = s.ActualStartDate?.ToString("dd.MM.yyyy") ?? "—";
                ws2.Cell(row, 6).Value = s.ActualEndDate?.ToString("dd.MM.yyyy") ?? "—";
                ws2.Cell(row, 7).Value = s.PlannedCost;
                ws2.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00 ₽";
                ws2.Cell(row, 8).Value = s.ActualCost;
                ws2.Cell(row, 8).Style.NumberFormat.Format = "#,##0.00 ₽";
                ws2.Cell(row, 9).Value = (int)s.CompletionPercentage;
                ws2.Cell(row, 9).Style.NumberFormat.Format = "0\"%\"";
            }

            ws2.Columns().AdjustToContents();

            // --- Лист 3: Материалы ---
            var ws3 = workbook.Worksheets.Add("Материалы");
            var materials = await _context.ProjectMaterials
                .Include(pm => pm.Material)
                .ThenInclude(m => m.Category)
                .Where(pm => pm.ProjectId == projectId)
                .ToListAsync();

            ws3.Cell(1, 1).Value = "Материал";
            ws3.Cell(1, 2).Value = "Категория";
            ws3.Cell(1, 3).Value = "Ед.изм.";
            ws3.Cell(1, 4).Value = "План кол-во";
            ws3.Cell(1, 5).Value = "Факт кол-во";
            ws3.Cell(1, 6).Value = "План стоимость";
            ws3.Cell(1, 7).Value = "Факт стоимость";

            for (int i = 0; i < materials.Count; i++)
            {
                var m = materials[i];
                var row = i + 2;
                ws3.Cell(row, 1).Value = m.Material?.Name;
                ws3.Cell(row, 2).Value = m.Material?.Category?.Name;
                ws3.Cell(row, 3).Value = m.Material?.Unit;
                ws3.Cell(row, 4).Value = (double)m.PlannedQuantity;
                ws3.Cell(row, 5).Value = (double)m.ActualQuantity;
                ws3.Cell(row, 6).Value = (double)m.PlannedCost;
                ws3.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00 ₽";
                ws3.Cell(row, 7).Value = (double)m.ActualCost;
                ws3.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00 ₽";
            }

            ws3.Columns().AdjustToContents();

            // --- Лист 4: Финансы ---
            var ws4 = workbook.Worksheets.Add("Финансы");
            var expenses = await _context.ProjectExpenses
                .Where(e => e.ProjectId == projectId)
                .ToListAsync();

            var plannedExpenses = expenses.Where(e => e.IsPlanned).GroupBy(e => e.Category)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
            var actualExpenses = expenses.Where(e => !e.IsPlanned).GroupBy(e => e.Category)
                .ToDictionary(g => g.Key, g => g.Sum(e => e.Amount));
            var allCategories = plannedExpenses.Keys.Union(actualExpenses.Keys).Distinct();

            int rowIdx = 1;
            foreach (var cat in allCategories)
            {
                var planned = plannedExpenses.GetValueOrDefault(cat, 0);
                var actual = actualExpenses.GetValueOrDefault(cat, 0);
                ws4.Cell(rowIdx, 1).Value = cat.ToString();
                ws4.Cell(rowIdx, 2).Value = (double)planned;
                ws4.Cell(rowIdx, 2).Style.NumberFormat.Format = "#,##0.00 ₽";
                ws4.Cell(rowIdx, 3).Value = (double)actual;
                ws4.Cell(rowIdx, 3).Style.NumberFormat.Format = "#,##0.00 ₽";
                ws4.Cell(rowIdx, 4).Value = (double)(actual - planned);
                ws4.Cell(rowIdx, 4).Style.NumberFormat.Format = "#,##0.00 ₽";
                rowIdx++;
            }

            ws4.Columns().AdjustToContents();

            // Заголовки на всех листах
            foreach (var ws in workbook.Worksheets)
            {
                ws.Row(1).Style.Font.Bold = true;
                ws.Row(1).Style.Fill.BackgroundColor = XLColor.LightBlue;
            }

            workbook.SaveAs(outputPath);
            return outputPath;
        }

        /// <summary>
        /// Отчёт КС-2 (Excel)
        /// </summary>
        public async Task<string> GenerateKS2ReportAsync(int ks2Id, string outputPath)
        {
            var ks2 = await _context.KS2Documents
                .Include(k => k.Lines)
                .ThenInclude(l => l.WorkStage)
                .Include(k => k.Project)
                .Include(k => k.Contractor)
                .FirstOrDefaultAsync(k => k.Id == ks2Id);

            if (ks2 == null) throw new ArgumentException("Акт КС-2 не найден");

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("КС-2");

            // Шапка
            ws.Cell(1, 1).Value = "Акт выполненных работ (КС-2)";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;
            ws.Cell(2, 1).Value = $"№ {ks2.DocumentNumber} от {ks2.DocumentDate:dd.MM.yyyy}";

            ws.Cell(4, 1).Value = "Заказчик:";
            ws.Cell(4, 2).Value = ks2.Project.Client?.Name;
            ws.Cell(5, 1).Value = "Подрядчик:";
            ws.Cell(5, 2).Value = ks2.Contractor.Name;
            ws.Cell(6, 1).Value = "Проект:";
            ws.Cell(6, 2).Value = ks2.Project.Name;
            ws.Cell(7, 1).Value = "Период:";
            ws.Cell(7, 2).Value = $"{ks2.PeriodStart:dd.MM.yyyy} — {ks2.PeriodEnd:dd.MM.yyyy}";

            // Таблица работ
            var headerRow = 9;
            ws.Cell(headerRow, 1).Value = "№";
            ws.Cell(headerRow, 2).Value = "Наименование работ";
            ws.Cell(headerRow, 3).Value = "Ед.изм.";
            ws.Cell(headerRow, 4).Value = "Объём по договору";
            ws.Cell(headerRow, 5).Value = "Выполнено";
            ws.Cell(headerRow, 6).Value = "Цена за ед.";
            ws.Cell(headerRow, 7).Value = "Сумма";

            for (int i = 0; i < ks2.Lines.Count; i++)
            {
                var line = ks2.Lines.OrderBy(l => l.LineNumber).ElementAt(i);
                var row = headerRow + 1 + i;
                ws.Cell(row, 1).Value = line.LineNumber;
                ws.Cell(row, 2).Value = line.WorkDescription;
                ws.Cell(row, 3).Value = line.UnitOfMeasure;
                ws.Cell(row, 4).Value = (double)line.ContractQuantity;
                ws.Cell(row, 5).Value = (double)line.CurrentQuantity;
                ws.Cell(row, 6).Value = (double)line.UnitPrice;
                ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00 ₽";
                ws.Cell(row, 7).Value = (double)line.TotalAmount;
                ws.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00 ₽";
            }

            // Итоги
            var totalRow = headerRow + 2 + ks2.Lines.Count;
            ws.Cell(totalRow, 6).Value = "Итого:";
            ws.Cell(totalRow, 6).Style.Font.Bold = true;
            ws.Cell(totalRow, 7).Value = (double)ks2.TotalAmount;
            ws.Cell(totalRow, 7).Style.Font.Bold = true;
            ws.Cell(totalRow, 7).Style.NumberFormat.Format = "#,##0.00 ₽";

            ws.Cell(totalRow + 1, 6).Value = $"НДС ({ks2.VatPercent}%):";
            ws.Cell(totalRow + 1, 7).Value = (double)ks2.VatAmount;
            ws.Cell(totalRow + 1, 7).Style.NumberFormat.Format = "#,##0.00 ₽";

            ws.Cell(totalRow + 2, 6).Value = "Всего с НДС:";
            ws.Cell(totalRow + 2, 6).Style.Font.Bold = true;
            ws.Cell(totalRow + 2, 7).Value = (double)ks2.TotalWithVat;
            ws.Cell(totalRow + 2, 7).Style.Font.Bold = true;
            ws.Cell(totalRow + 2, 7).Style.NumberFormat.Format = "#,##0.00 ₽";

            ws.Columns().AdjustToContents();
            workbook.SaveAs(outputPath);
            return outputPath;
        }

        /// <summary>
        /// Сводный отчёт по всем проектам
        /// </summary>
        public async Task<string> GenerateAllProjectsSummaryAsync(string outputPath)
        {
            var projects = await _context.Projects
                .Include(p => p.Client)
                .Include(p => p.ProjectType)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Сводка по проектам");

            ws.Cell(1, 1).Value = "Сводный отчёт по проектам";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;

            ws.Cell(3, 1).Value = "Проект";
            ws.Cell(3, 2).Value = "Тип";
            ws.Cell(3, 3).Value = "Заказчик";
            ws.Cell(3, 4).Value = "Статус";
            ws.Cell(3, 5).Value = "Бюджет";
            ws.Cell(3, 6).Value = "Этапов";
            ws.Cell(3, 7).Value = "Прогресс %";
            ws.Cell(3, 8).Value = "Начало";
            ws.Cell(3, 9).Value = "Окончание";

            for (int i = 0; i < projects.Count; i++)
            {
                var p = projects[i];
                var row = i + 4;
                ws.Cell(row, 1).Value = p.Name;
                ws.Cell(row, 2).Value = p.ProjectType?.Name;
                ws.Cell(row, 3).Value = p.Client?.Name;
                ws.Cell(row, 4).Value = p.Status.ToString();
                ws.Cell(row, 5).Value = (double)p.Budget;
                ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00 ₽";

                var stageCount = await _context.WorkStages.CountAsync(ws => ws.ProjectId == p.Id);
                ws.Cell(row, 6).Value = stageCount;

                var stages = await _context.WorkStages.Where(ws => ws.ProjectId == p.Id).ToListAsync();
                var avgProgress = stages.Count > 0 ? stages.Average(s => (double)s.CompletionPercentage) : 0;
                ws.Cell(row, 7).Value = (int)avgProgress;

                ws.Cell(row, 8).Value = p.StartDate.ToString("dd.MM.yyyy");
                ws.Cell(row, 9).Value = p.EndDate?.ToString("dd.MM.yyyy") ?? "—";
            }

            ws.Columns().AdjustToContents();
            workbook.SaveAs(outputPath);
            return outputPath;
        }
    }
}
