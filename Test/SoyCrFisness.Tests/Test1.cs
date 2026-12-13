
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SoyCrFisness.Web.Controllers;
using SoyCrFisness.Web.Models;
using SoyCrFisness.Repositories;

namespace SoyCrFisness.Tests
{
    [TestClass]
    public class UsuarioTests
    {
        // PRUEBAS DEL IMC (EXISTENTES)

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

    [TestClass]
    public class GimnasioFuncionesTests
    {
        private string carpeta = "";
        private GimnasioController gimnasio = null!;

        private JsonRepository<Rutina> rutinas = null!;
        private JsonRepository<Asistencia> asistencias = null!;
        private JsonRepository<Insignia> insignias = null!;
        private JsonRepository<Notificacion> notificaciones = null!;
        private JsonRepository<Medicion> mediciones = null!;
        private JsonRepository<Usuario> usuarios = null!;

        [TestInitialize]
        public void Preparar()
        {
            // Cada prueba utiliza archivos temporales independientes.
            carpeta = Path.Combine(
                Path.GetTempPath(),
                "SoyCrFisnessPruebas",
                Guid.NewGuid().ToString());

            Directory.CreateDirectory(carpeta);

            rutinas = new JsonRepository<Rutina>(
                Path.Combine(carpeta, "rutinas.json"));

            asistencias = new JsonRepository<Asistencia>(
                Path.Combine(carpeta, "asistencias.json"));

            insignias = new JsonRepository<Insignia>(
                Path.Combine(carpeta, "insignias.json"));

            notificaciones = new JsonRepository<Notificacion>(
                Path.Combine(carpeta, "notificaciones.json"));

            mediciones = new JsonRepository<Medicion>(
                Path.Combine(carpeta, "mediciones.json"));

            usuarios = new JsonRepository<Usuario>(
                Path.Combine(carpeta, "usuarios.json"));

            var facturas = new JsonRepository<Factura>(
                Path.Combine(carpeta, "facturas.json"));

            gimnasio = new GimnasioController(
                rutinas,
                asistencias,
                insignias,
                notificaciones,
                mediciones,
                usuarios,
                facturas);
        }

        // ASISTENCIAS

        [TestMethod]
        public void RegistrarAsistenciaTest()
        {
            gimnasio.RegistrarAsistencia("USR-01", "Pesas");

            var resultado = gimnasio.ObtenerAsistenciasPorUsuario("USR-01");

            Assert.HasCount(1, resultado);
            Assert.AreEqual("Pesas", resultado[0].TipoClase);
        }

        [TestMethod]
        public void AcumularAsistenciasTest()
        {
            gimnasio.RegistrarAsistencia("USR-01", "Pesas");
            gimnasio.RegistrarAsistencia("USR-01", "Cardio");
            gimnasio.RegistrarAsistencia("USR-01", "Pesas");

            var resultado = gimnasio.ObtenerAsistenciasPorUsuario("USR-01");

            Assert.HasCount(3, resultado);
        }

        [TestMethod]
        public void SepararAsistenciasPorUsuarioTest()
        {
            gimnasio.RegistrarAsistencia("USR-01", "Pesas");
            gimnasio.RegistrarAsistencia("USR-02", "Cardio");

            var resultado = gimnasio.ObtenerAsistenciasPorUsuario("USR-01");

            Assert.HasCount(1, resultado);
        }

        [TestMethod]
        public void ConsultarAsistenciasPorFechaTest()
        {
            gimnasio.RegistrarAsistencia("USR-01", "Pesas");

            var resultado = gimnasio.ObtenerAsistenciasPorFechas(
                DateTime.Today,
                DateTime.Today);

            Assert.HasCount(1, resultado);
        }

        [TestMethod]
        public void ConsultarFechaSinAsistenciasTest()
        {
            gimnasio.RegistrarAsistencia("USR-01", "Pesas");

            var resultado = gimnasio.ObtenerAsistenciasPorFechas(
                DateTime.Today.AddDays(-10),
                DateTime.Today.AddDays(-5));

            Assert.IsEmpty(resultado);
        }

        [TestMethod]
        public void RankingAsistenciasTest()
        {
            gimnasio.RegistrarAsistencia("USR-01", "Pesas");
            gimnasio.RegistrarAsistencia("USR-01", "Cardio");
            gimnasio.RegistrarAsistencia("USR-02", "Pesas");

            var ranking = gimnasio.ObtenerRankingAsistencias(
                DateTime.Today,
                DateTime.Today);

            Assert.AreEqual(2, ranking["USR-01"]);
            Assert.AreEqual(1, ranking["USR-02"]);
        }

