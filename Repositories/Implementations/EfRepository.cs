using BloodDonationSupportSystem.Data;
using BloodDonationSupportSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSupportSystem.Repositories.Implementations;

/// <summary>
///  Generic EF-Core repository.
///  Sử dụng AsNoTracking() cho GetAll() để truy vấn chỉ-đọc hiệu quả hơn.
/// </summary>
public class EfRepository<T> : IRepository<T> where T : class
{
    private readonly BloodDonationSystemContext _db;
    private readonly DbSet<T> _set;

    public EfRepository(BloodDonationSystemContext db)
    {
        _db = db;
        _set = _db.Set<T>();
    }

    /* -------------------- READ -------------------- */
    public IQueryable<T> GetAll() => _set.AsNoTracking();

    public Task<T?> GetByIdAsync(object id, CancellationToken ct = default)
        => _set.FindAsync(new[] { id }, ct).AsTask();

    /* -------------------- WRITE ------------------- */
    public Task AddAsync(T entity, CancellationToken ct = default)
        => _set.AddAsync(entity, ct).AsTask();

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);

    /* -------------- Optional helper --------------- */
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);

    public async Task<T?> GetAsync(int id) => await _set.FindAsync(id);

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
}
