using System.ComponentModel.DataAnnotations;
using CampusAssets.Domain.Contracts;

namespace CampusAssets.Domain.Model;

public sealed class Resource : CatalogEntity
{
    public string InventoryCode { get; private set; } = "";
    public string Name { get; private set; } = "";
    public ResourceCategory Category { get; private set; }
    public int Quantity { get; private set; }
    public ResourceState State { get; private set; }
    public DateOnly? LicenseUntil { get; private set; }
    public string Notes { get; private set; } = "";
    public Guid ClassroomId { get; private set; }
    public Classroom Classroom { get; private set; } = null!;

    private Resource() { }

    public Resource(ResourceInput input) : base(Guid.NewGuid()) => Revise(input);

    public void Revise(ResourceInput input)
    {
        Validator.ValidateObject(input, new ValidationContext(input), validateAllProperties: true);
        InventoryCode = input.InventoryCode.Trim().ToUpperInvariant();
        Name = input.Name.Trim();
        Category = input.Category;
        Quantity = input.Quantity;
        State = input.State;
        LicenseUntil = input.LicenseUntil;
        Notes = input.Notes?.Trim() ?? "";
        ClassroomId = input.ClassroomId;
    }
}
