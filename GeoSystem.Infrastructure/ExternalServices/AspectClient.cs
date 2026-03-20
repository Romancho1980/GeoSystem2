using GeoSystems.Domain.Model;
namespace GeoSystems.Infrastructure.ExternalServices;
/// <summary>
/// Сервис, получающий информацию об аспекте геосистемы.
/// </summary>
public class AspectClient
{
    /// <summary>
    /// Выполняет конфигурацию аспекта.
    /// </summary>
    /// <param name="aspect"></param>
    /// <returns></returns>
    public async Task<Aspect> ConfigAspect(Aspect aspect)
    {
        return new Aspect();
    }
}
