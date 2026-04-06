using ConstructionLib.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConstructionLib.Repositories.Interfaces
{
    public interface IMaterialRepository
    {
        Task<IEnumerable<Material>> GetAllAsync();
        Task<Material?> GetByIdAsync(int id);
        Task<IEnumerable<Material>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<Material>> GetInStockAsync();
        Task<Material> AddAsync(Material entity);
        Task<Material> UpdateAsync(Material entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByArticleAsync(string article);
        Task<bool> DecreaseStockAsync(int materialId, int quantity);
        Task<bool> IncreaseStockAsync(int materialId, int quantity);
        Task<decimal> GetTotalStockValueAsync();
    }
}