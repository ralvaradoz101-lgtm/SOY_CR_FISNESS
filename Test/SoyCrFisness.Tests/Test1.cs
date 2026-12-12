
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoyCrFisness.Web.Models;

namespace SoyCrFisness.Tests
{
    [TestClass]
    public class UsuarioTests
    {
        /// <summary>
        /// Comprueba que el IMC se calcula correctamente.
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
    }
}
