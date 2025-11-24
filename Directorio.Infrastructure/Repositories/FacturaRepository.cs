using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Directorio.Domain.Entities;
using Directorio.Domain.Repositories;
using Directorio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Directorio.Infrastructure.Repositories
{
    public class FacturaRepository : IFacturaRepository
    {
        private readonly DirectorioDbContext _context;

        public FacturaRepository(DirectorioDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Factura>> GetAllAsync()
        {
            return await _context.Facturas
                .Include(f => f.Persona)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Factura?> GetByIdAsync(int id)
        {
            return await _context.Facturas
                .Include(f => f.Persona)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task AddAsync(Factura entity)
        {
            _context.Facturas.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Factura entity)
        {
            _context.Facturas.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var factura = await _context.Facturas.FindAsync(id);
            if (factura != null)
            {
                _context.Facturas.Remove(factura);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Factura>> FindByPersonaAsync(int personaId)
        {
            return await _context.Facturas
                .Where(f => f.PersonaId == personaId)
                .ToListAsync();
        }
    }
}