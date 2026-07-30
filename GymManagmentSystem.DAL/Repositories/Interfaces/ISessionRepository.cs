using GymManagmentSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Repositories.Interfaces
{
    public interface ISessionRepository:IGenericRepository<session>

    {
        Task<IEnumerable<session>> GetAllSessionsWitTrainerAndCategoryAsync(Expression<Func<session,bool>> predicate=null,CancellationToken ct = default);
        Task<session?> GetSessionWitTrainerAndCategoryAsync(int SessionId,CancellationToken ct = default);
        Task<int> GetCountOfBookedSlotsAsync(int SessionId, CancellationToken ct = default);
    }
}
