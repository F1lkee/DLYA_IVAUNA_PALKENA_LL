using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    public class WorkStageService
    {
        private readonly IWorkStageRepository _workStageRepository;
        private readonly IProjectRepository _projectRepository;

        public WorkStageService(IWorkStageRepository workStageRepository, IProjectRepository projectRepository)
        {
            _workStageRepository = workStageRepository;
            _projectRepository = projectRepository;
        }

        public async Task<IEnumerable<WorkStage>> GetAllWorkStagesAsync()
        {
            return await _workStageRepository.GetAllAsync();
        }

        public async Task<WorkStage?> GetWorkStageByIdAsync(int id)
        {
            return await _workStageRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<WorkStage>> GetWorkStagesByProjectAsync(int projectId)
        {
            return await _workStageRepository.GetByProjectAsync(projectId);
        }

        public async Task<IEnumerable<WorkStage>> GetRootWorkStagesAsync(int projectId)
        {
            return await _workStageRepository.GetRootStagesAsync(projectId);
        }

        public async Task<WorkStage> CreateWorkStageAsync(WorkStage workStage)
        {
            if (workStage == null)
                throw new ArgumentNullException(nameof(workStage));

            if (string.IsNullOrWhiteSpace(workStage.Name))
                throw new ArgumentException("Название этапа обязательно", nameof(workStage));

            if (workStage.ProjectId == 0)
                throw new ArgumentException("ID проекта обязателен", nameof(workStage));

            if (workStage.PlannedStartDate == default)
                workStage.PlannedStartDate = DateTime.UtcNow.Date;

            if (workStage.Status == default)
                workStage.Status = WorkStageStatus.NotStarted;

            return await _workStageRepository.AddAsync(workStage);
        }

        public async Task<WorkStage> UpdateWorkStageAsync(WorkStage workStage)
        {
            if (workStage == null)
                throw new ArgumentNullException(nameof(workStage));

            if (workStage.Id == 0)
                throw new ArgumentException("ID этапа должен быть установлен", nameof(workStage));

            return await _workStageRepository.UpdateAsync(workStage);
        }

        public async Task DeleteWorkStageAsync(int id)
        {
            await _workStageRepository.DeleteAsync(id);
        }

        public async Task ChangeStatusAsync(int workStageId, WorkStageStatus newStatus)
        {
            var stage = await _workStageRepository.GetByIdAsync(workStageId);
            if (stage != null)
            {
                stage.Status = newStatus;
                await _workStageRepository.UpdateAsync(stage);
            }
        }

        public async Task UpdateProgressAsync(int workStageId, decimal progressPercent)
        {
            var stage = await _workStageRepository.GetByIdAsync(workStageId);
            if (stage != null)
            {
                stage.CompletionPercentage = Math.Max(0, Math.Min(100, progressPercent));

                if (stage.CompletionPercentage >= 100)
                    stage.Status = WorkStageStatus.Completed;
                else if (stage.CompletionPercentage > 0)
                    stage.Status = WorkStageStatus.InProgress;

                await _workStageRepository.UpdateAsync(stage);
            }
        }

        public async Task<decimal> GetTotalCostAsync(int workStageId)
        {
            var stage = await _workStageRepository.GetByIdAsync(workStageId);
            if (stage != null)
            {
                return stage.PlannedCost;
            }
            return 0;
        }
    }
}