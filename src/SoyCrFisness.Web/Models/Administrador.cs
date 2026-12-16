namespace SoyCrFisness.Web.Models
{
    /// <summary>
    /// Representa al administrador del gimnasio.
    /// </summary>
    public class Administrador : Persona
    {
        public override string ObtenerRol()
        {
            return "Administrador";
        }
    }
}