using FlavorAnalytics.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlavorAnalytics.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UnitsController(IUnitService unitService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await unitService.GetAllAsync());
}