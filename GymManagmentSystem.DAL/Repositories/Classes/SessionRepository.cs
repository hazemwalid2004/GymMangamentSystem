using GymManagmentSystem.DAL.DbContexts;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace GymManagmentSystem.DAL.Repositories.Classes
{
    public class SessionRepository:GenericRepository<session>,ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext)
        {
          _dbContext = dbContext;
        }

        public async Task<IEnumerable<session>> GetAllSessionsWitTrainerAndCategoryAsync(Expression<Func<session, bool>> predicate = null, CancellationToken ct = default)
        {
            IQueryable<session> Query = _dbContext.sessions.AsNoTracking()
                .Include(s => s.tranier)
                .Include(s => s.Category);

            if (predicate is not null)
            {
                Query = Query.Where(predicate);
            }

            return await Query.ToListAsync(ct);
        }

        public Task<int> GetCountOfBookedSlotsAsync(int SessionId, CancellationToken ct = default)
        => _dbContext.Bookings.AsNoTracking().CountAsync(b => b.sessionId == SessionId);

        public Task<session?> GetSessionWitTrainerAndCategoryAsync(int SessionId, CancellationToken ct = default)
        => _dbContext.sessions.AsNoTracking().Include(s => s.tranier).Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == SessionId);
    }
}
