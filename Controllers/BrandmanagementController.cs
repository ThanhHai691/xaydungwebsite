using Doan1.Dto;
using Doan1.Entities;
using Doan1.Extensions;
using Doan1.Repositories.Brandmanagement;
using Doan1.Services.Brandmanagement;
using Microsoft.AspNetCore.Mvc;

namespace Doan1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandmanagementController(IBrandmanagementServices brandmanagementServices) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ParamQuery paramQuery)
    {
        var result = await brandmanagementServices.GetAllAsync(paramQuery);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await brandmanagementServices.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategorymanagementAsync([FromBody] CreateBrandmanagement dto)
    {
        await brandmanagementServices.CreateAsync(dto);
        return Ok();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBrandmanagementAsync([FromRoute] int id,
        [FromBody] UpdateBrandmanagement dto)
    {
        await brandmanagementServices.UpdateAsync(id,dto);
        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBrandmanagementAsync([FromRoute] int id)
    {
        await brandmanagementServices.DeleteAsync(id);
        return Ok();
    }
}