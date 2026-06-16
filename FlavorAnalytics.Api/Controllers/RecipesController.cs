using FlavorAnalytics.Application.Interfaces;
using FlavorAnalytics.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FlavorAnalytics.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController(IRecipeService recipeService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var summaries = await recipeService.GetRecipeSummariesAsync();
        return Ok(summaries);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var recipe = await recipeService.GetByIdAsync(id);
        return recipe is not null ? Ok(recipe) : NotFound();
    }

    [HttpGet("{id:int}/scale/{factor:decimal}")]
    public async Task<IActionResult> GetScaled(int id, decimal factor)
    {
        var scaledRecipe = await recipeService.GetScaledRecipeAsync(id, factor);
        return scaledRecipe is not null ? Ok(scaledRecipe) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Recipe recipe)
    {
        var id = await recipeService.CreateRecipeAsync(recipe);
        return CreatedAtAction(nameof(GetById), new { id }, recipe);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] Recipe recipe)
    {
        await recipeService.UpdateRecipeAsync(recipe);

        return NoContent();
    }

    [HttpPost("{id:int}/image")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        if (file is null || file.Length == 0)
            return BadRequest("No file provided.");

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp" };
        if (!allowedTypes.Contains(file.ContentType))
            return BadRequest("Only JPEG, PNG, and WebP images are supported.");

        const long maxSize = 5 * 1024 * 1024; // 5MB
        if (file.Length > maxSize)
            return BadRequest("Image must be smaller than 5MB.");

        await using var stream = file.OpenReadStream();
        var imageUrl = await recipeService.UploadImageAsync(id, stream, file.ContentType);
        return Ok(new { ImageUrl = imageUrl });
    }

    [HttpDelete("{id:int}/image")]
    public async Task<IActionResult> DeleteImage(int id)
    {
        await recipeService.DeleteImageAsync(id);
        return NoContent();
    }
}
