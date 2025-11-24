namespace Directorio.Domain.Entities
{
    public class Persona
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string ApellidoPaterno { get; set; } = string.Empty;

        // Campo opcional, único que NO es obligatorio
        public string? ApellidoMaterno { get; set; }

        public string Identificacion { get; set; } = string.Empty;

        public ICollection<Factura> Facturas { get; set; } = new List<Factura>();
    }
}