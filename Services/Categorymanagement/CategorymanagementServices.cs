using Doan1.Dto;
using Doan1.Entities;
using Doan1.Extensions;
using Doan1.Repositories.Categorymanagement;
using Doan1.Repositories.Repository;

namespace Doan1.Services.Categorymanagement;

public class CategorymanagementServices(ICategorymanagementRepository categorymanagementRepository, IUnitOfWork unitOfWork): ICategorymanagementServices
{
    public async Task<Entities.Categorymanagement> CreateAsync(CreateCategorymanagement categorymanagement)
    {
        var newItem = new Entities.Categorymanagement
        {
            CategorymanagementCode = categorymanagement.CategorymanagementCode,
            UserId = categorymanagement.UserId,
            CategorymanagementLines = categorymanagement.CategorymanagementLines.Select(x => new CategorymanagementLine
            {
                ProductName = x.ProductName,
                Price = x.Price,
                Quantity = x.Quantity
            }).ToList()
        };
        var result = categorymanagementRepository.Add(newItem);
        await unitOfWork.SaveChangesAsync();
        return newItem;
    }

    public async Task<Entities.Categorymanagement> UpdateAsync(int id, UpdateCategorymanagement categorymanagement)
    {
      var result = await categorymanagementRepository.FindByIdAsync(id);
      if (result is null) throw new AbandonedMutexException("khong tim thay san pham");
      result.CategorymanagementCode = categorymanagement.CategorymanagementCode;
      result.UserId = categorymanagement.UserId;
      categorymanagementRepository.Update(result);
      await unitOfWork.SaveChangesAsync();
      return result;

    }

    public async Task<bool> DeleteAsync(int id)
    {
        var findCategorymanagement = await categorymanagementRepository.FindByIdAsync(id);
        if (findCategorymanagement is null) throw new AbandonedMutexException("khong tim thay san pham");
        var afterDelete =  categorymanagementRepository.Delete(findCategorymanagement);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<Entities.Categorymanagement> GetByIdAsync(int id)
    {
            var result = await categorymanagementRepository.FindByIdAsync(id);
            if (result is null) throw new AbandonedMutexException("khong tim thay san pham");
            return result;
    }

    public async Task<Pagination> GetAllAsync(ParamQuery paramQuery)
    {
       var result = await categorymanagementRepository.GetAllAsync(paramQuery);
       return result;
    }
}





