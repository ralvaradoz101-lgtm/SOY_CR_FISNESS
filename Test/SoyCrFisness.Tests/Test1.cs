
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoyCrFisness.Web.Models;

namespace SoyCrFisness.Tests
{
    [TestClass]
    public class UsuarioTests
    {
        /// <summary>
        /// Comprueba el cálculo normal del IMC.
        /// Resultado esperado: 24.69.
        /// </summary>
        [TestMethod]
        public void CalcularImcTest()
        {
            Usuario usuario = new Usuario
            {
                PesoKg = 80,
                AlturaMetros = 1.80
            };

            double resultado = usuario.CalcularImc();

            Assert.AreEqual(24.69, resultado);
        }

        /// <summary>
        /// Comprueba la conversión de centímetros a metros.
        /// Resultado esperado: 24.69.
        /// </summary>
        [TestMethod]
        public void CalcularImcConCentimetrosTest()
        {
            Usuario usuario = new Usuario
            {
                PesoKg = 80,
                AlturaMetros = 180
            };

            double resultado = usuario.CalcularImc();

            Assert.AreEqual(24.69, resultado);
        }

        /// <summary>
        /// Comprueba que una altura de cero devuelve cero.
        /// Resultado esperado: 0.
        /// </summary>
        [TestMethod]
        public void CalcularImcConAlturaCeroTest()
        {
            Usuario usuario = new Usuario
            {
                PesoKg = 80,
                AlturaMetros = 0
            };

            double resultado = usuario.CalcularImc();

            Assert.AreEqual(0.0, resultado);
        }
    }
}
