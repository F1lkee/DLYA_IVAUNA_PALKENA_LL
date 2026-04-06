using ConstructionLib.Data;
using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConstructionLib.Repositories
{
    /// <summary>
    /// Репозиторий клиентов
    /// </summary>
    public class ClientRepository : IClientRepository
    {
        private readonly ConstructionDbContext _context;

        public ClientRepository(ConstructionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Client>> GetAllAsync()
        {
            return await _context.Clients.ToListAsync();
        }

        public async Task<Client?> GetByIdAsync(int id)
        {
            return await _context.Clients.FindAsync(id);
        }

        public async Task<IEnumerable<Client>> GetByTypeAsync(ClientType type)
        {
            return await _context.Clients
                .Where(c => c.Type == type)
                .ToListAsync();
        }

        public async Task<Client?> GetByInnAsync(string inn)
        {
            return await _context.Clients
                .FirstOrDefaultAsync(c => c.Inn == inn);
        }

        public async Task<IEnumerable<Client>> SearchAsync(string searchTerm)
        {
            return await _context.Clients
                .Where(c => c.Name.Contains(searchTerm) || 
                           (c.ContactPerson != null && c.ContactPerson.Contains(searchTerm)))
                .ToListAsync();
        }

        public async Task<Client> AddAsync(Client entity)
        {
            _context.Clients.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Client> UpdateAsync(Client entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client != null)
            {
                _context.Clients.Remove(client);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Clients.AnyAsync(c => c.Id == id);
        }
    }
}
