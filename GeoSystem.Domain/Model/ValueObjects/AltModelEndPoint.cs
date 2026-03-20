namespace GeoSystems.Domain.Model;
/// <summary>
/// Ссылка на альтернативную модель геосистемы или аспекта геосистемы.
/// </summary>
public class AltModelEndPoint : ICloneable
{
    public Guid Id { get; set; }
    /// <summary>
    /// Имя модели или аспекта.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Аннотация модели или аспекта.
    /// </summary>
    public string Description {  get; set; } = string.Empty;
    /// <summary>
    /// Ссылка на HTML-докуент, представляющий модель или аспект.
    /// </summary>
    public string HtmlUrl { get; set; } = string.Empty;
    /// <summary>
    /// Ссылка на базовый URL конечных точек микросервиса модели или аспекта.
    /// </summary>
    public string BaseEndPointUrl {  get; set; } = string.Empty;

    public object Clone()
    {
        return MemberwiseClone();
    }
}
