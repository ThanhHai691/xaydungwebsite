using Doan1.Data;
using Doan1.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Doan1.Repositories.Categorymanagement;

public class CategorymanagementRepository(AppDbContext context) : Repository<Entities.Categorymanagement>(context), ICategorymanagementRepository
{
    private readonly AppDbContext  _context;
    public async Task<Pagination> GetAllAsync(ParamQuery paramQuery)
    {
        var query = context.Categorymanagements.AsNoTracking().AsQueryable();
        if (!string.IsNullOrEmpty(paramQuery.Search))
        {
            query = query.Where(x =>x.CategorymanagementCode.Contains(paramQuery.Search));
        }

        var countAsync = await query.CountAsync();
        var result = await query
            .Include(x =>x.User )
            .Skip((paramQuery.Page - 1) * paramQuery.PageSize)
            .Take(paramQuery.PageSize)
            .ToListAsync();
        return new Pagination
        {
            Data = result,
            Page = paramQuery.Page,
            PageSize = paramQuery.PageSize,
            Total = countAsync

        };

    }

  
}