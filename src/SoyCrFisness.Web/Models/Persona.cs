namespace SoyCrFisness.Web.Models
{
    /// <summary>
    /// Representa los datos básicos de una persona del gimnasio.
    /// </summary>
    public abstract class Persona
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public int Edad { get; set; }

        public string Password { get; set; } = string.Empty;

        public abstract string ObtenerRol();
    }
}