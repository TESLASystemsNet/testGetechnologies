using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Directorio.Api.Models;
using Directorio.Domain.Entities;
using Directorio.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Directorio.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturaRestServiceController : ControllerBase
    {
        private readonly IVentasService _ventasService;
        private readonly ILogger<FacturaRestServiceController> _logger;

        public FacturaRestServiceController(
            IVentasService ventasService,
            ILogger<FacturaRestServiceController> logger)
        {
            _ventasService = ventasService;
            _logger = logger;
        }

        [HttpGet("facturas/by-persona/{personaId:int}")]
        public async Task<ActionResult<IEnumerable<FacturaDto>>> GetFacturasByPersona(int personaId)
        {
            var facturas = await _ventasService.GetFacturasByPersonaAsync(personaId);

            return Ok(facturas.Select(f => new FacturaDto
            {
                Id = f.Id,
                Fecha = f.Fecha,
                Monto = f.Monto,
                PersonaId = f.PersonaId
            }));
        }

        [HttpPost("facturas")]
        public async Task<ActionResult<FacturaDto>> CreateFactura([FromBody] FacturaDto dto)
        {
            var factura = new Factura
            {
                Fecha = dto.Fecha,
                Monto = dto.Monto,
                PersonaId = dto.PersonaId
            };

            _logger.LogInformation("Creando factura {@Factura}", factura);

            await _ventasService.CreateFacturaAsync(factura);

            dto.Id = factura.Id;
            return Ok(dto);
        }
    }
}