        // INSIGNIAS AUTOMÁTICAS

        [TestMethod]
        public void InsigniaNovatoTest()
        {
            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsTrue(resultado.Exists(i => i.Titulo == "Novato"));
        }

        [TestMethod]
        public void InsigniaPrimerosPasosTest()
        {
            gimnasio.RegistrarAsistencia("USR-01", "Pesas");

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsTrue(resultado.Exists(
                i => i.Titulo == "Primeros pasos"));
        }

        [TestMethod]
        public void InsigniaRachaRojinegraTest()
        {
            for (int i = 0; i < 3; i++)
            {
                gimnasio.RegistrarAsistencia("USR-01", "Pesas");
            }

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsTrue(resultado.Exists(
                i => i.Titulo == "Racha Rojinegra"));
        }

        [TestMethod]
        public void InsigniaConstanteTest()
        {
            for (int i = 0; i < 4; i++)
            {
                gimnasio.RegistrarAsistencia("USR-01", "Pesas");
            }

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsTrue(resultado.Exists(
                i => i.Titulo == "Constante"));
        }

        [TestMethod]
        public void InsigniaDisciplinadoTest()
        {
            for (int i = 0; i < 10; i++)
            {
                gimnasio.RegistrarAsistencia("USR-01", "Pesas");
            }

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsTrue(resultado.Exists(
                i => i.Titulo == "Disciplinado"));
        }

        [TestMethod]
        public void InsigniaAtletaDestacadoTest()
        {
            for (int i = 0; i < 20; i++)
            {
                gimnasio.RegistrarAsistencia("USR-01", "Pesas");
            }

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsTrue(resultado.Exists(
                i => i.Titulo == "Atleta destacado"));
        }

        [TestMethod]
        public void InsigniaLeyendaTest()
        {
            for (int i = 0; i < 40; i++)
            {
                gimnasio.RegistrarAsistencia("USR-01", "Pesas");
            }

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsTrue(resultado.Exists(
                i => i.Titulo == "Leyenda Fit.CR"));
        }

        [TestMethod]
        public void NoDuplicarInsigniasTest()
        {
            gimnasio.RegistrarAsistencia("USR-01", "Pesas");

            gimnasio.ObtenerInsigniasPorUsuario("USR-01");
            gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.AreEqual(
                1,
                resultado.Count(i => i.Titulo == "Novato"));
        }

        [TestMethod]
        public void InsigniaManualTest()
        {
            gimnasio.OtorgarInsignia(
                "USR-01",
                "Buen compañero",
                "Ayuda a otros usuarios",
                false);

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsTrue(resultado.Exists(
                i => i.Titulo == "Buen compañero"));
        }

        [TestMethod]
        public void InsigniaNegativaTest()
        {
            gimnasio.OtorgarInsignia(
                "USR-01",
                "Rey del sueño",
                "No participa en las actividades",
                true);

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsTrue(resultado.Exists(
                i => i.Titulo == "Rey del sueño"));
        }

        [TestMethod]
        public void InsigniaInactivoTest()
        {
            asistencias.GuardarTodos(new List<Asistencia>
            {
                new Asistencia
                {
                    Id = "ASI-01",
                    UsuarioId = "USR-01",
                    Fecha = DateTime.Today.AddDays(-31),
                    TipoClase = "Pesas"
                }
            });

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsTrue(resultado.Exists(
                i => i.Titulo == "Inactivo"));
        }

        [TestMethod]
        public void QuitarInsigniaInactivoTest()
        {
            asistencias.GuardarTodos(new List<Asistencia>
            {
                new Asistencia
                {
                    Id = "ASI-01",
                    UsuarioId = "USR-01",
                    Fecha = DateTime.Today.AddDays(-31),
                    TipoClase = "Pesas"
                }
            });

            gimnasio.ObtenerInsigniasPorUsuario("USR-01");
            gimnasio.RegistrarAsistencia("USR-01", "Pesas");

            var resultado = gimnasio.ObtenerInsigniasPorUsuario("USR-01");

            Assert.IsFalse(resultado.Exists(
                i => i.Titulo == "Inactivo"));
        }

        // RUTINAS

