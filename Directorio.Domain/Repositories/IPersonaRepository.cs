using System.Collections.Generic;
using System.Threading.Tasks;
using Directorio.Domain.Entities;

namespace Directorio.Domain.Repositories
{
    public interface IPersonaRepository : IRepository<Persona>
    {
        Task<IEnumerable<Persona>> FindByNombreAsync(string nombre);
        Task<Persona?> FindByIdentificacionAsync(string identificacion);
    }
}