using System;

namespace Directorio.Api.Models
{
    public class FacturaDto
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }
        public int PersonaId { get; set; }
    }
}
