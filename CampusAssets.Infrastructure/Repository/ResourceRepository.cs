using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using CampusAssets.Domain.Contracts;
using CampusAssets.Domain.Model;
using CampusAssets.Infrastructure.Data;

namespace CampusAssets.Infrastructure.Repository;

public sealed class ResourceRepository(CatalogContext context)
    : CatalogRepository<Resource, ResourceInput, ResourceView>(context)
{
    protected override Expression<Func<Resource, ResourceView>> Projection =>
        item => new ResourceView(
            item.Id,
            item.InventoryCode,
            item.Name,
            item.Category,
            item.Quantity,
            item.State,
            item.LicenseUntil,
            item.Notes,
            item.ClassroomId,
            item.Classroom.Code);

    protected override string Name(ResourceView item) => item.Name;

    protected override bool Matches(ResourceView item, string search) =>
        Contains(item.Name, search) ||
        Contains(item.InventoryCode, search) ||
        Contains(item.Notes, search) ||
        Contains(item.ClassroomCode, search);

    protected override Resource CreateEntity(ResourceInput input) => new(input);

    protected override void Revise(Resource entity, ResourceInput input) => entity.Revise(input);

    protected override async Task ValidateReferenceAsync(ResourceInput input, CancellationToken token)
    {
        if (!await Context.Classrooms.AnyAsync(item => item.Id == input.ClassroomId, token))
            throw new InvalidReferenceException(nameof(input.ClassroomId), "Аудитория не найдена.");
    }
}
