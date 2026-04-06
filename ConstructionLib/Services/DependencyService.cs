using ConstructionLib.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    /// <summary>
    /// Управление зависимостями между этапами
    /// </summary>
    public class DependencyService
    {
        private readonly ConstructionLib.Data.ConstructionDbContext _context;

        public DependencyService(ConstructionLib.Data.ConstructionDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Создать зависимость между этапами
        /// </summary>
        public async Task<WorkStageDependency> CreateDependencyAsync(WorkStageDependency dependency)
        {
            if (dependency.PredecessorStageId == dependency.SuccessorStageId)
                throw new ArgumentException("Этап не может зависеть от самого себя");

            // Проверка на циклические зависимости
            if (await WouldCreateCycleAsync(dependency.PredecessorStageId, dependency.SuccessorStageId))
                throw new InvalidOperationException("Создание этой зависимости приведёт к циклической зависимости");

            _context.WorkStageDependencies.Add(dependency);
            await _context.SaveChangesAsync();
            return dependency;
        }

        /// <summary>
        /// Удалить зависимость
        /// </summary>
        public async Task DeleteDependencyAsync(int id)
        {
            var dep = await _context.WorkStageDependencies.FindAsync(id);
            if (dep != null)
            {
                _context.WorkStageDependencies.Remove(dep);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Все зависимости этапа как последователя
        /// </summary>
        public async Task<List<WorkStageDependency>> GetIncomingDependenciesAsync(int stageId)
        {
            return await _context.WorkStageDependencies
                .Include(d => d.PredecessorStage)
                .Where(d => d.SuccessorStageId == stageId)
                .ToListAsync();
        }

        /// <summary>
        /// Все зависимости этапа как предшественника
        /// </summary>
        public async Task<List<WorkStageDependency>> GetOutgoingDependenciesAsync(int stageId)
        {
            return await _context.WorkStageDependencies
                .Include(d => d.SuccessorStage)
                .Where(d => d.PredecessorStageId == stageId)
                .ToListAsync();
        }

        /// <summary>
        /// Проверить, можно ли начать этап (все предшественники завершены)
        /// </summary>
        public async Task<bool> CanStartStageAsync(int stageId)
        {
            var incomingDeps = await GetIncomingDependenciesAsync(stageId);
            foreach (var dep in incomingDeps)
            {
                bool isReady = dep.Type switch
                {
                    DependencyType.FinishToStart => dep.PredecessorStage.Status == WorkStageStatus.Completed,
                    DependencyType.StartToStart => dep.PredecessorStage.Status == WorkStageStatus.InProgress ||
                                                   dep.PredecessorStage.Status == WorkStageStatus.Completed,
                    DependencyType.FinishToFinish => true, // FF не блокирует начало
                    DependencyType.StartToFinish => dep.PredecessorStage.Status == WorkStageStatus.InProgress ||
                                                    dep.PredecessorStage.Status == WorkStageStatus.Completed,
                    _ => true
                };

                if (!isReady)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Пересчитать даты с учётом зависимостей
        /// </summary>
        public async Task RescheduleStageAsync(int stageId)
        {
            var stage = await _context.WorkStages.FindAsync(stageId);
            if (stage == null) return;

            var incomingDeps = await GetIncomingDependenciesAsync(stageId);
            DateTime? earliestStart = null;

            foreach (var dep in incomingDeps)
            {
                DateTime? depConstraint = dep.Type switch
                {
                    DependencyType.FinishToStart => dep.PredecessorStage.ActualEndDate ?? dep.PredecessorStage.PlannedEndDate,
                    DependencyType.StartToStart => dep.PredecessorStage.ActualStartDate ?? dep.PredecessorStage.PlannedStartDate,
                    DependencyType.FinishToFinish => dep.PredecessorStage.ActualEndDate ?? dep.PredecessorStage.PlannedEndDate,
                    DependencyType.StartToFinish => (dep.PredecessorStage.ActualStartDate ?? dep.PredecessorStage.PlannedStartDate),
                    _ => null
                };

                if (depConstraint.HasValue)
                {
                    var adjustedDate = depConstraint.Value.AddDays(dep.LagDays);
                    if (!earliestStart.HasValue || adjustedDate > earliestStart.Value)
                        earliestStart = adjustedDate;
                }
            }

            if (earliestStart.HasValue)
            {
                if (stage.PlannedStartDate < earliestStart.Value)
                    stage.PlannedStartDate = earliestStart.Value;
            }

            await _context.SaveChangesAsync();
        }

        private async Task<bool> WouldCreateCycleAsync(int fromStageId, int toStageId)
        {
            // BFS: есть ли путь от toStageId к fromStageId?
            var visited = new HashSet<int>();
            var queue = new Queue<int>();
            queue.Enqueue(toStageId);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (current == fromStageId) return true;
                if (visited.Contains(current)) continue;
                visited.Add(current);

                var successors = await _context.WorkStageDependencies
                    .Where(d => d.PredecessorStageId == current)
                    .Select(d => d.SuccessorStageId)
                    .ToListAsync();

                foreach (var s in successors)
                    queue.Enqueue(s);
            }
            return false;
        }
    }
}
