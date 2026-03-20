using GeoSystems.API.DTO.DTOs;
using Microsoft.EntityFrameworkCore;
using GeoSystems.Domain.Model;
using GeoSystems.Infrastructure.Repositories.Data;
using GeoSystems.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace GeoSystems.API.Services;

public class PartialUpdateGeometryService
{
    private readonly GeoSystemDbContext _context;
    public PartialUpdateGeometryService(GeoSystemDbContext contex)
    {
        _context = contex;
    }
    /// <summary>
    /// Реализует обновление геометрии (границы) геосистемы.
    /// </summary>
    /// <param name="geoSystemDto">DTO геосистемы. Заполняются тольок необходимые параметры.</param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public async Task PartialUpdateGeometry(GeoSystemDto geoSystemDto)
    {
        if(geoSystemDto is null) throw new ArgumentNullException(nameof(geoSystemDto));
        GeoSystemRepository reposytory = new(_context);
        if (reposytory is not null)
        {
            var geoSystem = await reposytory.GetGeoSystemAsync(geoSystemDto.Id);
            if (geoSystem is not null && geoSystemDto is not null && geoSystem.Geometry is not null)
            {
                if (geoSystemDto?.Geometry?.Border != null)
                {
                    geoSystem.Geometry.Border = geoSystemDto.Geometry.Border;
                    geoSystem.Updated = DateTime.Now;
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
    public async Task PartialUpdateGeometry(ProxyGeoSystemDto proxyGeoSystemDto)
    {

    }

}
