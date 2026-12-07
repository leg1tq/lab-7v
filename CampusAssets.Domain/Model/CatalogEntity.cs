namespace CampusAssets.Domain.Model;

public abstract class CatalogEntity
{
    public Guid Id { get; private set; }

    protected CatalogEntity() { }

    protected CatalogEntity(Guid id) => Id = id;
}
