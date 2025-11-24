using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Directorio.Domain.Entities;
using Directorio.Domain.Repositories;
using Directorio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Directorio.Infrastructure.Repositories
{
    public class PersonaRepository : IPersonaRepository
    {
        private readonly DirectorioDbContext _context;

        public PersonaRepository(DirectorioDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Persona>> GetAllAsync()
        {
            return await _context.Personas.AsNoTracking().ToListAsync();
        }

        public async Task<Persona?> GetByIdAsync(int id)
        {
            return await _context.Personas
                .Include(p => p.Facturas)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Persona entity)
        {
            _context.Personas.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Persona entity)
        {
            _context.Personas.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var persona = await _context.Personas.FindAsync(id);
            if (persona != null)
            {
                _context.Personas.Remove(persona);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Persona>> FindByNombreAsync(string nombre)
        {
            return await _context.Personas
                .Where(p => p.Nombre.Contains(nombre))
                .ToListAsync();
        }

        public async Task<Persona?> FindByIdentificacionAsync(string identificacion)
        {
            return await _context.Personas
                .Include(p => p.Facturas)
                .FirstOrDefaultAsync(p => p.Identificacion == identificacion);
        }
    }
}