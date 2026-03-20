namespace GeoSystems.Domain.Model.Entities.GeoSystems;

public abstract class BaseProxyGeoSystem : BaseGeoSystem
{
    /// <summary>
    /// Граница прокси-геосистемы с геосистемой, с которой она ассоциирована.
    /// Сегмент топологии (тоологического отношения) между геосистемой и прокси-геосистемой.
    /// Задается с помощью полилинии, мульти-полилинии, полигона или мультиполигона в формате GeoJSON.
    /// </summary>
    public string? BorderWithGeoSystem { get; set; }
    /// <summary>
    /// Пространственный предикат.
    /// Определяет тип топологических отношений между прокси-геосистемой и геосистемой.
    /// </summary>
    public SpatialPredicateType SpatialPredicate { get; set; }
    /// <summary>
    /// Отношения к геоситеме.
    /// </summary>
    public List<Relation> Relationships { get; set; } = [];
    /// <summary>
    /// Ранг геосистемы, установленный в прокси-геосистеме.
    /// </summary>
    public int ProxyRank { get; set; }
    /// <summary>
    /// Имя аспекта, которому относится прокси-геосистема.
    /// </summary>
    public string AspectName { get; set; } = string.Empty;


}
