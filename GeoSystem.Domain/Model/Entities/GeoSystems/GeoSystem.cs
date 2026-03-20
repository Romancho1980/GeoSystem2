using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace GeoSystems.Domain.Model;

/// <summary>
/// Геосистема (географический объект).
/// Является корнем агрегата многоаспектной модели геосистемы.
/// </summary>
public class GeoSystem : BaseGeoSystem
{
    /// <summary>
    /// Коды геосистемы в географических классификаторах
    /// </summary>
    public List<ClassifierCode> ClassifierCodes { get; set; } = [];
    /// <summary>
    /// Прежние наименования геосистемы.
    /// </summary>
    public List<PreviousName>? PreviousNames { get; set; }
    /// <summary>
    /// Прокси-геосистемы. Представляют геосистемы, которые имеют какие-либо отношения с данной геосистемой.
    /// </summary>
    public List<ProxyGeoSystem> ProxyGeoSystems { get; set; } = [];
    /// <summary>
    /// Прокси-геосистемы, которые перестали быть актуальными (включая актуальность геометрии прокси-геосистем).
    /// </summary>
    public List<FormerProxyGeoSystem> FormerProxyGeoSystems { get; set; } = [];
    /// <summary>
    /// Геосистема, подсистемой которой является геосистема.
    /// </summary>
    public ProxyGeoSystem? SuperGeoSystem
    {
        get => GetGeoSystemsByType("SuperGeoSystem")?.FirstOrDefault();
    }
    /// <summary>
    /// Подсистемы геосистемы.
    /// </summary>
    [NotMapped]
    public List<ProxyGeoSystem>? SubGeoSystems
    {
        get => GetGeoSystemsByType("SubGeoSystem");
    }
    /// <summary>
    /// Геосистемы, с которыми граничит геосистема.
    /// </summary>
    [NotMapped]
    public List<ProxyGeoSystem>? NeighboringGeoSystems
    {
        get => GetGeoSystemsByType("NeighboringGeoSystem");
    }
    /// <summary>
    /// Метод, возращающий прокси-геосистем заданного типа.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public List<ProxyGeoSystem>? GetGeoSystemsByType(string type)
    {
        var geoSystems = from gs in ProxyGeoSystems
                         from relationType in gs.Relationships
                         where relationType.Code == type
                         orderby gs.Name
                         select gs;
        return geoSystems.ToList();
    }
    /// <summary>
    /// Информация о предудущей геометрии геосистемы.
    /// </summary>
    public List<FormerGeometry> FormerGeometries { get; set; } = [];


}
