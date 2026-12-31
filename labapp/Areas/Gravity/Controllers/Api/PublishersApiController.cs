using System.ComponentModel.DataAnnotations;
using labapp.Gravity.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace labapp.Areas.Gravity.Controllers.Api;

[ApiController]
[Route("api/gravity/publishers")]
[Authorize]
[Produces("application/json")]
public class PublishersApiController(GravityContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PublisherOptionDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<PublisherOptionDto>>> Search(
        [FromQuery, Required, MinLength(2), MaxLength(100)] string name,
        [FromQuery, Range(1, 50)] int limit = 20,
        CancellationToken ct = default)
    {
        var pattern = $"%{name.Trim()}%";
        var items = await db.Publishers
            .AsNoTracking()
            .Where(p => p.PublisherName != null && EF.Functions.Like(p.PublisherName, pattern))
            .OrderBy(p => p.PublisherName)
            .Take(limit)
            .Select(p => new PublisherOptionDto(p.PublisherId, p.PublisherName!))
            .ToListAsync(ct);

        return Ok(items);
    }
}

public record PublisherOptionDto(int Id, string Name);