using Doan1.Extensions;
using Doan1.Repositories.Repository;



namespace Doan1.Repositories.Brandmanagement;

public interface IBrandmanagementRepository : IRepository<Entities.Brandmanagement>

{
    public Task<Pagination> GetAllAsync(ParamQuery paramQuery);
}






