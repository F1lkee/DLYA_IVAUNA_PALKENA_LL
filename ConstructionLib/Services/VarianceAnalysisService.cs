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
    /// Контроль отклонений план/факт
    /// </summary>
    public class VarianceAnalysisService
    {
        private readonly ConstructionDbContext _context;

        public VarianceAnalysisService(ConstructionDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Проанализировать отклонения по проекту
        /// </summary>
        public async Task<ProjectVarianceReport> AnalyzeProjectAsync(int projectId)
        {
            var project = await _context.Projects
                .Include(p => p.WorkStages)
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null) throw new ArgumentException("Проект не найден");

            var stages = await _context.WorkStages
                .Where(ws => ws.ProjectId == projectId)
                .ToListAsync();

            var varianceRecords = new List<VarianceRecord>();
            int maxSeverity = 0;

            foreach (var stage in stages)
            {
                var record = AnalyzeStage(stage);
                varianceRecords.Add(record);
                if ((int)record.Severity > maxSeverity)
                    maxSeverity = (int)record.Severity;
            }

            var totalPlannedCost = stages.Sum(s => s.PlannedCost);
            var totalActualCost = stages.Sum(s => s.ActualCost);
            var costVariance = totalActualCost - totalPlannedCost;
            var costVariancePercent = totalPlannedCost > 0 ? (costVariance / totalPlannedCost) * 100 : 0;

            // SPI — Schedule Performance Index
            var completedStages = stages.Where(s => s.Status == WorkStageStatus.Completed).Count();
            var totalStages = stages.Count;
            var spi = totalStages > 0 ? (decimal)completedStages / totalStages : 0;

            // CPI — Cost Performance Index
            var cpi = totalActualCost > 0 ? totalPlannedCost / totalActualCost : 1m;

            // Прогноз завершения
            var avgProgressPerDay = CalculateAvgDailyProgress(stages);
            var remainingWork = stages.Where(s => s.Status != WorkStageStatus.Completed)
                .Sum(s => 100 - s.CompletionPercentage);
            var estimatedDaysToComplete = avgProgressPerDay > 0 ? (int)Math.Ceiling((double)(remainingWork / avgProgressPerDay)) : 0;

            return new ProjectVarianceReport
            {
                ProjectId = projectId,
                ProjectName = project.Name,
                TotalPlannedCost = totalPlannedCost,
                TotalActualCost = totalActualCost,
                CostVariance = costVariance,
                CostVariancePercent = costVariancePercent,
                SPI = spi,
                CPI = cpi,
                OverallSeverity = (VarianceSeverity)maxSeverity,
                VarianceRecords = varianceRecords,
                EstimatedDaysToComplete = estimatedDaysToComplete,
                EstimateAtCompletion = cpi > 0 ? totalPlannedCost / cpi : totalPlannedCost,
                BudgetVariance = cpi > 0 ? (totalPlannedCost / cpi) - totalPlannedCost : 0,
                ConfidenceLevel = completedStages * 20 > 100 ? 100 : completedStages * 20,
                ProgressPercent = totalStages > 0 ? (int)(completedStages * 100m / totalStages) : 0,
                CompletedStages = completedStages,
                TotalStages = totalStages
            };
        }

        /// <summary>
        /// Записать отклонение
        /// </summary>
        public async Task<VarianceRecord> RecordVarianceAsync(VarianceRecord record)
        {
            if (record.PlannedCost > 0)
            {
                record.CostVariance = record.ActualCost - record.PlannedCost;
                record.CostVariancePercent = (record.CostVariance / record.PlannedCost) * 100;
            }

            record.Severity = CalculateSeverity(record.CostVariancePercent, record.ScheduleVarianceDays);

            _context.VarianceRecords.Add(record);
            await _context.SaveChangesAsync();
            return record;
        }

        /// <summary>
        /// Получить отклонения по проекту
        /// </summary>
        public async Task<List<VarianceRecord>> GetVariancesByProjectAsync(int projectId)
        {
            return await _context.VarianceRecords
                .Include(v => v.WorkStage)
                .Where(v => v.ProjectId == projectId)
                .OrderByDescending(v => v.Date)
                .ToListAsync();
        }

        /// <summary>
        /// Получить отклонения по этапу
        /// </summary>
        public async Task<List<VarianceRecord>> GetVariancesByStageAsync(int stageId)
        {
            return await _context.VarianceRecords
                .Where(v => v.WorkStageId == stageId)
                .OrderByDescending(v => v.Date)
                .ToListAsync();
        }

        private VarianceRecord AnalyzeStage(WorkStage stage)
        {
            var scheduleVarianceDays = 0;
            if (stage.ActualEndDate.HasValue && stage.PlannedEndDate < stage.ActualEndDate.Value)
            {
                scheduleVarianceDays = (stage.ActualEndDate.Value - stage.PlannedEndDate).Days;
            }
            else if (stage.Status == WorkStageStatus.Completed && stage.ActualEndDate.HasValue)
            {
                scheduleVarianceDays = (stage.ActualEndDate.Value - stage.PlannedEndDate).Days;
            }

            return new VarianceRecord
            {
                WorkStageId = stage.Id,
                ProjectId = stage.ProjectId,
                PlannedDate = stage.PlannedEndDate,
                ActualDate = stage.ActualEndDate,
                ScheduleVarianceDays = scheduleVarianceDays,
                PlannedCost = stage.PlannedCost,
                ActualCost = stage.ActualCost,
                Severity = CalculateSeverity(
                    stage.PlannedCost > 0 ? ((stage.ActualCost - stage.PlannedCost) / stage.PlannedCost) * 100 : 0,
                    scheduleVarianceDays)
            };
        }

        private VarianceSeverity CalculateSeverity(decimal costVariancePercent, int scheduleVarianceDays)
        {
            var costScore = Math.Abs((double)costVariancePercent);
            var scheduleScore = Math.Abs(scheduleVarianceDays);

            var maxScore = Math.Max(costScore, scheduleScore);

            if (maxScore > 30) return VarianceSeverity.Red;
            if (maxScore > 15) return VarianceSeverity.Orange;
            if (maxScore > 5) return VarianceSeverity.Yellow;
            return VarianceSeverity.Green;
        }

        private decimal CalculateAvgDailyProgress(List<WorkStage> stages)
        {
            var activeStages = stages.Where(s => s.Status == WorkStageStatus.InProgress && s.ActualStartDate.HasValue).ToList();
            if (activeStages.Count == 0) return 0;

            var totalProgress = activeStages.Sum(s => (double)s.CompletionPercentage);
            var totalDays = activeStages.Average(s => (DateTime.Now - s.ActualStartDate.Value).Days);

            return totalDays > 0 ? (decimal)(totalProgress / totalDays) : 0;
        }
    }

    /// <summary>
    /// Отчёт отклонений по проекту (EVM-метрики)
    /// </summary>
    public class ProjectVarianceReport
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public decimal TotalPlannedCost { get; set; }
        public decimal TotalActualCost { get; set; }
        public decimal CostVariance { get; set; }
        public decimal CostVariancePercent { get; set; }
        public decimal SPI { get; set; }
        public decimal CPI { get; set; }
        public VarianceSeverity OverallSeverity { get; set; }
        public List<VarianceRecord> VarianceRecords { get; set; } = new();
        public int EstimatedDaysToComplete { get; set; }
        public decimal EstimateAtCompletion { get; set; }
        public decimal BudgetVariance { get; set; }
        public int ConfidenceLevel { get; set; }
        public int ProgressPercent { get; set; }
        public int CompletedStages { get; set; }
        public int TotalStages { get; set; }
    }
}
