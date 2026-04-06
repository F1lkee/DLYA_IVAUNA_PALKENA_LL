using ConstructionLib.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConstructionLib.Repositories.Interfaces
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetAllAsync();
        Task<Project?> GetByIdAsync(int id);
        Task<IEnumerable<Project>> GetActiveAsync();
        Task<Project> AddAsync(Project entity);
        Task<Project> UpdateAsync(Project entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}