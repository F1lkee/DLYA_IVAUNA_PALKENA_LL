using ConstructionLib.Data;
using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ConstructionDbContext _context;

        public ProjectRepository(ConstructionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            return await _context.Projects
                .Include(p => p.ProjectType)
                .Include(p => p.Client)
                .Include(p => p.GeneralContractor)
                .Include(p => p.ProjectManager)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.ProjectType)
                .Include(p => p.Client)
                .Include(p => p.GeneralContractor)
                .Include(p => p.ProjectManager)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Project>> GetActiveAsync()
        {
            return await _context.Projects
                .Include(p => p.ProjectType)
                .Include(p => p.Client)
                .Include(p => p.GeneralContractor)
                .Include(p => p.ProjectManager)
                .Where(p => p.Status == ProjectStatus.Active)
                .ToListAsync();
        }

        public async Task<Project> AddAsync(Project entity)
        {
            await _context.Projects.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Project> UpdateAsync(Project entity)
        {
            _context.Projects.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Projects.AnyAsync(p => p.Id == id);
        }
    }
}