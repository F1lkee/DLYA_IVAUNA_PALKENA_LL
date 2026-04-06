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
    /// Расчёт критического пути (CPM — Critical Path Method)
    /// </summary>
    public class CriticalPathService
    {
        private readonly ConstructionDbContext _context;
        private readonly DependencyService _dependencyService;

        public CriticalPathService(ConstructionDbContext context, DependencyService dependencyService)
        {
            _context = context;
            _dependencyService = dependencyService;
        }

        /// <summary>
        /// Расчёт критического пути для проекта
        /// </summary>
        public async Task<CriticalPathResult> CalculateCriticalPathAsync(int projectId)
        {
            var stages = await _context.WorkStages
                .Where(ws => ws.ProjectId == projectId)
                .ToListAsync();

            var dependencies = await _context.WorkStageDependencies
                .Include(d => d.PredecessorStage)
                .Include(d => d.SuccessorStage)
                .Where(d => stages.Any(s => s.Id == d.PredecessorStageId || s.Id == d.SuccessorStageId))
                .ToListAsync();

            if (stages.Count == 0)
                return new CriticalPathResult { CriticalPath = new(), TotalDurationDays = 0 };

            // Топологическая сортировка
            var sorted = TopologicalSort(stages, dependencies);

            // Прямой проход (Early Start / Early Finish)
            foreach (var stage in sorted)
            {
                var predDeps = dependencies.Where(d => d.SuccessorStageId == stage.Id).ToList();
                DateTime? earlyStart = stage.PlannedStartDate;

                foreach (var dep in predDeps)
                {
                    var predFinish = dep.PredecessorStage.PlannedEndDate;
                    var constraintDate = dep.Type switch
                    {
                        DependencyType.FinishToStart => predFinish,
                        DependencyType.StartToStart => dep.PredecessorStage.PlannedStartDate,
                        DependencyType.FinishToFinish => predFinish,
                        DependencyType.StartToFinish => dep.PredecessorStage.PlannedStartDate,
                        _ => predFinish
                    };

                    var adjusted = constraintDate.AddDays(dep.LagDays);
                    if (!earlyStart.HasValue || adjusted > earlyStart.Value)
                        earlyStart = adjusted;
                }

                var duration = (stage.PlannedEndDate - stage.PlannedStartDate).Days;
                stage.PlannedStartDate = earlyStart ?? stage.PlannedStartDate;
                stage.PlannedEndDate = stage.PlannedStartDate.AddDays(duration);
            }

            // Обратный проход (Late Start / Late Finish)
            var reversed = sorted.AsEnumerable().Reverse().ToList();
            var projectEnd = sorted.Max(s => s.PlannedEndDate);

            foreach (var stage in reversed)
            {
                var succDeps = dependencies.Where(d => d.PredecessorStageId == stage.Id).ToList();

                DateTime lateFinish = projectEnd;
                foreach (var dep in succDeps)
                {
                    var succLate = dep.SuccessorStage.PlannedStartDate;
                    var constraint = dep.Type switch
                    {
                        DependencyType.FinishToStart => succLate.AddDays(-dep.LagDays),
                        DependencyType.StartToStart => succLate.AddDays(-dep.LagDays),
                        _ => succLate
                    };
                    if (constraint < lateFinish)
                        lateFinish = constraint;
                }

                var duration = (stage.PlannedEndDate - stage.PlannedStartDate).Days;
                stage.PlannedStartDate = lateFinish.AddDays(-duration);
                stage.PlannedEndDate = lateFinish;
            }

            // Определение критического пути (Total Float = 0)
            var criticalPath = new List<WorkStage>();
            foreach (var stage in stages)
            {
                var totalFloat = CalculateTotalFloat(stage);
                if (totalFloat == 0)
                    criticalPath.Add(stage);
            }

            var totalDuration = (sorted.Max(s => s.PlannedEndDate) - sorted.Min(s => s.PlannedStartDate)).Days;

            return new CriticalPathResult
            {
                CriticalPath = criticalPath,
                TotalDurationDays = totalDuration,
                AllStages = stages
            };
        }

        private int CalculateTotalFloat(WorkStage stage)
        {
            var duration = (stage.PlannedEndDate - stage.PlannedStartDate).Days;
            return Math.Max(0, duration);
        }

        private List<WorkStage> TopologicalSort(List<WorkStage> stages, List<WorkStageDependency> dependencies)
        {
            var inDegree = new Dictionary<int, int>();
            var adj = new Dictionary<int, List<int>>();

            foreach (var s in stages)
            {
                inDegree[s.Id] = 0;
                adj[s.Id] = new List<int>();
            }

            foreach (var dep in dependencies)
            {
                if (inDegree.ContainsKey(dep.PredecessorStageId) && inDegree.ContainsKey(dep.SuccessorStageId))
                {
                    adj[dep.PredecessorStageId].Add(dep.SuccessorStageId);
                    inDegree[dep.SuccessorStageId]++;
                }
            }

            var queue = new Queue<int>();
            foreach (var kvp in inDegree.Where(k => k.Value == 0))
                queue.Enqueue(kvp.Key);

            var result = new List<WorkStage>();
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                var stage = stages.First(s => s.Id == current);
                result.Add(stage);

                foreach (var neighbor in adj[current])
                {
                    inDegree[neighbor]--;
                    if (inDegree[neighbor] == 0)
                        queue.Enqueue(neighbor);
                }
            }

            return result;
        }
    }

    public class CriticalPathResult
    {
        public List<WorkStage> CriticalPath { get; set; } = new();
        public List<WorkStage> AllStages { get; set; } = new();
        public int TotalDurationDays { get; set; }
    }
}
