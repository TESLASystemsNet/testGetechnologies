using System.Collections.Generic;
using System.Threading.Tasks;
using Directorio.Domain.Entities;

namespace Directorio.Domain.Repositories
{
    public interface IFacturaRepository : IRepository<Factura>
    {
        Task<IEnumerable<Factura>> FindByPersonaAsync(int personaId);
    }
}