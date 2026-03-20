namespace GeoSystems.Domain.Model;
/// <summary>
/// Критерий фильтрации подсистем.
/// </summary>
public class ProxyGeoSystemFilterCriterion
{
    public Guid Id { get; set; }
    /// <summary>
    /// Имя секции, в которой размещена прокси-геосистема.
    /// </summary>
    public string SectionName { get; set; } = string.Empty;
}
