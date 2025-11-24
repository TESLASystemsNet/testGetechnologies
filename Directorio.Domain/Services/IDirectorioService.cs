using System.Collections.Generic;
using System.Threading.Tasks;
using Directorio.Domain.Entities;

namespace Directorio.Domain.Services
{
    public interface IDirectorioService
    {
        Task<IEnumerable<Persona>> GetPersonasAsync();
        Task<Persona?> GetPersonaByIdAsync(int id);
        Task<Persona?> GetPersonaByIdentificacionAsync(string identificacion);
        Task<Persona> CreatePersonaAsync(Persona persona);
        Task UpdatePersonaAsync(Persona persona);
        Task<bool> DeletePersonaAsync(int id);
    }
}