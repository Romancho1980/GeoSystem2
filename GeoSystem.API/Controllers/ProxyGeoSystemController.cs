using Microsoft.AspNetCore.Mvc;
using GeoSystems.API.DTO.DTOs;
using GeoSystems.API.DTO.DtoMappers;
using GeoSystems.Infrastructure.Repositories.Data;
using GeoSystems.Infrastructure.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace GeoSystems.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProxyGeoSystemController : ControllerBase
    {
        private readonly ProxyGeoSystemRepository _repository;
        public ProxyGeoSystemController(GeoSystemDbContext context)
        {
            _repository = new ProxyGeoSystemRepository(context) ?? throw new ArgumentNullException(nameof(context));
        }

        // GET api/<ProxyGeoSystemController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProxyGeoSystemDto>> GetProxy(Guid id)
        {
            var proxygeoSystem = await _repository.GetProxyGeoSystemAsync(id);
            if (proxygeoSystem != null)
            {
                var proxyGeoSystemDto = ProxyGeoSystemDtoMapper.ToDto(proxygeoSystem);
                return Ok(proxyGeoSystemDto);
            }
            else
            {
                return StatusCode(StatusCodes.Status404NotFound, $"Прокси-Геосистемы с данным id: {id} не существует!");
            }
        }
    }
}
