using System.Collections.Generic;
using System.Threading.Tasks;
using Directorio.Domain.Entities;
using Directorio.Domain.Repositories;
using Directorio.Domain.Services;

namespace Directorio.Infrastructure.Services
{
    public class VentasService : IVentasService
    {
        private readonly IFacturaRepository _facturaRepository;

        public VentasService(IFacturaRepository facturaRepository)
        {
            _facturaRepository = facturaRepository;
        }

        public Task<IEnumerable<Factura>> GetFacturasByPersonaAsync(int personaId)
            => _facturaRepository.FindByPersonaAsync(personaId);

        public async Task<Factura> CreateFacturaAsync(Factura factura)
        {
            await _facturaRepository.AddAsync(factura);
            return factura;
        }
    }
}
