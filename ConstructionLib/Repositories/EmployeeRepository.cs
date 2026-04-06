using ConstructionLib.Data;
using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConstructionLib.Repositories
{
    /// <summary>
    /// Репозиторий сотрудников
    /// </summary>
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ConstructionDbContext _context;

        public EmployeeRepository(ConstructionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Employees
                .Include(e => e.Position)
                .ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<Employee>> GetByPositionAsync(int positionId)
        {
            return await _context.Employees
                .Include(e => e.Position)
                .Where(e => e.PositionId == positionId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Employee>> GetActiveAsync()
        {
            return await _context.Employees
                .Include(e => e.Position)
                .Where(e => e.Status == EmployeeStatus.Active)
                .ToListAsync();
        }

        public async Task<IEnumerable<Employee>> GetByProjectAsync(int projectId)
        {
            return await _context.ProjectEmployees
                .Where(pe => pe.ProjectId == projectId)
                .Select(pe => pe.Employee)
                .Include(e => e.Position)
                .ToListAsync();
        }

        public async Task<Employee?> GetByFullNameAsync(string lastName, string firstName)
        {
            return await _context.Employees
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.LastName == lastName && e.FirstName == firstName);
        }

        public async Task<Employee> AddAsync(Employee entity)
        {
            _context.Employees.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Employee> UpdateAsync(Employee entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Employees.AnyAsync(e => e.Id == id);
        }
    }
}
