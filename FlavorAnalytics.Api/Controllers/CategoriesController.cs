using FlavorAnalytics.Application.Interfaces;
using FlavorAnalytics.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FlavorAnalytics.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await categoryService.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Category category)
    {
        var id = await categoryService.CreateAsync(category);
        category.Id = id;
        return CreatedAtAction(nameof(GetAll), new { id }, category);
    }
}
