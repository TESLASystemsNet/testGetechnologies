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
    public class DirectorioRestServiceController : ControllerBase
    {
        private readonly IDirectorioService _directorioService;
        private readonly ILogger<DirectorioRestServiceController> _logger;

        public DirectorioRestServiceController(
            IDirectorioService directorioService,
            ILogger<DirectorioRestServiceController> logger)
        {
            _directorioService = directorioService;
            _logger = logger;
        }

        [HttpGet("personas")]
        public async Task<ActionResult<IEnumerable<PersonaDto>>> GetPersonas()
        {
            _logger.LogInformation("Obteniendo todas las personas");
            var personas = await _directorioService.GetPersonasAsync();

            return Ok(personas.Select(p => new PersonaDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                ApellidoPaterno = p.ApellidoPaterno,
                ApellidoMaterno = p.ApellidoMaterno,
                Identificacion = p.Identificacion
            }));
        }

        [HttpGet("personas/{id:int}")]
        public async Task<ActionResult<PersonaDto>> GetPersonaById(int id)
        {
            var persona = await _directorioService.GetPersonaByIdAsync(id);
            if (persona == null) return NotFound();

            return Ok(new PersonaDto
            {
                Id = persona.Id,
                Nombre = persona.Nombre,
                ApellidoPaterno = persona.ApellidoPaterno,
                ApellidoMaterno = persona.ApellidoMaterno,
                Identificacion = persona.Identificacion
            });
        }

        [HttpGet("personas/by-identificacion/{identificacion}")]
        public async Task<ActionResult<PersonaDto>> GetPersonaByIdentificacion(string identificacion)
        {
            var persona = await _directorioService.GetPersonaByIdentificacionAsync(identificacion);

            if (persona == null)
            {
                return NotFound(new
                {
                    mensaje = $"Registro no encontrado para la identificación '{identificacion}'."
                });
            }

            return Ok(new PersonaDto
            {
                Id = persona.Id,
                Nombre = persona.Nombre,
                ApellidoPaterno = persona.ApellidoPaterno,
                ApellidoMaterno = persona.ApellidoMaterno,
                Identificacion = persona.Identificacion
            });
        }

        [HttpPost("personas")]
        public async Task<ActionResult<PersonaDto>> CreatePersona([FromBody] PersonaDto dto)
        {
            // Validaciones de campos obligatorios
            if (string.IsNullOrWhiteSpace(dto.Nombre) ||
                string.IsNullOrWhiteSpace(dto.ApellidoPaterno) ||
                string.IsNullOrWhiteSpace(dto.Identificacion))
            {
                return BadRequest("Nombre, ApellidoPaterno e Identificacion son obligatorios.");
            }

            var persona = new Persona
            {
                Nombre = dto.Nombre,
                ApellidoPaterno = dto.ApellidoPaterno,
                ApellidoMaterno = dto.ApellidoMaterno,
                Identificacion = dto.Identificacion
            };

            _logger.LogInformation("Creando persona {@Persona}", persona);

            await _directorioService.CreatePersonaAsync(persona);

            dto.Id = persona.Id;
            return CreatedAtAction(
                nameof(GetPersonaById),
                new { id = persona.Id },
                new { mensaje = "Registro exitoso." }
            );
        }

       [HttpDelete("personas/by-identificacion/{identificacion}")]
        public async Task<IActionResult> DeletePersonaPorIdentificacion(string identificacion)
        {
            _logger.LogInformation("Solicitan eliminar persona con Identificación {Identificacion}", identificacion);
            var persona = await _directorioService.GetPersonaByIdentificacionAsync(identificacion);

            if (persona == null)
            {
                return NotFound(new
                {
                    mensaje = $"La persona con identificación '{identificacion}' no existe."
                });
            }

            var eliminada = await _directorioService.DeletePersonaAsync(persona.Id);

            if (!eliminada)
            {
                return StatusCode(500, new
                {
                    mensaje = $"No se pudo eliminar la persona con identificación '{identificacion}'."
                });
            }

            return Ok(new
            {
                mensaje = $"Persona con identificación '{identificacion}' eliminada correctamente."
            });
        }

    }
}