using System;

namespace Directorio.Domain.Entities
{
    public class Factura
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public decimal Monto { get; set; }

        public int PersonaId { get; set; }

        public Persona? Persona { get; set; }
    }
}