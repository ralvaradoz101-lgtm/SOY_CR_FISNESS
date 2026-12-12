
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

            var notificaciones = new JsonRepository<Notificacion>(
                Path.Combine(carpetaPruebas, "notificaciones.json"));

            var mediciones = new JsonRepository<Medicion>(
                Path.Combine(carpetaPruebas, "mediciones.json"));

            var usuarios = new JsonRepository<Usuario>(
                Path.Combine(carpetaPruebas, "usuarios.json"));

            repoFacturas = new JsonRepository<Factura>(
                Path.Combine(carpetaPruebas, "facturas.json"));

            gimnasio = new GimnasioController(
                rutinas, asistencias, insignias,
                notificaciones, mediciones, usuarios, repoFacturas);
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
