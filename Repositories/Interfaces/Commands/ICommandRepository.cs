namespace UserModuleAPI.Repositories.Interfaces.Commands 
{
    public interface ICommandRepository<T> where T : class
    {
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
    }
}