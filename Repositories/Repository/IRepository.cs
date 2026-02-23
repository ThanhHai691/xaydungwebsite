namespace Doan1.Repositories.Repository;

public interface IRepository<T> where T : class
{
    IQueryable<T> Query();
    Task<T?> FindByIdAsync(int id);
    bool Add(T entity);
    bool AddRange(List<T> entities);
    bool Update(T entity);
    bool UpdateRange(List<T> entities);
    bool Delete(T entity);
   bool DeleteRange(List<T> entities); 
    
}