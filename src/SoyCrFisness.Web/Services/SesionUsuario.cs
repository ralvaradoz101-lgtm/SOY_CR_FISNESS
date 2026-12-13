
namespace SoyCrFisness.Web.Services
{
    public class SesionUsuario
    {
        public string Rol { get; set; } = "";

        public string UsuarioId { get; set; } = "";

        public bool EsAdministrador()
        {
            return Rol == "Administrador";
        }
    }
}
