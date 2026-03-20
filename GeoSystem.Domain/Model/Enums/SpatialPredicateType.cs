namespace GeoSystems.Domain.Model;
/// <summary>
/// Пространственный предикат.
/// Определяет тип топологических отношений между прокси-геосистемой и геосистемой.
/// </summary>
public enum SpatialPredicateType
{
    Touches,
    Contains,
    Covers,
    Disjoint,
    Equals,
    Intersects,
    Overlaps,
    Crosses
}
