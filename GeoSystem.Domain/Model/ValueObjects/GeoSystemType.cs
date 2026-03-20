namespace GeoSystems.Domain.Model;
/// <summary>
/// Тип геосистемы.
/// </summary>
public class GeoSystemType : ICloneable
{
   
    /// <summary>
    /// Наименование типа геосистемы (географического объекта).
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Комментарии к типу геосистемы
    /// </summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>
    /// Код в системе GeoNames Feature Codes
    /// </summary>
    public string GeoNamesFeatureCode {  get; set; } = string.Empty;

    public object Clone()
    {
        return MemberwiseClone();
    }
}
