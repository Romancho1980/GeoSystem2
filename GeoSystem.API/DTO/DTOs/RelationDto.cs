namespace GeoSystems.API.DTO.DTOs
{
    public class RelationDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool Actual { get; set; }
        public DateTime? EndActualTime { get; set; }

    }
}
