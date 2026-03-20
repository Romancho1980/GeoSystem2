namespace GeoSystems.Domain.Model;
/// <summary>
/// Информация о геосистеме в одном из форматов представления геоданных, отличных от GeoJSON.
/// </summary>
public class AltGeoContent
{
    public Guid Id { get; set; }
    /// <summary>
    /// Имя системы координат.
    /// </summary>
    public string CoordinateReferenceSystem { get; set; } = string.Empty;
    /// <summary>
    /// Имя формата геоданных.
    /// </summary>
    public string GeoFormat { get; set; } = string.Empty;
    /// <summary>
    /// Представление геосистемы в формате геоданных, имя которого указан в GeoFormat.
    /// </summary>
    public string Content { get; set; } = string.Empty;
}
