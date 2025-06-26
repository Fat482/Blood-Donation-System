using DuyBranch.Data;
using DuyBranch.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Repositories.Implementations
{
    public class EfRepository<T> : IRepository<T> where T : class
    {
        private readonly BloodDonationSystemContext _db;
        private readonly DbSet<T> _set;

        public EfRepository(BloodDonationSystemContext db)
        {
            _db = db;
            _set = _db.Set<T>();
        }

        public async Task<T?> GetAsync(int id) => await _set.FindAsync(id);
        public async Task AddAsync(T entity) => await _set.AddAsync(entity);
        public void Update(T entity) => _set.Update(entity);
        public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
    }
}
