namespace AvatarDemo.Repositories.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T> GetByIdAsync(object id);
        T GetById(object id);

        Task<List<T>> GetAllAsync();
        List<T> GetAll();

        Task<T> AddAsync(T model);
        T Add(T model);

        T Update(T model);
        Task<T> UpdateAsync(T model);

        T Delete(T model);
        Task<T> DeleteAsync(T model);
    }
}
