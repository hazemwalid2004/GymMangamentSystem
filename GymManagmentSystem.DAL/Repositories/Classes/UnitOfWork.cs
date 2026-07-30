using GymManagmentSystem.DAL.DbContexts;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentSystem.DAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = [];
        private readonly GymDbContext _dbContext;
        private readonly ISessionRepository SessionRepository;
        public UnitOfWork(GymDbContext dbContext,ISessionRepository sessionRepository) 
        {
            _dbContext = dbContext;
            _sessionRepository = sessionRepository;
        }
        public ISessionRepository _sessionRepository { get; }
        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var TypeName = typeof(TEntity).Name;
            if(_repositories.TryGetValue(TypeName, out object? Value))
            {
                return (IGenericRepository<TEntity>)Value;
            }
            var Repo = new GenericRepository<TEntity>(_dbContext);
            _repositories[TypeName] = Repo;
            return Repo;
        }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
            => _dbContext.SaveChangesAsync(ct);
    }
}
