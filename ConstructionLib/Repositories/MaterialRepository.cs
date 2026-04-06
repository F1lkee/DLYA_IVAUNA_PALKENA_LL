using ConstructionLib.Data;
using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Repositories
{
    public class MaterialRepository : IMaterialRepository
    {
        private readonly ConstructionDbContext _context;

        public MaterialRepository(ConstructionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Material>> GetAllAsync()
        {
            return await _context.Materials
                .Include(m => m.Category)
                .Include(m => m.Supplier)
                .ToListAsync();
        }

        public async Task<Material?> GetByIdAsync(int id)
        {
            return await _context.Materials
                .Include(m => m.Category)
                .Include(m => m.Supplier)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Material>> GetByCategoryAsync(int categoryId)
        {
            return await _context.Materials
                .Include(m => m.Category)
                .Include(m => m.Supplier)
                .Where(m => m.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Material>> GetInStockAsync()
        {
            return await _context.Materials
                .Include(m => m.Category)
                .Include(m => m.Supplier)
                .Where(m => m.StockQuantity > 0)
                .ToListAsync();
        }

        public async Task<Material> AddAsync(Material entity)
        {
            await _context.Materials.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Material> UpdateAsync(Material entity)
        {
            _context.Materials.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var material = await _context.Materials.FindAsync(id);
            if (material != null)
            {
                _context.Materials.Remove(material);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Materials.AnyAsync(m => m.Id == id);
        }

        public async Task<bool> ExistsByArticleAsync(string article)
        {
            return await _context.Materials.AnyAsync(m => m.Article == article);
        }

        public async Task<bool> DecreaseStockAsync(int materialId, int quantity)
        {
            var material = await _context.Materials.FindAsync(materialId);
            if (material != null && material.StockQuantity >= quantity)
            {
                material.StockQuantity -= quantity;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> IncreaseStockAsync(int materialId, int quantity)
        {
            var material = await _context.Materials.FindAsync(materialId);
            if (material != null)
            {
                material.StockQuantity += quantity;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<decimal> GetTotalStockValueAsync()
        {
            return await _context.Materials
                .SumAsync(m => m.StockQuantity * m.UnitPrice);
        }
    }
}