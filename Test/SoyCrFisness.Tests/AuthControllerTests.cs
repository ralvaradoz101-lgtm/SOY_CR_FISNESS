
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoyCrFisness.Web.Controllers;
using SoyCrFisness.Web.Models;
using SoyCrFisness.Repositories;

namespace SoyCrFisness.Tests
{
    [TestClass]
    public class AuthControllerTests
    {
        private string carpetaPruebas = "";
        private AuthController auth = null!;
        private JsonRepository<Usuario> repoUsuarios = null!;
        private JsonRepository<Entrenador> repoEntrenadores = null!;

        [TestInitialize]
        public void PrepararPrueba()
        {
            // Crear una carpeta temporal para cada prueba.
            carpetaPruebas = Path.Combine(
                Path.GetTempPath(),
                "SoyCrFisnessAuthTests",
                Guid.NewGuid().ToString());

            Directory.CreateDirectory(carpetaPruebas);

            repoUsuarios = new JsonRepository<Usuario>(
                Path.Combine(carpetaPruebas, "usuarios.json"));

            repoEntrenadores = new JsonRepository<Entrenador>(
                Path.Combine(carpetaPruebas, "entrenadores.json"));

            auth = new AuthController(repoUsuarios, repoEntrenadores);
        }

        [TestMethod]
        public void IniciarSesionUsuarioCorrectoTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario
                {
                    Id = "USR-01",
                    NombreUsuario = "alex",
                    Password = "123456",
                    Activo = true
                }
            });

            var resultado = auth.IniciarSesionUsuario("alex", "123456");

            Assert.IsNotNull(resultado);
            Assert.AreEqual("USR-01", resultado.Id);
        }

        [TestMethod]
        public void IniciarSesionUsuarioPorIdTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario
                {
                    Id = "USR-01",
                    NombreUsuario = "alex",
                    Password = "123456",
                    Activo = true
                }
            });

            var resultado = auth.IniciarSesionUsuario(" usr-01 ", "123456");

            Assert.IsNotNull(resultado);
        }

        [TestMethod]
        public void IniciarSesionPasswordIncorrectaTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario
                {
                    Id = "USR-01",
                    NombreUsuario = "alex",
                    Password = "123456",
                    Activo = true
                }
            });

            var resultado = auth.IniciarSesionUsuario("alex", "incorrecta");

            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void IniciarSesionUsuarioInactivoTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario
                {
                    Id = "USR-01",
                    NombreUsuario = "alex",
                    Password = "123456",
                    Activo = false
                }
            });

            var resultado = auth.IniciarSesionUsuario("alex", "123456");

            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void IniciarSesionEntrenadorCorrectoTest()
        {
            repoEntrenadores.GuardarTodos(new List<Entrenador>
            {
                new Entrenador
                {
                    Id = "ENT-01",
                    Correo = "entrenador@correo.com",
                    Password = "123456"
                }
            });

            var resultado = auth.IniciarSesionEntrenador(
                "ENT-01", "123456");

            Assert.IsNotNull(resultado);
        }

        [TestMethod]
        public void IniciarSesionEntrenadorPorCorreoTest()
        {
            repoEntrenadores.GuardarTodos(new List<Entrenador>
            {
                new Entrenador
                {
                    Id = "ENT-01",
                    Correo = "entrenador@correo.com",
                    Password = "123456"
                }
            });

            var resultado = auth.IniciarSesionEntrenador(
                "ENTRENADOR@CORREO.COM", "123456");

            Assert.IsNotNull(resultado);
        }

        [TestMethod]
        public void IniciarSesionEntrenadorIncorrectoTest()
        {
            var resultado = auth.IniciarSesionEntrenador(
                "ENT-999", "incorrecta");

            Assert.IsNull(resultado);
        }

        [TestMethod]
        public void IniciarSesionAdministradorCorrectoTest()
        {
            bool resultado = auth.IniciarSesionAdministrador(
                "admin", "Admin2026!");

            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void IniciarSesionAdministradorIncorrectoTest()
        {
            bool resultado = auth.IniciarSesionAdministrador(
                "admin", "incorrecta");

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void RegistrarUsuarioCorrectoTest()
        {
            var nuevo = new Usuario
            {
                NombreUsuario = "nuevo",
                Password = "123456",
                Activo = true
            };

            bool resultado = auth.RegistrarUsuario(nuevo);

            Assert.IsTrue(resultado);
            Assert.AreEqual("USR-01", nuevo.Id);
            Assert.HasCount(1, repoUsuarios.ObtenerTodos());
        }

        [TestMethod]
        public void RegistrarUsuarioDuplicadoTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario
                {
                    Id = "USR-01",
                    NombreUsuario = "alex"
                }
            });

            bool resultado = auth.RegistrarUsuario(new Usuario
            {
                NombreUsuario = "ALEX"
            });

            Assert.IsFalse(resultado);
            Assert.HasCount(1, repoUsuarios.ObtenerTodos());
        }

        [TestMethod]
        public void RestablecerPasswordCorrectoTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario
                {
                    Id = "USR-01",
                    Password = "123456"
                }
            });

            bool resultado = auth.RestablecerPassword(
                "USR-01", "nueva123");

            Assert.IsTrue(resultado);
            Assert.AreEqual(
                "nueva123",
                repoUsuarios.ObtenerTodos()[0].Password);
        }

        [TestMethod]
        public void RestablecerPasswordUsuarioInexistenteTest()
        {
            bool resultado = auth.RestablecerPassword(
                "USR-999", "nueva123");

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void RestablecerPasswordVaciaTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario
                {
                    Id = "USR-01",
                    Password = "123456"
                }
            });

            bool resultado = auth.RestablecerPassword(
                "USR-01", "");

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void ObtenerTodosLosUsuariosTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario { Id = "USR-01" },
                new Usuario { Id = "USR-02" }
            });

            var resultado = auth.ObtenerTodosLosUsuarios();

            Assert.HasCount(2, resultado);
        }

        [TestCleanup]
        public void LimpiarPrueba()
        {
            // Eliminar los archivos temporales.
            if (Directory.Exists(carpetaPruebas))
            {
                Directory.Delete(carpetaPruebas, true);
            }
        }
    }
}
