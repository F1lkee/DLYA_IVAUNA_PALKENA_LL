using ConstructionLib.Models;

namespace ConstructionLib.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория сотрудников
    /// </summary>
    public interface IEmployeeRepository : IRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetByPositionAsync(int positionId);
        Task<IEnumerable<Employee>> GetActiveAsync();
        Task<IEnumerable<Employee>> GetByProjectAsync(int projectId);
        Task<Employee?> GetByFullNameAsync(string lastName, string firstName);
    }
}
