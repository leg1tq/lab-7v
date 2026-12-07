using CampusAssets.Domain.Model;

namespace CampusAssets.Front;

public static class CatalogLabels
{
    public static string Text(this ResourceCategory value) => value switch
    {
        ResourceCategory.Equipment => "Оборудование",
        ResourceCategory.Software => "Программное обеспечение",
        ResourceCategory.Furniture => "Мебель",
        _ => "Не указан"
    };

    public static string Text(this ResourceState value) => value switch
    {
        ResourceState.Available => "Доступен",
        ResourceState.Maintenance => "На обслуживании",
        ResourceState.Retired => "Списан",
        _ => "Не указан"
    };
}
