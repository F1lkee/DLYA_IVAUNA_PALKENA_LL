using ConstructionLib.Data;
using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConstructionLib.Repositories
{
    /// <summary>
    /// Репозиторий подрядчиков
    /// </summary>
    public class ContractorRepository : IContractorRepository
    {
        private readonly ConstructionDbContext _context;

        public ContractorRepository(ConstructionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Contractor>> GetAllAsync()
        {
            return await _context.Contractors.ToListAsync();
        }

        public async Task<Contractor?> GetByIdAsync(int id)
        {
            return await _context.Contractors.FindAsync(id);
        }

        public async Task<IEnumerable<Contractor>> GetByRatingAsync(int minRating)
        {
            return await _context.Contractors
                .Where(c => c.Rating >= minRating)
                .OrderByDescending(c => c.Rating)
                .ToListAsync();
        }

        public async Task<IEnumerable<Contractor>> GetBySpecializationAsync(string specialization)
        {
            return await _context.Contractors
                .Where(c => c.Specialization != null && c.Specialization.Contains(specialization))
                .ToListAsync();
        }

        public async Task<Contractor?> GetByInnAsync(string inn)
        {
            return await _context.Contractors
                .FirstOrDefaultAsync(c => c.Inn == inn);
        }

        public async Task<IEnumerable<Contractor>> SearchAsync(string searchTerm)
        {
            return await _context.Contractors
                .Where(c => c.Name.Contains(searchTerm) || 
                           (c.Specialization != null && c.Specialization.Contains(searchTerm)))
                .ToListAsync();
        }

        public async Task<Contractor> AddAsync(Contractor entity)
        {
            _context.Contractors.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Contractor> UpdateAsync(Contractor entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var contractor = await _context.Contractors.FindAsync(id);
            if (contractor != null)
            {
                _context.Contractors.Remove(contractor);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Contractors.AnyAsync(c => c.Id == id);
        }
    }
}
