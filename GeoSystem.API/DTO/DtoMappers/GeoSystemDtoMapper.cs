using GeoSystems.Domain.Model;
using GeoSystems.API.DTO.DTOs;

namespace GeoSystems.API.DTO.DtoMappers;

/// <summary>
/// Выполняет преобразование GeoSystem в GeoSystemDto и наоборот.
/// </summary>
public static class GeoSystemDtoMapper
{
    /// <summary>
    /// Выполняет преобразование GeoSystem в GeoSystemDto.
    /// </summary>
    /// <param name="geoSystems"></param>
    /// <returns></returns>
    public static GeoSystemDto ToDto(GeoSystem geoSystem)
    {
        GeoSystemDto geoSystemDto = new GeoSystemDto();
        geoSystemDto.Id = geoSystem.Id;
        geoSystemDto.Name = geoSystem.Name;
        geoSystemDto.NameVariants = geoSystem.NameVariants;
        geoSystemDto.Description = geoSystem.Description;
        geoSystemDto.Rank = geoSystem.Rank;
        geoSystemDto.Type = geoSystem.Type;
        geoSystemDto.Created = geoSystem.Created;
        geoSystemDto.Updated = geoSystem.Updated;
        geoSystemDto.Geometry = geoSystem.Geometry;

        foreach (var proxyGeoSystem in geoSystem.ProxyGeoSystems)
        {
            geoSystemDto.ProxyGeoSystemDtos.Add(ProxyGeoSystemDtoMapper.ToDto(proxyGeoSystem));
        }

        foreach (var classifierCode in geoSystem.ClassifierCodes)
        {
            geoSystemDto.ClassifierCodes.Add((ClassifierCode)classifierCode.Clone());
        }

        if (geoSystem.PreviousNames != null)
        { 
            foreach (var previousName in geoSystem.PreviousNames)
            {
                geoSystemDto.PreviousNames?.Add(previousName.ToClone());
            }
        }
        

        return geoSystemDto;
    }
    
    /// <summary>
    /// Выполняет преобразование GeoSystemDto в GeoSystem.
    /// </summary>
    /// <param name="geoSystemDto"></param>
    /// <returns></returns>
    public static GeoSystem ToEntity(GeoSystemDto geoSystemDto)
    {
        GeoSystem geoSystem = new GeoSystem();
        geoSystem.Id = geoSystemDto.Id;
        geoSystem.Name = geoSystemDto.Name;
        geoSystem.NameVariants = geoSystemDto.NameVariants;
        geoSystem.Description = geoSystemDto.Description;
        geoSystem.Rank = geoSystemDto.Rank;
        geoSystem.Type = geoSystemDto.Type;
        geoSystem.Created = geoSystemDto.Created;
        geoSystem.Updated = geoSystemDto.Updated;
        geoSystem.Geometry = geoSystemDto.Geometry;

        foreach (var proxyGeoSystemDto in geoSystemDto.ProxyGeoSystemDtos)
        {
            geoSystem.ProxyGeoSystems.Add(ProxyGeoSystemDtoMapper.ToEntity(proxyGeoSystemDto));
        }

        foreach (var classifierCode in geoSystemDto.ClassifierCodes)
        {
            geoSystem.ClassifierCodes.Add((ClassifierCode)classifierCode.Clone());
        }

        if (geoSystemDto.PreviousNames != null)
        {
            foreach (var previousName in geoSystemDto.PreviousNames)
            {
                geoSystem.PreviousNames?.Add((PreviousName)previousName.Clone());
            }
        }

        return geoSystem;
    }
}
