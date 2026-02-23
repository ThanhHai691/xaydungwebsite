using Doan1.Entities;
using Doan1.Extensions;
using Doan1.Repositories.Repository;
namespace Doan1.Repositories.Categorymanagement;

public interface ICategorymanagementRepository: IRepository<Entities.Categorymanagement>
{
    public Task<Pagination> GetAllAsync(ParamQuery paramQuery);
}





