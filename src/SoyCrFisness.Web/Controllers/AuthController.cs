
using SoyCrFisness.Web.Models;
using SoyCrFisness.Repositories;

namespace SoyCrFisness.Web.Controllers
{
    /// <summary>
    /// Controla el inicio de sesión y el registro de usuarios.
    /// </summary>
    public class AuthController
    {
        private readonly IRepository<Usuario> _repoUsuarios;
        private readonly IRepository<Entrenador> _repoEntrenadores;

        /// <summary>
        /// Inicializa los repositorios de usuarios y entrenadores.
        /// </summary>
        public AuthController(
            IRepository<Usuario> repoUsuarios,
            IRepository<Entrenador> repoEntrenadores)
        {
            _repoUsuarios = repoUsuarios;
            _repoEntrenadores = repoEntrenadores;
        }

        /// <summary>
        /// Valida el usuario y su contraseña.
        /// </summary>
        public Usuario? IniciarSesionUsuario(
            string identificador, string password)
        {
            string limpio = identificador.Trim();

            return _repoUsuarios.ObtenerTodos()
                .Find(u =>
                    (u.NombreUsuario.Equals(
                        limpio, StringComparison.OrdinalIgnoreCase)
                    || u.Id.Equals(
                        limpio, StringComparison.OrdinalIgnoreCase))
                    && u.Password == password
                    && u.Activo);
        }

        /// <summary>
        /// Valida el entrenador y su contraseña.
        /// </summary>
        public Entrenador? IniciarSesionEntrenador(
            string identificador, string password)
        {
            string limpio = identificador.Trim();

            return _repoEntrenadores.ObtenerTodos()
                .Find(e =>
                    (e.Id.Equals(
                        limpio, StringComparison.OrdinalIgnoreCase)
                    || e.Correo.Equals(
                        limpio, StringComparison.OrdinalIgnoreCase))
                    && e.Password == password);
        }

        /// <summary>
        /// Valida el acceso del administrador.
        /// </summary>
        public bool IniciarSesionAdministrador(
            string identificador, string password)
        {
            return ValidarAdministrador(identificador, password);
        }

        /// <summary>
        /// Comprueba las credenciales administrativas.
        /// </summary>
        private static bool ValidarAdministrador(
            string identificador, string password)
        {
            return identificador == "admin"
                && password == "Admin2026!";
        }

        /// <summary>
        /// Registra un usuario si su nombre de usuario no existe.
        /// </summary>
        public bool RegistrarUsuario(Usuario nuevoUsuario)
        {
            var usuarios = _repoUsuarios.ObtenerTodos();

            bool existe = usuarios.Exists(u =>
                u.NombreUsuario.Equals(
                    nuevoUsuario.NombreUsuario,
                    StringComparison.OrdinalIgnoreCase));

            if (existe)
            {
                return false;
            }

            nuevoUsuario.Id = $"USR-{usuarios.Count + 1:00}";

            usuarios.Add(nuevoUsuario);
            _repoUsuarios.GuardarTodos(usuarios);

            return true;
        }

        /// <summary>
        /// Restablece la contraseña de un usuario.
        /// </summary>
        public bool RestablecerPassword(
            string usuarioId, string nuevaPassword)
        {
            var usuarios = _repoUsuarios.ObtenerTodos();

            var usuario = usuarios.Find(u => u.Id == usuarioId);

            if (usuario == null ||
                string.IsNullOrWhiteSpace(nuevaPassword))
            {
                return false;
            }

            usuario.Password = nuevaPassword;
            _repoUsuarios.GuardarTodos(usuarios);

            return true;
        }

        /// <summary>
        /// Obtiene todos los usuarios registrados.
        /// </summary>
        public List<Usuario> ObtenerTodosLosUsuarios()
        {
            return _repoUsuarios.ObtenerTodos();
        }
    }
}
