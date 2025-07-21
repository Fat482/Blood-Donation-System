using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly BloodDonationSystemContext _ctx;
        protected readonly DbSet<T> _dbSet;
        public Repository(BloodDonationSystemContext ctx)
        { _ctx = ctx; _dbSet = ctx.Set<T>(); }

        public IQueryable<T> GetAll() => _dbSet.AsNoTracking();
        public Task<T?> GetByIdAsync(object id, CancellationToken ct = default) => _dbSet.FindAsync(id, ct).AsTask();
        public Task AddAsync(T entity, CancellationToken ct = default) => _dbSet.AddAsync(entity, ct).AsTask();
        public void Update(T entity) => _dbSet.Update(entity);
        public void Remove(T entity) => _dbSet.Remove(entity);

        public Task<T?> GetAsync(int id)
        {
            return null;
        }

        public Task AddAsync(T entity)
        {
            return null;
        }

        public Task SaveChangesAsync()
        {
            return null;
        }
    }
}
