using GymManagmentSystem.DAL.DbContexts;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbcontext;

        public PlanRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<int> AddAsync(Plan plan)
        {
            _dbcontext.plans.Add(plan);
            return await _dbcontext.SaveChangesAsync();
        }

        public async Task<int> DeleteAsync(Plan plan)
        {
            _dbcontext.plans.Remove(plan);
            return await _dbcontext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
           IQueryable<Plan> Quary = tracking? _dbcontext.plans:_dbcontext.plans.AsNoTracking();
           return await Quary.ToListAsync();
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.plans.FindAsync(id, ct);
        }

        public async Task<int> UpdateAsync(Plan plan)
        {
            _dbcontext.plans.Update(plan);
            return await _dbcontext.SaveChangesAsync();
        }
    }
}
