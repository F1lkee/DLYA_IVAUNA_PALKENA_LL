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
    /// Прогнозирование сроков и бюджета (статистический анализ)
    /// </summary>
    public class ForecastService
    {
        private readonly ConstructionDbContext _context;

        public ForecastService(ConstructionDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Прогноз даты завершения проекта на основе текущего темпа
        /// </summary>
        public async Task<ProjectForecast> ForecastProjectCompletionAsync(int projectId)
        {
            var project = await _context.Projects.FindAsync(projectId);
            if (project == null) throw new ArgumentException("Проект не найден");

            var stages = await _context.WorkStages
                .Where(ws => ws.ProjectId == projectId)
                .ToListAsync();

            if (stages.Count == 0)
                return new ProjectForecast { ProjectId = projectId, ProjectName = project.Name };

            var completedStages = stages.Where(s => s.Status == WorkStageStatus.Completed).ToList();
            var activeStages = stages.Where(s => s.Status == WorkStageStatus.InProgress).ToList();
            var notStartedStages = stages.Where(s => s.Status == WorkStageStatus.NotStarted).ToList();

            // Средняя скорость выполнения (стадий в день)
            if (completedStages.Count == 0 && activeStages.Count == 0)
            {
                return new ProjectForecast
                {
                    ProjectId = projectId,
                    ProjectName = project.Name,
                    EstimatedCompletionDate = project.EndDate,
                    ConfidenceLevel = 0,
                    TotalStages = stages.Count,
                    CompletedStages = 0,
                    ProgressPercent = 0
                };
            }

            // Расчёт по активным этапам — сколько дней на каждый в среднем
            var stagesWithDuration = stages
                .Where(s => s.ActualStartDate.HasValue && s.ActualEndDate.HasValue)
                .Select(s => (s.ActualEndDate.Value - s.ActualStartDate.Value).Days)
                .Where(d => d > 0)
                .ToList();

            var avgDurationDays = stagesWithDuration.Count > 0 ? stagesWithDuration.Average() : 30;
            var remainingStages = notStartedStages.Count + activeStages.Count;
            var estimatedRemainingDays = (int)Math.Ceiling(avgDurationDays * remainingStages);

            // Прогнозная дата завершения
            DateTime estimatedCompletion;
            if (activeStages.Any(s => s.ActualEndDate.HasValue))
            {
                var lastCompleted = activeStages.Max(s => s.ActualEndDate!.Value);
                estimatedCompletion = lastCompleted.AddDays(estimatedRemainingDays);
            }
            else
            {
                estimatedCompletion = DateTime.Now.AddDays(estimatedRemainingDays);
            }

            // Процент завершения
            var totalCompletion = stages.Sum(s => (double)s.CompletionPercentage);
            var progressPercent = (int)(totalCompletion / stages.Count);

            // Уровень уверенности (чем больше данных — тем выше)
            var confidenceLevel = Math.Min(100, completedStages.Count * 20);

            // EVM-прогноз бюджета
            var totalBudget = project.TotalBudget;
            var actualCost = stages.Sum(s => s.ActualCost);
            var earnedValue = stages.Sum(s => s.PlannedCost * s.CompletionPercentage / 100);

            var cpi = actualCost > 0 ? earnedValue / actualCost : 1m;
            var estimateAtCompletion = cpi > 0 ? totalBudget / cpi : totalBudget;
            var estimateToComplete = estimateAtCompletion - actualCost;

            return new ProjectForecast
            {
                ProjectId = projectId,
                ProjectName = project.Name,
                EstimatedCompletionDate = estimatedCompletion,
                OriginalEndDate = project.EndDate,
                DaysVariance = (int)(estimatedCompletion - (project.EndDate ?? DateTime.Now)).TotalDays,
                ConfidenceLevel = confidenceLevel,
                TotalStages = stages.Count,
                CompletedStages = completedStages.Count,
                ActiveStages = activeStages.Count,
                NotStartedStages = notStartedStages.Count,
                ProgressPercent = progressPercent,
                TotalBudget = totalBudget,
                ActualCost = actualCost,
                EarnedValue = earnedValue,
                CPI = cpi,
                EstimateAtCompletion = estimateAtCompletion,
                EstimateToComplete = estimateToComplete,
                BudgetVariance = estimateAtCompletion - totalBudget,
                AvgStageDurationDays = (int)avgDurationDays,
                AllStages = stages
            };
        }

        /// <summary>
        /// Прогноз для конкретного этапа
        /// </summary>
        public async Task<StageForecast> ForecastStageAsync(int stageId)
        {
            var stage = await _context.WorkStages.FindAsync(stageId);
            if (stage == null) throw new ArgumentException("Этап не найден");

            var durationDays = (stage.PlannedEndDate - stage.PlannedStartDate).Days;
            var expectedDailyProgress = durationDays > 0 ? 100m / durationDays : 0;

            DateTime? estimatedCompletion = null;
            if (stage.ActualStartDate.HasValue && stage.CompletionPercentage > 0)
            {
                var daysWorked = (DateTime.Now - stage.ActualStartDate.Value).Days;
                if (daysWorked > 0 && expectedDailyProgress > 0)
                {
                    var remainingDays = (int)Math.Ceiling((100 - stage.CompletionPercentage) / expectedDailyProgress);
                    estimatedCompletion = DateTime.Now.AddDays(remainingDays);
                }
            }

            return new StageForecast
            {
                StageId = stageId,
                StageName = stage.Name,
                PlannedStart = stage.PlannedStartDate,
                PlannedEnd = stage.PlannedEndDate,
                ActualStart = stage.ActualStartDate,
                ActualEnd = stage.ActualEndDate,
                EstimatedCompletion = estimatedCompletion,
                CompletionPercentage = stage.CompletionPercentage,
                PlannedCost = stage.PlannedCost,
                ActualCost = stage.ActualCost,
                IsOnTrack = stage.Status != WorkStageStatus.Delayed
            };
        }
    }

    public class ProjectForecast
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public DateTime? EstimatedCompletionDate { get; set; }
        public DateTime? OriginalEndDate { get; set; }
        public int DaysVariance { get; set; }
        public int ConfidenceLevel { get; set; }
        public int TotalStages { get; set; }
        public int CompletedStages { get; set; }
        public int ActiveStages { get; set; }
        public int NotStartedStages { get; set; }
        public int ProgressPercent { get; set; }
        public decimal TotalBudget { get; set; }
        public decimal ActualCost { get; set; }
        public decimal EarnedValue { get; set; }
        public decimal CPI { get; set; }
        public decimal EstimateAtCompletion { get; set; }
        public decimal EstimateToComplete { get; set; }
        public decimal BudgetVariance { get; set; }
        public int AvgStageDurationDays { get; set; }
        public List<WorkStage> AllStages { get; set; } = new();
    }

    public class StageForecast
    {
        public int StageId { get; set; }
        public string StageName { get; set; } = string.Empty;
        public DateTime PlannedStart { get; set; }
        public DateTime PlannedEnd { get; set; }
        public DateTime? ActualStart { get; set; }
        public DateTime? ActualEnd { get; set; }
        public DateTime? EstimatedCompletion { get; set; }
        public decimal CompletionPercentage { get; set; }
        public decimal PlannedCost { get; set; }
        public decimal ActualCost { get; set; }
        public bool IsOnTrack { get; set; }
    }
}
