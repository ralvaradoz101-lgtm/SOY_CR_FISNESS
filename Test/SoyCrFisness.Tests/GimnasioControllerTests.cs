
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoyCrFisness.Web.Controllers;
using SoyCrFisness.Web.Models;
using SoyCrFisness.Repositories;

namespace SoyCrFisness.Tests
{
    [TestClass]
    public class GimnasioControllerTests
    {
        private string carpetaPruebas = "";
        private GimnasioController gimnasio = null!;
        private JsonRepository<Factura> repoFacturas = null!;
        private JsonRepository<Usuario> repoUsuarios = null!;
        private JsonRepository<Notificacion> repoNotificaciones = null!;

        [TestInitialize]
        public void PrepararPrueba()
        {
            // Cada prueba utiliza una carpeta temporal diferente.
            carpetaPruebas = Path.Combine(
                Path.GetTempPath(),
                "SoyCrFisnessTests",
                Guid.NewGuid().ToString());

            Directory.CreateDirectory(carpetaPruebas);

            var rutinas = new JsonRepository<Rutina>(
                Path.Combine(carpetaPruebas, "rutinas.json"));

            var asistencias = new JsonRepository<Asistencia>(
                Path.Combine(carpetaPruebas, "asistencias.json"));

            var insignias = new JsonRepository<Insignia>(
                Path.Combine(carpetaPruebas, "insignias.json"));

            var mediciones = new JsonRepository<Medicion>(
                Path.Combine(carpetaPruebas, "mediciones.json"));

            repoUsuarios = new JsonRepository<Usuario>(
                Path.Combine(carpetaPruebas, "usuarios.json"));

            repoNotificaciones = new JsonRepository<Notificacion>(
                Path.Combine(carpetaPruebas, "notificaciones.json"));

            repoFacturas = new JsonRepository<Factura>(
                Path.Combine(carpetaPruebas, "facturas.json"));

            gimnasio = new GimnasioController(
                rutinas,
                asistencias,
                insignias,
                repoNotificaciones,
                mediciones,
                repoUsuarios,
                repoFacturas);
        }

        /// <summary>
        /// Comprueba que se registra el pago de una factura pendiente.
        /// Resultado esperado: true y factura pagada.
        /// </summary>
        [TestMethod]
        public void RegistrarPagoCorrectoTest()
        {
            repoFacturas.GuardarTodos(new List<Factura>
            {
                new Factura { Id = "FAC-001", Pagada = false }
            });

            bool resultado = gimnasio.RegistrarPago("FAC-001");

            Assert.IsTrue(resultado);
            Assert.IsTrue(repoFacturas.ObtenerTodos()[0].Pagada);
        }

        /// <summary>
        /// Comprueba que una factura pagada no se paga nuevamente.
        /// Resultado esperado: false.
        /// </summary>
        [TestMethod]
        public void RegistrarPagoDuplicadoTest()
        {
            repoFacturas.GuardarTodos(new List<Factura>
            {
                new Factura { Id = "FAC-001", Pagada = true }
            });

            bool resultado = gimnasio.RegistrarPago("FAC-001");

            Assert.IsFalse(resultado);
        }

        /// <summary>
        /// Comprueba el intento de pago de una factura inexistente.
        /// Resultado esperado: false.
        /// </summary>
        [TestMethod]
        public void RegistrarPagoInexistenteTest()
        {
            bool resultado = gimnasio.RegistrarPago("FAC-999");

            Assert.IsFalse(resultado);
        }


        /// <summary>
        /// Comprueba que solamente se obtienen las facturas del usuario indicado.
        /// Resultado esperado: una factura.
        /// </summary>
        [TestMethod]
        public void ObtenerFacturasUsuarioTest()
        {
            repoFacturas.GuardarTodos(new List<Factura>
    {
        new Factura { Id = "FAC-001", UsuarioId = "USR-01" },
        new Factura { Id = "FAC-002", UsuarioId = "USR-02" }
    });

            var resultado = gimnasio.ObtenerFacturas("USR-01");

            Assert.HasCount(1, resultado);
            Assert.AreEqual("FAC-001", resultado[0].Id);
        }



