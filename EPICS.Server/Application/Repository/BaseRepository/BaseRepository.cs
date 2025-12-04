using EPICS.Server.Data;
using Microsoft.EntityFrameworkCore;

namespace EPICS.Server.Application.Repository.BaseRepository
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {

        protected readonly EPicsDbContext _context;

        protected readonly DbSet<T> _dbSet;

        public BaseRepository(EPicsDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }



        public async Task<List<T>> GetAllAsync()
        {
            try
            {
                return await _dbSet.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve records.", ex);
            }
        }

        public async Task<T> GetByIntIdAsync(int id)
        {
            try
            {
                if (id > 0)
                {
                    return await _dbSet.FindAsync(id);
                }
                else
                {
                    throw new ApplicationException($"Failed to retrieve entity with ID {id}.");
                }

            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to retrieve entity with ID {id}.", ex);
            }
        }



        public async Task<T> GetByLongIdAsync(long id)
        {
            try
            {
                if (id > 0)
                {
                    return await _dbSet.FindAsync(id);
                }
                else
                {
                    throw new ApplicationException($"Failed to retrieve entity with ID {id}.");
                }

            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to retrieve entity with ID {id}.", ex);
            }
        }
        public async Task<T> SaveAsync(T entity)
        {
            try
            {
                var entry = _context.Entry(entity);
                if (entry.IsKeySet)
                {
                    _dbSet.Update(entity);
                }
                else
                {
                    _dbSet.Add(entity);
                }
                await _context.SaveChangesAsync();
                return entity;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to save entity.", ex);
            }
        }
        public async Task<bool> BatchSaveAsync(List<T> entities)
        {
            try
            {
                foreach (var entity in entities)
                {
                    if (entity != null)
                    {
                        var entry = _context.Entry(entity);
                        if (entry.IsKeySet)
                            _dbSet.Update(entity);
                        else
                            await _dbSet.AddAsync(entity);
                    }
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to save entities.", ex);
            }
        }


        public void Delete(T entity)
        {
            try
            {
                _dbSet.Remove(entity);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to delete entity.", ex);
            }
        }

        
    }
}
