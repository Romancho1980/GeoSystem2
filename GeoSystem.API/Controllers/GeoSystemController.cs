using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860
using GeoSystems.Domain.Model;
using GeoSystems.API.DTO.DTOs;
using GeoSystems.API.DTO.DtoMappers;
using GeoSystems.Infrastructure.Repositories.Data;
using GeoSystems.Infrastructure.Repositories;

namespace GeoSystems.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeoSystemController : ControllerBase
    {
        private readonly GeoSystemRepository _repository;
        public GeoSystemController(GeoSystemDbContext context)
        {
            //_dbContext = context;
            _repository = new GeoSystemRepository(context);
        }

        

        // GET api/<GeoSystemController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GeoSystemDto>> Get(Guid id)
        {
           
            var geoSystem = await _repository.GetGeoSystemAsync(id);
            if (geoSystem != null)
            {
                var geoSystemDto = GeoSystemDtoMapper.ToDto(geoSystem);
                return Ok(geoSystemDto);
            }
            else { return StatusCode(StatusCodes.Status404NotFound, $"Геосистемы по данному id: {id}, не существует!"); }
            
        }

        [HttpGet("ProxyGeoSystem/{id}")]
        public async Task<ActionResult<ProxyGeoSystemDto>> GetProxy(Guid id)
        {
            var proxygeoSystem = await _repository.GetProxyGeoSystemAsync(id);
            if (proxygeoSystem != null)
            {
                var proxygeoSystemDto = ProxyGeoSystemDtoMapper.ToDto(proxygeoSystem);
                return Ok(proxygeoSystemDto);
            }
            else 
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Прокси-Геосистемы по данному id: {id}, не существует!");
            }
        }

     

    }
}
