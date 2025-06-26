namespace DuyBranch.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetAsync(int id);
        Task AddAsync(T entity);
        void Update(T entity);
        Task SaveChangesAsync();
    }
}
