using System.ComponentModel.DataAnnotations;
using CampusAssets.Domain.Model;

namespace CampusAssets.Domain.Contracts;

public sealed class ClassroomInput
{
    [Display(Name = "Шифр аудитории")]
    [Required, StringLength(24), RegularExpression(@"\s*[A-Za-z0-9][A-Za-z0-9-]*\s*", ErrorMessage = "Используйте латинские буквы, цифры и дефис.")]
    public string Code { get; set; } = "";

    [Display(Name = "Назначение или название")]
    [Required, StringLength(120)]
    public string Name { get; set; } = "";

    [Display(Name = "Корпус")]
    [Required, StringLength(80)]
    public string Building { get; set; } = "";

    [Display(Name = "Количество мест")]
    [Range(1, 2000, ErrorMessage = "Вместимость должна быть от 1 до 2000 мест.")]
    public int Capacity { get; set; } = 1;

}

public sealed record ClassroomView(
    Guid Id,
    string Code,
    string Name,
    string Building,
    int Capacity)
{
    public ClassroomInput ToInput() => new()
    {
        Code = Code,
        Name = Name,
        Building = Building,
        Capacity = Capacity
    };
}
