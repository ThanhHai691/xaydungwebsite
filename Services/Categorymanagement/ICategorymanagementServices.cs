using Doan1.Dto;
using Doan1.Extensions;

namespace Doan1.Services.Categorymanagement;

public interface ICategorymanagementServices
{
    Task<Entities.Categorymanagement> CreateAsync(CreateCategorymanagement categorymanagement);
    Task<Entities.Categorymanagement> UpdateAsync(int id ,UpdateCategorymanagement categorymanagement);
    Task<bool> DeleteAsync(int id);
    Task<Entities.Categorymanagement>  GetByIdAsync(int id);
    Task<Pagination> GetAllAsync(ParamQuery paramQuery);
    
    
}

