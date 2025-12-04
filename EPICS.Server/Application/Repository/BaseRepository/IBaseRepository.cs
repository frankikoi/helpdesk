namespace EPICS.Server.Application.Repository.BaseRepository
{
    public interface IBaseRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();

        Task<T> GetByIntIdAsync(int id);

        Task<T> GetByLongIdAsync(long id);

        Task<T> SaveAsync(T entity);

        Task<bool> BatchSaveAsync(List<T> entities);

        void Delete(T entity);
    }
}
