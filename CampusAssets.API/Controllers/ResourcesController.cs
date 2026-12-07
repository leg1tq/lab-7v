using Microsoft.AspNetCore.Mvc;
using CampusAssets.Domain.Contracts;

namespace CampusAssets.API.Controllers;

[ApiController]
[Route("api/resources")]
public sealed class ResourcesController(ICatalogRepository<ResourceInput, ResourceView> repository) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<ResourceView>> List([FromQuery] string? q, CancellationToken token) =>
        repository.ListAsync(q, token);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ResourceView>> Get(Guid id, CancellationToken token)
    {
        var item = await repository.FindAsync(id, token);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ResourceInput input, CancellationToken token)
    {
        var id = await repository.CreateAsync(input, token);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, ResourceInput input, CancellationToken token) =>
        await repository.UpdateAsync(id, input, token) ? NoContent() : NotFound();

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken token) =>
        await repository.DeleteAsync(id, token) ? NoContent() : NotFound();
}
