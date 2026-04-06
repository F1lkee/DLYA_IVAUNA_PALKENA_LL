using ConstructionLib.Models;

namespace ConstructionLib.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория клиентов
    /// </summary>
    public interface IClientRepository : IRepository<Client>
    {
        Task<IEnumerable<Client>> GetByTypeAsync(ClientType type);
        Task<Client?> GetByInnAsync(string inn);
        Task<IEnumerable<Client>> SearchAsync(string searchTerm);
    }
}
