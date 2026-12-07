using System.ComponentModel.DataAnnotations;
using CampusAssets.Domain.Contracts;

namespace CampusAssets.Domain.Model;

public sealed class Classroom : CatalogEntity
{
    public string Code { get; private set; } = "";
    public string Name { get; private set; } = "";
    public string Building { get; private set; } = "";
    public int Capacity { get; private set; }
    public ICollection<Resource> Resources { get; } = new List<Resource>();

    private Classroom() { }

    public Classroom(ClassroomInput input) : base(Guid.NewGuid()) => Revise(input);

    public void Revise(ClassroomInput input)
    {
        Validator.ValidateObject(input, new ValidationContext(input), validateAllProperties: true);
        Code = input.Code.Trim().ToUpperInvariant();
        Name = input.Name.Trim();
        Building = input.Building.Trim();
        Capacity = input.Capacity;
    }
}