        /// <summary>
        /// Comprueba que se genera una factura para un usuario activo.
        /// Resultado esperado: una factura pendiente de 20000 colones.
        /// </summary>
        [TestMethod]
        public void GenerarFacturaUsuarioActivoTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario { Id = "USR-01", Activo = true }
            });

            gimnasio.GenerarFacturas();

            var facturas = repoFacturas.ObtenerTodos();

            Assert.HasCount(1, facturas);
            Assert.AreEqual("USR-01", facturas[0].UsuarioId);
            Assert.AreEqual(20000m, facturas[0].Monto);
            Assert.IsFalse(facturas[0].Pagada);
        }

        /// <summary>
        /// Comprueba que no se generan facturas para usuarios inactivos.
        /// Resultado esperado: ninguna factura.
        /// </summary>
        [TestMethod]
        public void GenerarFacturaUsuarioInactivoTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario { Id = "USR-02", Activo = false }
            });

            gimnasio.GenerarFacturas();

            Assert.IsEmpty(repoFacturas.ObtenerTodos());
        }

        /// <summary>
        /// Comprueba que no se duplica una factura del mismo mes.
        /// Resultado esperado: solamente una factura.
        /// </summary>
        [TestMethod]
        public void GenerarFacturaDuplicadaTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario { Id = "USR-01", Activo = true }
            });

            gimnasio.GenerarFacturas();
            gimnasio.GenerarFacturas();

            Assert.HasCount(1, repoFacturas.ObtenerTodos());
        }

        /// <summary>
        /// Comprueba que no se notifican facturas pagadas.
        /// Resultado esperado: ninguna notificación.
        /// </summary>
        [TestMethod]
        public void NoNotificarFacturaPagadaTest()
        {
            repoFacturas.GuardarTodos(new List<Factura>
            {
                new Factura
                {
                    Id = "FAC-001",
                    UsuarioId = "USR-01",
                    Pagada = true,
                    FechaVencimiento = new DateTime(
                        DateTime.Today.Year,
                        DateTime.Today.Month,
                        28)
                }
            });

            gimnasio.NotificarPagosPendientes();

            Assert.IsEmpty(repoNotificaciones.ObtenerTodos());
        }



        /// <summary>
        /// Comprueba que se puede desactivar un usuario activo.
        /// Resultado esperado: usuario inactivo.
        /// </summary>
        [TestMethod]
        public void DesactivarUsuarioTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
    {
        new Usuario { Id = "USR-01", Activo = true }
    });

            bool resultado = gimnasio.CambiarEstadoUsuario("USR-01");

            Assert.IsTrue(resultado);
            Assert.IsFalse(repoUsuarios.ObtenerTodos()[0].Activo);
        }

        /// <summary>
        /// Comprueba que se puede activar un usuario inactivo.
        /// Resultado esperado: usuario activo.
        /// </summary>
        [TestMethod]
        public void ActivarUsuarioTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
    {
        new Usuario { Id = "USR-01", Activo = false }
    });

            bool resultado = gimnasio.CambiarEstadoUsuario("USR-01");

            Assert.IsTrue(resultado);
            Assert.IsTrue(repoUsuarios.ObtenerTodos()[0].Activo);
        }

        /// <summary>
        /// Comprueba que no se puede modificar un usuario inexistente.
        /// Resultado esperado: false.
        /// </summary>
        [TestMethod]
        public void CambiarEstadoUsuarioInexistenteTest()
        {
            bool resultado = gimnasio.CambiarEstadoUsuario("USR-999");

            Assert.IsFalse(resultado);
        }




        /// <summary>
        /// Comprueba que un usuario puede cambiar su contraseña.
        /// Resultado esperado: contraseña actualizada.
        /// </summary>
        [TestMethod]
        public void CambiarPasswordCorrectoTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
    {
        new Usuario
        {
            Id = "USR-01",
            Password = "1234"
        }
    });

            bool resultado = gimnasio.CambiarPassword(
                "USR-01", "1234", "5678");

            Assert.IsTrue(resultado);
            Assert.AreEqual("5678",
                repoUsuarios.ObtenerTodos()[0].Password);
        }


        /// <summary>
        /// Comprueba que no se puede cambiar la contraseña
        /// cuando la contraseña actual es incorrecta.
        /// Resultado esperado: false.
        /// </summary>
        [TestMethod]
        public void CambiarPasswordIncorrectoTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
    {
        new Usuario
        {
            Id = "USR-01",
            Password = "1234"
        }
    });

            bool resultado = gimnasio.CambiarPassword(
                "USR-01", "9999", "5678");

            Assert.IsFalse(resultado);
            Assert.AreEqual("1234",
                repoUsuarios.ObtenerTodos()[0].Password);
        }




        /// <summary>
        /// Comprueba que no se permite una contraseña nueva vacía.
        /// Resultado esperado: false.
        /// </summary>
        [TestMethod]
        public void CambiarPasswordVacioTest()
        {
            repoUsuarios.GuardarTodos(new List<Usuario>
    {
        new Usuario
        {
            Id = "USR-01",
            Password = "1234"
        }
    });

            bool resultado = gimnasio.CambiarPassword(
                "USR-01", "1234", "");

            Assert.IsFalse(resultado);
            Assert.AreEqual("1234",
                repoUsuarios.ObtenerTodos()[0].Password);
        }


        /// <summary>
        /// Comprueba que no se puede cambiar la contraseña
        /// de un usuario que no existe.
        /// Resultado esperado: false.
        /// </summary>
        [TestMethod]
        public void CambiarPasswordUsuarioInexistenteTest()
        {
            bool resultado = gimnasio.CambiarPassword(
                "USR-999", "1234", "5678");

            Assert.IsFalse(resultado);
        }


        [TestCleanup]
        public void LimpiarPrueba()
        {
            // Elimina los archivos temporales después de cada prueba.
            if (Directory.Exists(carpetaPruebas))
            {
                Directory.Delete(carpetaPruebas, true);
            }
        }
    }
}
