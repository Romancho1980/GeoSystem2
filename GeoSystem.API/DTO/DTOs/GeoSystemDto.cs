using GeoSystems.Domain.Model;

namespace GeoSystems.API.DTO.DTOs;

public class GeoSystemDto
{

    public Guid Id { get; set; }
    /// <summary>
    /// Наименование геосистемы (географического объекта).
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// Варианты наименования геосистемы (приводятся через запятую)
    /// </summary>
    public List<string>? NameVariants { get; set; }
    /// <summary>
    /// Краткое описание геосистемы.
    /// </summary>
    public string Description { get; set; } = string.Empty;
    /// <summary>
    /// Ранг геосистемы (показывает важность геосистемы, например 1 - мировой уровень, 2 - государственный уровень и т.д.).
    /// </summary>
    public int Rank { get; set; }
    /// <summary>
    /// Список альтернативных моделей геосистемы.
    /// </summary>
    public List<AltModelEndPoint>? AltGeoSystems { get; set; }
    /// <summary>
    /// Тип геосистемы.
    /// </summary>
    public GeoSystemType Type { get; set; } = new GeoSystemType();
    /// <summary>
    /// Геометрия геосистемы.
    /// </summary>
    public Geometry? Geometry { get; set; }
    /// <summary>
    /// Аспекты геосистемы.
    /// </summary>
    public List<Aspect> Aspects { get; set; } = [];
    /// <summary>
    /// Дата создания модели геосистемы (экземпляра класса, производного от BaseGeoSystem).
    /// </summary>
    public DateTime Created { get; set; }
    /// <summary>
    /// Дата последнего обновления модели геосистемы (экземпляра класса, производного от BaseGeoSystem).
    /// </summary>
    public DateTime Updated { get; set; }

    public List<ClassifierCode> ClassifierCodes { get; set; } = [];
    public List<PreviousName>? PreviousNames { get; set; }
    public List<ProxyGeoSystemDto> ProxyGeoSystemDtos { get; set; } = [];

 // public List<FormerProxyGeoSystem> FormerProxyGeoSystems { get; set; } = [];
 // public List<FormeGeometry> FormerGeometries { get; set; } = [];

}
