namespace GeoSystems.Domain.Model;
/// <summary>
/// Отношение прокси-геосистемы к геосистеме.
/// </summary>
public class Relation
{
    public Guid Id { get; set; }
    /// <summary>
    /// Код, определяющий тип отношения (надсистема, подсистема, соседняя геосистема и т.п.).
    /// </summary>
    public string Code { get; set; } = string.Empty;
    /// <summary>
    /// Тип (название) отношения (надсистема, подсистема, соседняя геосистема и т.п.).
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Аннотация.
    /// </summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>
    /// Флаг актуальности отношения.
    /// </summary>
    public bool Actual { get; set; }
    /// <summary>
    /// Время завершения отношения.
    /// </summary>
    public DateTime? EndActualTime { get; set; }

    public Guid ProxyGeoSystemId { get; set; }
    public ProxyGeoSystem ProxyGeoSystem { get; set; } = null!;

}
