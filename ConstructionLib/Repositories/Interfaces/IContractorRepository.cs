using ConstructionLib.Models;

namespace ConstructionLib.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория подрядчиков
    /// </summary>
    public interface IContractorRepository : IRepository<Contractor>
    {
        Task<IEnumerable<Contractor>> GetByRatingAsync(int minRating);
        Task<IEnumerable<Contractor>> GetBySpecializationAsync(string specialization);
        Task<Contractor?> GetByInnAsync(string inn);
        Task<IEnumerable<Contractor>> SearchAsync(string searchTerm);
    }
}
