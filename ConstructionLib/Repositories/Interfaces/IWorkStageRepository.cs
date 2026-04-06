using ConstructionLib.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConstructionLib.Repositories.Interfaces
{
    public interface IWorkStageRepository
    {
        Task<IEnumerable<WorkStage>> GetAllAsync();
        Task<WorkStage?> GetByIdAsync(int id);
        Task<IEnumerable<WorkStage>> GetByProjectAsync(int projectId);
        Task<IEnumerable<WorkStage>> GetRootStagesAsync(int projectId);
        Task<IEnumerable<WorkStage>> GetSubStagesAsync(int parentStageId);
        Task<WorkStage> AddAsync(WorkStage entity);
        Task<WorkStage> UpdateAsync(WorkStage entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}