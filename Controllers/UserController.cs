using Doan1.Data;
using Doan1.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Doan1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(AppDbContext context) :ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var result = await context.Users.ToListAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await context.Users.FindAsync(id);
        return Ok(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] User dto)
    {
        var user = new User
        {
          FullName = dto.FullName,
          Age = dto.Age,
        };
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return Ok(user);
    }

    [HttpPut("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> UpdateCategorymanagementAsync([FromRoute]int id, [FromBody] User dto)
    {
        var findInDatabase = await context.Users.FirstOrDefaultAsync(x =>  x.Id == id);
        if (findInDatabase == null) return NotFound("khong tim thay san pham");
        findInDatabase.FullName = dto.FullName;
        findInDatabase.Age = dto.Age;
        await context.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> DeleteCategorymanagementAsync([FromRoute] int id)
    {
        var result = await context.Users.FirstOrDefaultAsync(x =>x.Id == id);
        if (result == null) return NotFound("khong tim thay san pham");
        context.Users.Remove(result);
        await context.SaveChangesAsync();
        return Ok();
    }
}