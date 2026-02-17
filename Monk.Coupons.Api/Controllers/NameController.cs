using Microsoft.AspNetCore.Mvc;
using Monk.Coupons.Api.Application.Services;

namespace Monk.Coupons.Api.Controllers;

[ApiController]
[Route("NameAge")]
public sealed class NameController(INameService nameService) : ControllerBase
{
    [HttpGet("{name}")]
    public async Task<IActionResult> GetName(string name)
    {
        var result = await nameService.GetNameInfoAsync(name);
        return Ok(result);
    }
}