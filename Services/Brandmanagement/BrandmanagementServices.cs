using Doan1.Dto;
using Doan1.Entities;
using Doan1.Extensions;
using Doan1.Repositories.Brandmanagement;
using Doan1.Repositories.Repository;

namespace Doan1.Services.Brandmanagement;

public class BrandmanagementServices(IBrandmanagementRepository brandmanagementRepository, IUnitOfWork unitOfWork): IBrandmanagementServices
{
    public async Task<Entities.Brandmanagement> CreateAsync(CreateBrandmanagement brandmanagement)
    {
        var newItem = new Entities.Brandmanagement
        {
            BrandmanagementCode = brandmanagement.BrandmanagementCode,
            UserId = brandmanagement.UserId,
            BrandmanagementLines = brandmanagement.BrandmanagementLines.Select(x => new BrandmanagementLine
            {
                ProductName = x.ProductName,
                Price = x.Price,
                Quantity = x.Quantity
            }).ToList()
        };
        brandmanagementRepository.Add(newItem);
        await unitOfWork.SaveChangesAsync();
        return newItem;
    }

    public async Task<Entities.Brandmanagement> UpdateAsync(int id, UpdateBrandmanagement brandmanagement)
    {
        var result = await brandmanagementRepository.FindByIdAsync(id);
        if (result is  null) throw new ApiBadRequestException("Brandmanagement not found");
        result.BrandmanagementCode = brandmanagement.BrandmanagementCode;
        result.UserId = brandmanagement.UserId;
        brandmanagementRepository.Update(result);
        await unitOfWork.SaveChangesAsync();
        return result;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var findBrandmanagement = await brandmanagementRepository.FindByIdAsync(id);
        if (findBrandmanagement is null) throw new ApiNotFoundException("Brandmanagement not found");
        var afterDelete =  brandmanagementRepository.Delete(findBrandmanagement);
        await unitOfWork.SaveChangesAsync();
        return afterDelete;
    }

    public async Task<Entities.Brandmanagement> GetByIdAsync(int id)
    {
        var result = await brandmanagementRepository.FindByIdAsync(id);
        if (result is null) throw new ApiNotFoundException("Brandmanagement not found");
        return result;
    }

    public async Task<Pagination> GetAllAsync(ParamQuery paramQuery)
    {
        var result = await brandmanagementRepository.GetAllAsync(paramQuery);
        return result;
    }
}