namespace GeoSystems.Domain.Model;
/// <summary>
/// Аспект геосистемы.
/// Не является абстрактным классом, но допускает расширения.
/// </summary>
public class Aspect
{
    public Guid Id { get; set; }
    /// <summary>
    /// Имя аспекта.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Примечания.
    /// </summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>
    /// URL конечной точки, предоставляющей информацию об аспекте в виде HTML-документа.
    /// </summary>
    public string HtmlDocUrl { get; set; } = string.Empty;
    /// <summary>
    /// URL базового адреса конечной точки аспекта.
    /// Используя данный URL осуществляется доступ к API микросервиса аспекта.
    /// </summary>
    public string EndPointBaseUrl { get; set; } = string.Empty;
    /// <summary>
    /// Прокси-геосистемы, отражающие данный аспект.
    /// </summary>
    public List<ProxyGeoSystem> ProxyGeoSystems { get; set; } = null!;
    /// <summary>
    /// Критерии фильтрации прокси-геосистем, относящиеся к данному аспекту.
    /// </summary>
    public List<ProxyGeoSystemFilterCriterion> ProxyGeoSystemFilterCriteria { get; set; } = null!;

    public Guid BaseGeoSystemId { get; set; }
    public BaseGeoSystem BaseGeoSystem { get; set; } = null!;
}
