namespace GeoSystems.Domain.Model;

/// <summary>
/// Прежние названия геосистемы.
/// </summary>
public class PreviousName : ICloneable
{
    public Guid Id { get; set; }
    /// <summary>
    /// Прежнее наименование геосистемы.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Аннотация.
    /// </summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>
    /// Дата, с которого было дано наименование.
    /// </summary>
    public DateOnly? Start {  get; set; }
    /// <summary>
    /// Дата переименования (упразднения данного наименования).
    /// </summary>
    public DateOnly? End { get; set; }

    public object Clone()
    {
        return MemberwiseClone();
    }
    public PreviousName? ToClone()
    {
        return this.Clone() as PreviousName;
    }
}
