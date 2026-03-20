using GeoSystems.Infrastructure.Repositories.Data;
using GeoSystems.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace GeoSystems.Infrastructure.Repositories;

public class ProxyGeoSystemRepository
{
    private readonly GeoSystemDbContext _context;
    public ProxyGeoSystemRepository(GeoSystemDbContext context)
    {
        _context = context;
    }
    public async Task<ProxyGeoSystem?> GetProxyGeoSystemAsync(Guid id)
    {
        return await _context.ProxyGeoSystems
            .Where(prx => prx.Id == id)
            .Include(geo => geo.Geometry)
            .FirstOrDefaultAsync();
    }
}
