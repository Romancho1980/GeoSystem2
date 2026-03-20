using GeoSystems.Domain.Model;
using GeoSystems.Infrastructure.Repositories;
using System.Data;

namespace GeoSystems.API.Services;
/// <summary>
/// Сервис, выполнеющий создание новой геосистемы.
/// </summary>
public class CreateGeoSystemService
{
    /// <summary>
    /// Репозиторий, реализующий GRUD-операции для объектов класса GeoSystem.
    /// </summary>
    private GeoSystemRepository _geoSystemRepository = null!;
    public CreateGeoSystemService(GeoSystemRepository geoSystemRepository)
    {
        _geoSystemRepository = _geoSystemRepository ?? throw new ArgumentNullException(nameof(geoSystemRepository), "geoSystemRepository cannot be null");
    }
    /// <summary>
    /// Создает новую геосистему заданного типа по заданному шаблону.
    /// Шаблон определяет начальную конфигурацию объекта геосистемы, например, список аспектов.
    /// Если шаблон не задан, или передан вместо шаблона параметр "Default", то подбирается шаблон, по типу геосистемы.
    /// Шаблон задается в формате JSON.
    /// </summary>
    /// <param name="name">Наименование геосистемы.</param>
    /// <param name="type">Тип гоесистемы.</param>
    /// <param name="template">Шаблон, по которому конфигурируется объект геосистемы.</param>
    /// <param name="border">Граница геосистемы в формате GeoJSON.</param>
    /// <returns></returns>
    public async Task<GeoSystem> NewGeoSystem(string name, string type, string template = "", string border = "")
    {
        return new GeoSystem();
    }

    /// <summary>
    /// Возвращает шаблон для заданного типа геосистемы.
    /// Шаг 1. По типу геосистемы определяет имя шаблона начальной конфигурации.
    /// Шаг 2. Получает данный шаблон из файла.
    /// Шаг 3. Возврашает шаблон.
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    private async Task<string> GetTemplateByType(string type)
    {
        return string.Empty;
    }
}
