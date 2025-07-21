using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Repositories.Interfaces;

namespace BloodDonationSupportSystem.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BloodDonationSystemContext _ctx;
        private readonly Dictionary<Type, object> _repos = new();
        public UnitOfWork(BloodDonationSystemContext ctx) => _ctx = ctx;

        public IRepository<T> Repository<T>() where T : class
        {
            if (_repos.TryGetValue(typeof(T), out var repo)) return (IRepository<T>)repo;
            var newRepo = new Repository<T>(_ctx);
            _repos[typeof(T)] = newRepo;
            return newRepo;
        }
        public Task<int> SaveChangesAsync(CancellationToken ct = default) => _ctx.SaveChangesAsync(ct);
        public void Dispose() => _ctx.Dispose();
    }
}
