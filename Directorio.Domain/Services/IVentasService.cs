using System.Collections.Generic;
using System.Threading.Tasks;
using Directorio.Domain.Entities;

namespace Directorio.Domain.Services
{
    public interface IVentasService
    {
        Task<IEnumerable<Factura>> GetFacturasByPersonaAsync(int personaId);
        Task<Factura> CreateFacturaAsync(Factura factura);
    }
}