        [TestMethod]
        public void AsignarRutinaTest()
        {
            gimnasio.AsignarRutina(new Rutina
            {
                UsuarioId = "USR-01",
                Nombre = "Rutina de fuerza"
            });

            var resultado = gimnasio.ObtenerRutinasPorUsuario("USR-01");

            Assert.HasCount(1, resultado);
            Assert.AreEqual("Rutina de fuerza", resultado[0].Nombre);
        }

        [TestMethod]
        public void EliminarRutinaTest()
        {
            gimnasio.AsignarRutina(new Rutina
            {
                UsuarioId = "USR-01",
                Nombre = "Cardio"
            });

            string id = gimnasio.ObtenerTodasLasRutinas()[0].Id;

            bool resultado = gimnasio.EliminarRutina(id);

            Assert.IsTrue(resultado);
            Assert.IsEmpty(gimnasio.ObtenerTodasLasRutinas());
        }

        [TestMethod]
        public void EliminarRutinaInexistenteTest()
        {
            bool resultado = gimnasio.EliminarRutina("RUT-999");

            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void EditarRutinaTest()
        {
            gimnasio.AsignarRutina(new Rutina
            {
                UsuarioId = "USR-01",
                Nombre = "Rutina original"
            });

            var rutina = gimnasio.ObtenerTodasLasRutinas()[0];
            rutina.Nombre = "Rutina actualizada";

            bool resultado = gimnasio.EditarRutina(rutina);

            Assert.IsTrue(resultado);
            Assert.AreEqual(
                "Rutina actualizada",
                gimnasio.ObtenerTodasLasRutinas()[0].Nombre);
        }

        [TestMethod]
        public void EditarRutinaInexistenteTest()
        {
            bool resultado = gimnasio.EditarRutina(new Rutina
            {
                Id = "RUT-999",
                Nombre = "No existe"
            });

            Assert.IsFalse(resultado);
        }

        // MEDICIONES

        [TestMethod]
        public void RegistrarMedicionTest()
        {
            gimnasio.RegistrarMedicion(new Medicion
            {
                UsuarioId = "USR-01"
            });

            var resultado = gimnasio.ObtenerMedicionesPorUsuario("USR-01");

            Assert.HasCount(1, resultado);
        }

        [TestMethod]
        public void SepararMedicionesPorUsuarioTest()
        {
            gimnasio.RegistrarMedicion(new Medicion
            {
                UsuarioId = "USR-01"
            });

            gimnasio.RegistrarMedicion(new Medicion
            {
                UsuarioId = "USR-02"
            });

            var resultado = gimnasio.ObtenerMedicionesPorUsuario("USR-01");

            Assert.HasCount(1, resultado);
        }

        // NOTIFICACIONES

        [TestMethod]
        public void AgregarNotificacionTest()
        {
            gimnasio.AgregarNotificacion(
                "USR-01",
                "Prueba de notificación",
                false);

            var resultado = gimnasio.ObtenerNotificaciones("USR-01");

            Assert.HasCount(1, resultado);
        }

        [TestMethod]
        public void SepararNotificacionesPorUsuarioTest()
        {
            gimnasio.AgregarNotificacion(
                "USR-01",
                "Mensaje 1",
                false);

            gimnasio.AgregarNotificacion(
                "USR-02",
                "Mensaje 2",
                false);

            var resultado = gimnasio.ObtenerNotificaciones("USR-01");

            Assert.HasCount(1, resultado);
        }

        [TestMethod]
        public void NotificacionAlAsignarRutinaTest()
        {
            gimnasio.AsignarRutina(new Rutina
            {
                UsuarioId = "USR-01",
                Nombre = "Fuerza"
            });

            var resultado = gimnasio.ObtenerNotificaciones("USR-01");

            Assert.HasCount(1, resultado);
        }

        // USUARIOS

        [TestMethod]
        public void ObtenerUsuariosTest()
        {
            usuarios.GuardarTodos(new List<Usuario>
            {
                new Usuario { Id = "USR-01" },
                new Usuario { Id = "USR-02" }
            });

            var resultado = gimnasio.ObtenerUsuarios();

            Assert.HasCount(2, resultado);
        }

        [TestCleanup]
        public void Limpiar()
        {
            // Borra los archivos temporales después de cada prueba.
            if (Directory.Exists(carpeta))
            {
                Directory.Delete(carpeta, true);
            }
        }
    }
}
