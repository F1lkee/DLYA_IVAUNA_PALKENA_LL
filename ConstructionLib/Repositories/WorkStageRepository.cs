using ConstructionLib.Data;
using ConstructionLib.Models;
using ConstructionLib.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConstructionLib.Repositories
{
    public class WorkStageRepository : IWorkStageRepository
    {
        private readonly ConstructionDbContext _context;

        public WorkStageRepository(ConstructionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WorkStage>> GetAllAsync()
        {
            return await _context.WorkStages
                .Include(ws => ws.ParentStage)
                .Include(ws => ws.Contractor)
                .Include(ws => ws.WorkType)
                .Include(ws => ws.WorkReports)
                .ToListAsync();
        }

        public async Task<WorkStage?> GetByIdAsync(int id)
        {
            return await _context.WorkStages
                .Include(ws => ws.ParentStage)
                .Include(ws => ws.Contractor)
                .Include(ws => ws.WorkType)
                .Include(ws => ws.WorkReports)
                .FirstOrDefaultAsync(ws => ws.Id == id);
        }

        public async Task<IEnumerable<WorkStage>> GetByProjectAsync(int projectId)
        {
            return await _context.WorkStages
                .Include(ws => ws.ParentStage)
                .Include(ws => ws.Contractor)
                .Include(ws => ws.WorkType)
                .Where(ws => ws.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<IEnumerable<WorkStage>> GetRootStagesAsync(int projectId)
        {
            return await _context.WorkStages
                .Include(ws => ws.Contractor)
                .Include(ws => ws.WorkType)
                .Where(ws => ws.ProjectId == projectId && ws.ParentStageId == null)
                .ToListAsync();
        }

        public async Task<IEnumerable<WorkStage>> GetSubStagesAsync(int parentStageId)
        {
            return await _context.WorkStages
                .Include(ws => ws.Contractor)
                .Include(ws => ws.WorkType)
                .Where(ws => ws.ParentStageId == parentStageId)
                .ToListAsync();
        }

        public async Task<WorkStage> AddAsync(WorkStage entity)
        {
            await _context.WorkStages.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<WorkStage> UpdateAsync(WorkStage entity)
        {
            _context.WorkStages.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var stage = await _context.WorkStages.FindAsync(id);
            if (stage != null)
            {
                _context.WorkStages.Remove(stage);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.WorkStages.AnyAsync(ws => ws.Id == id);
        }
    }
}