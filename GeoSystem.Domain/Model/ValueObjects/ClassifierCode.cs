namespace GeoSystems.Domain.Model;
/// <summary>
/// Код геосистеме в классификаторе (ОКАТО, ОГРН и т.п.).
/// </summary>
public class ClassifierCode : ICloneable
{
    public Guid Id { get; set; }
    /// <summary>
    /// Код в классификаторе.
    /// </summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>
    /// Название геосистемы (геообъекта) в классификаторе
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Название классификатора
    /// </summary>
    public string ClassifierName { get; set; } = string.Empty;
    /// <summary>
    /// URL классификатора
    /// </summary>
    public string ClassifierUrl { get; set; } =string.Empty;
    /// <summary>
    /// URL описания геосистемы в классификаторе
    /// </summary>
    public string ClassifierItemUrl {  get; set; } =string.Empty;
    /// <summary>
    /// Флаг, определяющий актуальность классификатора
    /// </summary>
    public bool IsActual { get; set; }
    /// <summary>
    /// Примечания
    /// </summary>
    public string Description { get; set; } = string.Empty;

    public object Clone()
    {
        return MemberwiseClone();
    }
}
