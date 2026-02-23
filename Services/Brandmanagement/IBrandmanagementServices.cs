using Doan1.Dto;
using Doan1.Extensions;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

namespace Doan1.Services.Brandmanagement;

public interface IBrandmanagementServices
{
    Task<Entities.Brandmanagement> CreateAsync(CreateBrandmanagement brandmanagement);
    Task<Entities.Brandmanagement> UpdateAsync(int id,UpdateBrandmanagement brandmanagement);
    Task<bool> DeleteAsync(int id);
    Task<Entities.Brandmanagement> GetByIdAsync(int id);
    Task<Pagination> GetAllAsync(ParamQuery paramQuery);
    
}