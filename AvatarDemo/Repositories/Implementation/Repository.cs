using AvatarDemo.Data;
using AvatarDemo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AvatarDemo.Repositories.Implementation
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
        }

        public T Add(T model)
        {
            _dbSet.Add(model);
            _dbContext.SaveChanges();
            return model;
        }

        public async Task<T> AddAsync(T model)
        {
            await _dbSet.AddAsync(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public T Delete(T model)
        {
            _dbSet.Remove(model);
            _dbContext.SaveChangesAsync();
            return model;
        }

        public async Task<T> DeleteAsync(T model)
        {
            _dbSet.Remove(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }

        public List<T> GetAll()
        {
            return _dbSet.ToList();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.AsNoTracking().ToListAsync();
        }

        public T GetById(object id)
        {
            return _dbSet.Find(id);
        }

        public async Task<T> GetByIdAsync(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public T Update(T model)
        {
            _dbSet.Update(model);
            _dbContext.SaveChanges();
            return model;
        }

        public async Task<T> UpdateAsync(T model)
        {
            _dbSet.Update(model);
            await _dbContext.SaveChangesAsync();
            return model;
        }
    }
}
