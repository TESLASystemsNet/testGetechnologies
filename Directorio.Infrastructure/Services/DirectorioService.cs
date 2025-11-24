using System.Collections.Generic;
using System.Threading.Tasks;
using Directorio.Domain.Entities;
using Directorio.Domain.Repositories;
using Directorio.Domain.Services;

namespace Directorio.Infrastructure.Services
{
    public class DirectorioService : IDirectorioService
    {
        private readonly IPersonaRepository _personaRepository;

        public DirectorioService(IPersonaRepository personaRepository)
        {
            _personaRepository = personaRepository;
        }

        public Task<IEnumerable<Persona>> GetPersonasAsync()
            => _personaRepository.GetAllAsync();

        public Task<Persona?> GetPersonaByIdAsync(int id)
            => _personaRepository.GetByIdAsync(id);

        public Task<Persona?> GetPersonaByIdentificacionAsync(string identificacion)
            => _personaRepository.FindByIdentificacionAsync(identificacion);

        public async Task<Persona> CreatePersonaAsync(Persona persona)
        {
            await _personaRepository.AddAsync(persona);
            return persona;
        }

        public Task UpdatePersonaAsync(Persona persona)
            => _personaRepository.UpdateAsync(persona);

        public async Task<bool> DeletePersonaAsync(int id)
        {
            var persona = await _personaRepository.GetByIdAsync(id);

            if (persona == null)
            {
                return false;
            }

            await _personaRepository.DeleteAsync(id);
            return true;
        }

    }
}
