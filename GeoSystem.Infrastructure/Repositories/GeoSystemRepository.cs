using GeoSystems.Domain.Model;
using GeoSystems.Infrastructure.Repositories.Data;
using Microsoft.EntityFrameworkCore;

namespace GeoSystems.Infrastructure.Repositories;

public class GeoSystemRepository
{
    private readonly GeoSystemDbContext _context;
    public GeoSystemRepository(GeoSystemDbContext context)
    {
        _context = context;
    }


    // Ошибка Task<T> уже может содержать null в результате, но сам Task не может быть null

    //public async Task<GeoSystem>? GetGeoSystemAsync(Guid id)
    //{
    //    return await _context.GeoSystems
    //        .Where(gs => gs.Id == id)
    //        .Include(prx => prx.ProxyGeoSystems)
    //        .ThenInclude(prxg => prxg.Geometry)
    //        .Include(prx => prx.ProxyGeoSystems)
    //        .ThenInclude(rl => rl.Relationships)
    //        .Include(geo => geo.Geometry)
    //        .FirstOrDefaultAsync();
    //}

    public async Task<GeoSystem?> GetGeoSystemAsync(Guid id)
    {
        return await _context.GeoSystems
            .Where(gs => gs.Id == id)
            .Include(prx => prx.ProxyGeoSystems)
            .ThenInclude(prxg => prxg.Geometry)
            .Include(prx => prx.ProxyGeoSystems)
            .ThenInclude(rl => rl.Relationships)
            .Include(geo => geo.Geometry)
            .FirstOrDefaultAsync();
    }



    public async Task<ProxyGeoSystem?> GetProxyGeoSystemAsync(Guid id)
    {
        return await _context.ProxyGeoSystems
            .Where(prx => prx.Id == id)
            .Include(geo => geo.Geometry)
            .FirstOrDefaultAsync();
    }


    public async Task<GeoSystem> AddGeoSystemAsync(GeoSystem geoSystem)
    {
        await _context.GeoSystems.AddAsync(geoSystem);
        await _context.SaveChangesAsync();
        return geoSystem;
    }
}
