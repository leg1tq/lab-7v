using System.ComponentModel.DataAnnotations;
using CampusAssets.Domain.Model;

namespace CampusAssets.Domain.Contracts;

public sealed class ResourceInput : IValidatableObject
{
    [Display(Name = "Инвентарный код")]
    [Required, StringLength(24), RegularExpression(@"\s*[A-Za-z0-9][A-Za-z0-9-]*\s*", ErrorMessage = "Используйте латинские буквы, цифры и дефис.")]
    public string InventoryCode { get; set; } = "";

    [Display(Name = "Наименование")]
    [Required, StringLength(140)]
    public string Name { get; set; } = "";

    [Display(Name = "Категория")]
    [EnumDataType(typeof(ResourceCategory), ErrorMessage = "Выберите значение из списка.")]
    public ResourceCategory Category { get; set; } = ResourceCategory.Equipment;

    [Display(Name = "Количество единиц или лицензий")]
    [Range(1, 100000, ErrorMessage = "Количество должно быть от 1 до 100 000.")]
    public int Quantity { get; set; } = 1;

    [Display(Name = "Состояние")]
    [EnumDataType(typeof(ResourceState), ErrorMessage = "Выберите значение из списка.")]
    public ResourceState State { get; set; } = ResourceState.Available;

    [Display(Name = "Лицензия действует до")]
    public DateOnly? LicenseUntil { get; set; }

    [Display(Name = "Примечание")]
    [StringLength(240)]
    public string Notes { get; set; } = "";

    [Display(Name = "Аудитория")]
    public Guid ClassroomId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ClassroomId == Guid.Empty)
            yield return new ValidationResult("Выберите аудиторию.", [nameof(ClassroomId)]);
        if (LicenseUntil.HasValue && Category != ResourceCategory.Software)
            yield return new ValidationResult("Срок лицензии указывается для программного обеспечения.", [nameof(LicenseUntil)]);
    }
}

public sealed record ResourceView(
    Guid Id,
    string InventoryCode,
    string Name,
    ResourceCategory Category,
    int Quantity,
    ResourceState State,
    DateOnly? LicenseUntil,
    string Notes,
    Guid ClassroomId,
    string ClassroomCode)
{
    public ResourceInput ToInput() => new()
    {
        InventoryCode = InventoryCode,
        Name = Name,
        Category = Category,
        Quantity = Quantity,
        State = State,
        LicenseUntil = LicenseUntil,
        Notes = Notes,
        ClassroomId = ClassroomId
    };
}
