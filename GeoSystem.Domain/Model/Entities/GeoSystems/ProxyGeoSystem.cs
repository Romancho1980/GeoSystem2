using GeoSystems.Domain.Model.Entities.GeoSystems;

namespace GeoSystems.Domain.Model;
/// <summary>
/// Прокси-геосистема.
/// Прокси-модель геосистемы, ассоциированной с геосистемой (моделью геосистемы).
/// Содержит информацию об ассоциированной геосистеме, необходимую для целостного представления геосистемы, с которой она ассоциирована.
/// </summary>
public class ProxyGeoSystem : BaseProxyGeoSystem
{
    /// <summary>
    /// Свойства навигации.
    /// </summary>
    public Guid GeoSystemId { get; set; }
    public GeoSystem GeoSystem { get; set; } = null!;
    /// <summary>
    /// Ссылка на геосистему, которая представлена с помощью прокси.
    /// </summary>
    public string HtmlUrl { get; set; } = string.Empty;
}
