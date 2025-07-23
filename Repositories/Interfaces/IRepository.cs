namespace BloodDonationSupportSystem.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        Task SaveChangesAsync();

        IQueryable<T> GetAll();
        Task<T?> GetByIdAsync(object id, CancellationToken ct = default);
        Task AddAsync(T entity, CancellationToken ct = default);
        void Remove(T entity);
    }
}
