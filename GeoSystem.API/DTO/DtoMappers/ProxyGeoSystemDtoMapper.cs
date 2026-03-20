using GeoSystems.Domain.Model;
using GeoSystems.API.DTO.DTOs;

namespace GeoSystems.API.DTO.DtoMappers
{
    public static class ProxyGeoSystemDtoMapper
    {
        public static ProxyGeoSystemDto ToDto(ProxyGeoSystem proxyGeoSystems)
        {
            ProxyGeoSystemDto proxyGeoSystemDto = new ProxyGeoSystemDto();
            proxyGeoSystemDto.Id = proxyGeoSystems.Id;
            proxyGeoSystemDto.Name = proxyGeoSystems.Name;
            proxyGeoSystemDto.NameVariants = proxyGeoSystems.NameVariants;
            proxyGeoSystemDto.Description = proxyGeoSystems.Description;
            proxyGeoSystemDto.Rank = proxyGeoSystems.Rank;
            proxyGeoSystemDto.Type = proxyGeoSystems.Type;
            proxyGeoSystemDto.Geometry = proxyGeoSystems.Geometry;
            proxyGeoSystemDto.Created = proxyGeoSystems.Created;
            proxyGeoSystemDto.Updated = proxyGeoSystems.Updated;
            proxyGeoSystemDto.Geometry = proxyGeoSystems.Geometry;

            proxyGeoSystemDto.BorderWithGeoSystem = proxyGeoSystems.BorderWithGeoSystem;
            proxyGeoSystemDto.SpatialPredicate = proxyGeoSystems.SpatialPredicate;
            foreach (var relationship in proxyGeoSystems.Relationships)
            {
                var relationDto = RelationDtoMapper.ToDto(relationship);
                proxyGeoSystemDto.Relationships.Add(relationDto);
            }
            proxyGeoSystemDto.ProxyRank = proxyGeoSystems.ProxyRank;
            proxyGeoSystemDto.AspectName = proxyGeoSystems.AspectName;

            return proxyGeoSystemDto;

            
        }

        public static ProxyGeoSystem ToEntity(ProxyGeoSystemDto proxyGeoSystemDto)
        {
            ProxyGeoSystem proxyGeoSystem = new ProxyGeoSystem();
           
            proxyGeoSystem.Id = proxyGeoSystemDto.Id;
            proxyGeoSystem.Name = proxyGeoSystemDto.Name;
            proxyGeoSystem.NameVariants = proxyGeoSystemDto.NameVariants;
            proxyGeoSystem.Description = proxyGeoSystemDto.Description;
            proxyGeoSystem.Rank = proxyGeoSystemDto.Rank;
            proxyGeoSystem.Type = proxyGeoSystemDto.Type;
            proxyGeoSystem.Geometry = proxyGeoSystemDto.Geometry;
            proxyGeoSystem.Created = proxyGeoSystemDto.Created;
            proxyGeoSystem.Updated = proxyGeoSystemDto.Updated;
            proxyGeoSystem.Geometry = proxyGeoSystemDto.Geometry;

            proxyGeoSystem.BorderWithGeoSystem = proxyGeoSystemDto.BorderWithGeoSystem;
            proxyGeoSystem.SpatialPredicate = proxyGeoSystemDto.SpatialPredicate;            

            foreach (var relationshipDto in proxyGeoSystemDto.Relationships)
            {
                var relationship = RelationDtoMapper.ToEntity(relationshipDto);
                proxyGeoSystem.Relationships.Add(relationship);
            }

            proxyGeoSystem.ProxyRank = proxyGeoSystemDto.ProxyRank;
            proxyGeoSystem.AspectName = proxyGeoSystemDto.AspectName;

            return proxyGeoSystem;
        }
    }
}
