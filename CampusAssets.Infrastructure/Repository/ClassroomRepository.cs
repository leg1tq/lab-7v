using System.Linq.Expressions;
using CampusAssets.Domain.Contracts;
using CampusAssets.Domain.Model;
using CampusAssets.Infrastructure.Data;

namespace CampusAssets.Infrastructure.Repository;

public sealed class ClassroomRepository(CatalogContext context)
    : CatalogRepository<Classroom, ClassroomInput, ClassroomView>(context)
{
    protected override Expression<Func<Classroom, ClassroomView>> Projection =>
        item => new ClassroomView(
            item.Id,
            item.Code,
            item.Name,
            item.Building,
            item.Capacity);

    protected override string Name(ClassroomView item) => item.Name;

    protected override bool Matches(ClassroomView item, string search) =>
        Contains(item.Code, search) ||
        Contains(item.Name, search) ||
        Contains(item.Building, search);

    protected override Classroom CreateEntity(ClassroomInput input) => new(input);

    protected override void Revise(Classroom entity, ClassroomInput input) => entity.Revise(input);
}
