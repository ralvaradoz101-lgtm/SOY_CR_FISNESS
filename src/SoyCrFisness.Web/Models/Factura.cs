namespace SoyCrFisness.Web.Models
{
    /// <summary>
    /// Representa una factura mensual del gimnasio.
    /// </summary>
    public class Factura
    {
        public string Id { get; set; } = "";
        public string UsuarioId { get; set; } = "";
        public decimal Monto { get; set; } = 20000;
        public DateTime FechaEmision { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public bool Pagada { get; set; }
    }
}