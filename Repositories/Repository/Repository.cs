using Doan1.Data;
using Doan1.Repositories.Repository;
using Microsoft.EntityFrameworkCore;

namespace Doan1.Repositories;

public class Repository<T> (AppDbContext context) : IRepository<T> where T : class, IEntity
{
   

    public  IQueryable<T> Query()
    {
        return context.Set<T>();
    }

    public async Task<T?> FindByIdAsync(int id)
    {
        
        return await Query().FirstOrDefaultAsync(x => x.Id == id );
    }


    public  bool Add(T entity)
    {
        context.Set<T>().Add(entity);
        return true;
    }

  

    public bool AddRange(List<T> entities)
    {
        context.Set<T>().AddRange(entities);
        return true;
    }

    public bool Update(T entity)
    {
        context.Set<T>().Update(entity);
        return true;
    }

    public bool UpdateRange(List<T> entities)
    {
        context.Set<T>().UpdateRange(entities);
        return true;
    }

    public bool Delete(T entity)
    {
        context.Set<T>().Remove(entity);
        return true;
    }

    public bool DeleteRange(List<T> entities)
    {
        context.Set<T>().RemoveRange(entities);
        return true;
    }
}