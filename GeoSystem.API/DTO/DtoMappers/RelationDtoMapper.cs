using GeoSystems.Domain.Model;
using GeoSystems.API.DTO.DTOs;

namespace GeoSystems.API.DTO.DtoMappers;
public static class RelationDtoMapper
{
    public static RelationDto ToDto(Relation relation)
    {
        RelationDto relationDto = new ();

        relationDto.Id = relation.Id;
        relationDto.Code = relation.Code;
        relationDto.Name = relation.Name;
        relationDto.Description = relation.Description;
        relationDto.Actual = relation.Actual;
        relationDto.EndActualTime = relation.EndActualTime;

        return relationDto;
    }

    public static Relation ToEntity(RelationDto relationDto)
    {
        Relation entity = new Relation();

        entity.Id = relationDto.Id;
        entity.Code = relationDto.Code;
        entity.Name = relationDto.Name;
        entity.Description = relationDto.Description;
        entity.Actual = relationDto.Actual;
        entity.EndActualTime = entity.EndActualTime;

        return entity;
    }
}
