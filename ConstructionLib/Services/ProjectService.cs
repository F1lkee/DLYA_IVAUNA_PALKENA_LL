using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Services
{
    public class ProjectStatistics
    {
        public int TotalProjects { get; set; }
        public int ActiveProjects { get; set; }
        public int CompletedProjects { get; set; }
        public decimal TotalBudget { get; set; }
        public decimal TotalExpenses { get; set; }
        public double AverageCompletion { get; set; }
    }

    public class ProjectService
    {
        private readonly IProjectRepository _projectRepository;

        public ProjectService(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<IEnumerable<Project>> GetAllProjectsAsync()
        {
            return await _projectRepository.GetAllAsync();
        }

        public async Task<Project?> GetProjectByIdAsync(int id)
        {
            return await _projectRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Project>> GetActiveProjectsAsync()
        {
            return await _projectRepository.GetActiveAsync();
        }

        public async Task<Project> CreateProjectAsync(Project project)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            if (string.IsNullOrWhiteSpace(project.Name))
                throw new ArgumentException("Название проекта обязательно", nameof(project));

            if (project.StartDate == default)
                project.StartDate = DateTime.UtcNow.Date;

            if (project.Status == default)
                project.Status = ProjectStatus.Active;

            return await _projectRepository.AddAsync(project);
        }

        public async Task<Project> UpdateProjectAsync(Project project)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            if (project.Id == 0)
                throw new ArgumentException("ID проекта должен быть установлен", nameof(project));

            return await _projectRepository.UpdateAsync(project);
        }

        public async Task DeleteProjectAsync(int id)
        {
            await _projectRepository.DeleteAsync(id);
        }

        public async Task ChangeStatusAsync(int projectId, ProjectStatus newStatus)
        {
            var project = await _projectRepository.GetByIdAsync(projectId);
            if (project != null)
            {
                project.Status = newStatus;
                await _projectRepository.UpdateAsync(project);
            }
        }

        public async Task<ProjectStatistics> GetStatisticsAsync()
        {
            var projects = await _projectRepository.GetAllAsync();

            var completed = projects.Count(p => p.Status == ProjectStatus.Completed);
            var total = projects.Count();
            var avgCompletion = total > 0 ? (double)completed / total * 100 : 0;

            return new ProjectStatistics
            {
                TotalProjects = total,
                ActiveProjects = projects.Count(p => p.Status == ProjectStatus.Active || p.Status == ProjectStatus.InProgress),
                CompletedProjects = completed,
                TotalBudget = projects.Sum(p => p.Budget),
                TotalExpenses = projects.Sum(p => p.ActualExpenses),
                AverageCompletion = avgCompletion
            };
        }
    }
}