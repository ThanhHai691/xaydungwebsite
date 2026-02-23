using Doan1.Data;
using Doan1.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Doan1.Repositories.Brandmanagement;

public class BrandmanagementRepository(AppDbContext context): Repository<Entities.Brandmanagement>(context), IBrandmanagementRepository
{
    private readonly AppDbContext _context;
    
    public async Task<Pagination> GetAllAsync(ParamQuery paramQuery)
    {
        var query = _context.Brandmanagements.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(paramQuery.Search))
        {
            query = query.Where(x =>x.BrandmanagementCode.Contains(paramQuery.Search) );
        }

        var countAsync = await query.CountAsync();
        var result = await query
            .Include(x => x.User)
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