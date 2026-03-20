using GeoSystems.Domain.Model.Entities.GeoSystems;

namespace GeoSystems.Domain.Model;

/// <summary>
/// Прокси-геосистема или геометрия прокси-геосистемы, которая перестала быть актуальной.
/// Примеры:
/// 1. Произошло изменение границ геосистеемы, представленной прокси, следовательно, изменилась и граница с геоситсемой.
/// 2. Геосистема, представленная прокси, была поглащена другой геосистемой.
/// 3. Изменились геометрия самой геосистемы, следовательно изменились границы и с прокси-геосистемами.
/// </summary>
public class FormerProxyGeoSystem : BaseProxyGeoSystem
{
    /// <summary>
    /// Дата, после которой геосистема (или ее геометрия) перестала быть актуальной.
    /// </summary>
    public DateOnly ExpiryDate { get; set; }

    public Guid GeoSystemId { get; set; }
    public GeoSystem GeoSystem { get; set; } = null!;

    
}
