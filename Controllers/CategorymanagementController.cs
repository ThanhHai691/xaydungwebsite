using Doan1.Dto;
using Doan1.Extensions;
using Doan1.Services.Categorymanagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Doan1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategorymanagementController(ICategorymanagementServices categorymanagementServices): ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] ParamQuery paramQuery)
    {
        var result = await categorymanagementServices.GetAllAsync(paramQuery);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await categorymanagementServices.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> CreateCategorymanagementAsync([FromBody] CreateCategorymanagement dto)
    {
        await categorymanagementServices.CreateAsync(dto);
        return Ok();
    }

    [HttpPut("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> UpdateCategorymanagementAsync([FromRoute] int id,
        [FromBody] UpdateCategorymanagement dto)
    {
        await categorymanagementServices.UpdateAsync(id,dto);
        return Ok();    
    }

    [HttpDelete("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteCategorymanagementAsync([FromRoute] int id)
    {
        await categorymanagementServices.DeleteAsync(id);
        return Ok();
    }
}