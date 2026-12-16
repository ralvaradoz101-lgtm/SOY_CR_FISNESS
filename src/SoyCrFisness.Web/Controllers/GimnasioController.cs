
using SoyCrFisness.Web.Models;
using SoyCrFisness.Repositories;

namespace SoyCrFisness.Web.Controllers
{
    /// <summary>
    /// Gestiona las rutinas, asistencias, mediciones,
    /// insignias y notificaciones del gimnasio.
    /// </summary>
    public class GimnasioController
    {
        private readonly IRepository<Rutina> _repoRutinas;
        private readonly IRepository<Asistencia> _repoAsistencias;
        private readonly IRepository<Insignia> _repoInsignias;
        private readonly IRepository<Notificacion> _repoNotificaciones;
        private readonly IRepository<Medicion> _repoMediciones;
        private readonly IRepository<Usuario> _repoUsuarios;
        private readonly IRepository<Factura> _repoFacturas;

        /// <summary>
        /// Inicializa el controlador con los repositorios del gimnasio.
        /// </summary>
        public GimnasioController(
            IRepository<Rutina> repoRutinas,
            IRepository<Asistencia> repoAsistencias,
            IRepository<Insignia> repoInsignias,
            IRepository<Notificacion> repoNotificaciones,
            IRepository<Medicion> repoMediciones,
            IRepository<Usuario> repoUsuarios,
            IRepository<Factura> repoFacturas)
        {
            _repoRutinas = repoRutinas;
            _repoAsistencias = repoAsistencias;
            _repoInsignias = repoInsignias;
            _repoNotificaciones = repoNotificaciones;
            _repoMediciones = repoMediciones;
            _repoUsuarios = repoUsuarios;
            _repoFacturas = repoFacturas;
        }

        /// <summary>
        /// Genera las facturas mensuales de los usuarios activos.
        /// </summary>
        public void GenerarFacturas()
        {
            DateTime hoy = DateTime.Today;

            if (hoy.Day < 1)
                return;

            var facturas = _repoFacturas.ObtenerTodos();

            foreach (var usuario in _repoUsuarios.ObtenerTodos())
            {
                if (!usuario.Activo)
                    continue;

                bool existe = facturas.Exists(f =>
                    f.UsuarioId == usuario.Id &&
                    f.FechaVencimiento.Year == hoy.Year &&
                    f.FechaVencimiento.Month == hoy.Month);

                if (existe)
                    continue;

                facturas.Add(new Factura
                {
                    Id = $"FAC-{facturas.Count + 1:0000}",
                    UsuarioId = usuario.Id,
                    FechaEmision = hoy,
                    FechaVencimiento = new DateTime(
                        hoy.Year, hoy.Month, 28, 0, 0, 0,
                        DateTimeKind.Local),
                    Monto = 20000,
                    Pagada = false
                });
            }

            _repoFacturas.GuardarTodos(facturas);
        }

        /// <summary>
        /// Obtiene las facturas de un usuario.
        /// </summary>
        public List<Factura> ObtenerFacturas(string usuarioId)
        {
            var facturas = _repoFacturas.ObtenerTodos();

            return facturas.FindAll(f => f.UsuarioId == usuarioId);
        }

        /// <summary>
        /// Registra el pago de una factura.
        /// </summary>
        public bool RegistrarPago(string facturaId)
        {
            var facturas = _repoFacturas.ObtenerTodos();
            var factura = facturas.Find(f => f.Id == facturaId);

            if (factura == null || factura.Pagada)
                return false;

            factura.Pagada = true;
            _repoFacturas.GuardarTodos(facturas);

            return true;
        }

        /// <summary>
        /// Notifica las mensualidades pendientes.
        /// </summary>
        public void NotificarPagosPendientes()
        {
            DateTime hoy = DateTime.Today;

            if (hoy.Day < 10 || hoy.Day > 28)
                return;

            var notificaciones = _repoNotificaciones.ObtenerTodos();

            foreach (var factura in _repoFacturas.ObtenerTodos())
            {
                if (factura.Pagada ||
                    factura.FechaVencimiento.Year != hoy.Year ||
                    factura.FechaVencimiento.Month != hoy.Month)
                    continue;

                string id = $"PAGO-{factura.Id}";

                if (notificaciones.Exists(n => n.Id == id))
                    continue;

                notificaciones.Add(new Notificacion
                {
                    Id = id,
                    DestinatarioId = factura.UsuarioId,
                    Mensaje = $"Recuerde pagar su mensualidad de ₡{factura.Monto:N0} antes del {factura.FechaVencimiento:dd/MM/yyyy}.",
                    Fecha = hoy,
                    EsAlertaNegativa = true
                });
            }

            _repoNotificaciones.GuardarTodos(notificaciones);
        }

        /// <summary>
        /// Registra una nueva medición física.
        /// </summary>
        public void RegistrarMedicion(Medicion nuevaMedicion)
        {
            var mediciones = _repoMediciones.ObtenerTodos();

            nuevaMedicion.Id = GenerarSiguienteId(
                mediciones.Select(m => m.Id), "MED-", 3);

            nuevaMedicion.FechaRegistro = DateTime.Now;

            mediciones.Add(nuevaMedicion);
            _repoMediciones.GuardarTodos(mediciones);
        }

        /// <summary>
        /// Obtiene las mediciones de un usuario.
        /// </summary>
        public List<Medicion> ObtenerMedicionesPorUsuario(string usuarioId)
        {
            return _repoMediciones.ObtenerTodos()
                .Where(m => m.UsuarioId.Equals(
                    usuarioId, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(m => m.FechaRegistro)
                .ToList();
        }

        /// <summary>
        /// Obtiene todas las rutinas registradas.
        /// </summary>
        public List<Rutina> ObtenerTodasLasRutinas()
        {
            return _repoRutinas.ObtenerTodos();
        }

        /// <summary>
        /// Obtiene las rutinas asignadas a un usuario.
        /// </summary>
        public List<Rutina> ObtenerRutinasPorUsuario(string usuarioId)
        {
            return _repoRutinas.ObtenerTodos()
                .FindAll(r => r.UsuarioId.Equals(
                    usuarioId, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Asigna una rutina y genera una notificación.
        /// </summary>
        public void AsignarRutina(Rutina nuevaRutina)
        {
            var rutinas = _repoRutinas.ObtenerTodos();

            nuevaRutina.Id = GenerarSiguienteId(
                rutinas.Select(r => r.Id), "RUT-", 2);

            rutinas.Add(nuevaRutina);
            _repoRutinas.GuardarTodos(rutinas);

            AgregarNotificacion(
                nuevaRutina.UsuarioId,
                $"Se te asignó la rutina '{nuevaRutina.Nombre}' hasta el {nuevaRutina.FechaExpiracion:dd/MM/yyyy}.",
                false);
        }

        /// <summary>
        /// Elimina una rutina.
        /// </summary>
        public bool EliminarRutina(string rutinaId)
        {
            var rutinas = _repoRutinas.ObtenerTodos();

            var rutina = rutinas.FirstOrDefault(r => r.Id == rutinaId);

            if (rutina == null)
                return false;

            rutinas.Remove(rutina);
            _repoRutinas.GuardarTodos(rutinas);

            return true;
        }

        /// <summary>
        /// Actualiza una rutina existente.
        /// </summary>
        public bool EditarRutina(Rutina rutinaActualizada)
        {
            var rutinas = _repoRutinas.ObtenerTodos();

            var rutina = rutinas.FirstOrDefault(
                r => r.Id == rutinaActualizada.Id);

            if (rutina == null)
                return false;

            rutina.Nombre = rutinaActualizada.Nombre;
            rutina.Ejercicios = rutinaActualizada.Ejercicios;
            rutina.PesoCargaKg = rutinaActualizada.PesoCargaKg;
            rutina.FechaExpiracion = rutinaActualizada.FechaExpiracion;

            _repoRutinas.GuardarTodos(rutinas);

            return true;
        }

        /// <summary>
        /// Registra una asistencia y evalúa las insignias automáticas.
        /// </summary>
        public void RegistrarAsistencia(string usuarioId, string tipoClase)
        {
            var asistencias = _repoAsistencias.ObtenerTodos();

            asistencias.Add(new Asistencia
            {
                Id = GenerarSiguienteId(
                    asistencias.Select(a => a.Id), "ASI-", 2),
                UsuarioId = usuarioId,
                TipoClase = tipoClase,
                Fecha = DateTime.Now
            });

            _repoAsistencias.GuardarTodos(asistencias);

            EvaluarInsigniaPorAsistencia(usuarioId, asistencias);
        }

        /// <summary>
        /// Obtiene las asistencias registradas de un usuario.
        /// </summary>
        public List<Asistencia> ObtenerAsistenciasPorUsuario(string usuarioId)
        {
            return _repoAsistencias.ObtenerTodos()
                .FindAll(a => a.UsuarioId.Equals(
                    usuarioId, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Obtiene las insignias de un usuario y actualiza sus logros.
        /// </summary>
        public List<Insignia> ObtenerInsigniasPorUsuario(string usuarioId)
        {
            EvaluarInsigniaPorAsistencia(
                usuarioId, _repoAsistencias.ObtenerTodos());

            return _repoInsignias.ObtenerTodos()
                .FindAll(i => i.UsuarioId.Equals(
                    usuarioId, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Obtiene las asistencias dentro de un rango de fechas.
        /// </summary>
        public List<Asistencia> ObtenerAsistenciasPorFechas(
            DateTime fechaInicio,
            DateTime fechaFin)
        {
            return _repoAsistencias.ObtenerTodos()
                .Where(a => a.Fecha.Date >= fechaInicio.Date &&
                            a.Fecha.Date <= fechaFin.Date)
                .OrderByDescending(a => a.Fecha)
                .ToList();
        }

        /// <summary>
        /// Genera un ranking de usuarios según sus asistencias.
        /// </summary>
        public Dictionary<string, int> ObtenerRankingAsistencias(
            DateTime fechaInicio,
            DateTime fechaFin)
        {
            return ObtenerAsistenciasPorFechas(fechaInicio, fechaFin)
                .GroupBy(a => a.UsuarioId)
                .OrderByDescending(grupo => grupo.Count())
                .ToDictionary(
                    grupo => grupo.Key,
                    grupo => grupo.Count());
        }

        /// <summary>
        /// Obtiene todos los usuarios registrados.
        /// </summary>
        public List<Usuario> ObtenerUsuarios()
        {
            return _repoUsuarios.ObtenerTodos();
        }

        /// <summary>
        /// Activa o desactiva un usuario.
        /// </summary>
        public bool CambiarEstadoUsuario(string usuarioId)
        {
            var usuarios = _repoUsuarios.ObtenerTodos();

            var usuario = usuarios.Find(u => u.Id == usuarioId);

            if (usuario == null)
                return false;

            usuario.Activo = !usuario.Activo;

            _repoUsuarios.GuardarTodos(usuarios);

            return true;
        }

        /// <summary>
        /// Permite al usuario cambiar su contraseña.
        /// </summary>
        public bool CambiarPassword(
            string usuarioId, string actual, string nueva)
        {
            var usuarios = _repoUsuarios.ObtenerTodos();

            var usuario = usuarios.Find(u => u.Id == usuarioId);

            if (usuario == null ||
                usuario.Password != actual ||
                string.IsNullOrWhiteSpace(nueva))
                return false;

            usuario.Password = nueva;
            _repoUsuarios.GuardarTodos(usuarios);

            return true;
        }

        /// <summary>
        /// Otorga una insignia manual y genera una notificación.
        /// </summary>
        public void OtorgarInsignia(
            string usuarioId,
            string titulo,
            string descripcion,
            bool esDeVerguenza)
        {
            var insignias = _repoInsignias.ObtenerTodos();

            insignias.Add(new Insignia
            {
                Id = GenerarSiguienteId(
                    insignias.Select(i => i.Id), "INS-", 2),
                UsuarioId = usuarioId,
                Titulo = titulo,
                Descripcion = descripcion,
                EsDeVerguenza = esDeVerguenza,
                FechaObtencion = DateTime.Now
            });

            _repoInsignias.GuardarTodos(insignias);

            string prefijo = esDeVerguenza
                ? "Alerta de vergüenza:"
                : "¡Nuevo logro!";

            AgregarNotificacion(
                usuarioId,
                $"{prefijo} {titulo} - {descripcion}",
                esDeVerguenza);
        }

        /// <summary>
        /// Obtiene las notificaciones de un usuario.
        /// </summary>
        public List<Notificacion> ObtenerNotificaciones(string destinatarioId)
        {
            return _repoNotificaciones.ObtenerTodos()
                .FindAll(n => n.DestinatarioId.Equals(
                    destinatarioId,
                    StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(n => n.Fecha)
                .ToList();
        }

        /// <summary>
        /// Registra una notificación.
        /// </summary>
        public void AgregarNotificacion(
            string destinatarioId,
            string mensaje,
            bool esAlertaNegativa)
        {
            var notificaciones = _repoNotificaciones.ObtenerTodos();

            notificaciones.Add(new Notificacion
            {
                Id = GenerarSiguienteId(
                    notificaciones.Select(n => n.Id), "NOT-", 2),
                DestinatarioId = destinatarioId,
                Mensaje = mensaje,
                Fecha = DateTime.Now,
                EsAlertaNegativa = esAlertaNegativa
            });

            _repoNotificaciones.GuardarTodos(notificaciones);
        }

        /// <summary>
        /// Evalúa los logros según todas las asistencias acumuladas.
        /// </summary>
        private void EvaluarInsigniaPorAsistencia(
            string usuarioId,
            List<Asistencia> todas)
        {
            int conteo = todas.Count(a =>
                a.UsuarioId.Equals(
                    usuarioId, StringComparison.OrdinalIgnoreCase));

            // Todos los usuarios reciben Novato.
            OtorgarInsigniaAutomatica(
                usuarioId, "Novato",
                "Bienvenido al gimnasio", false);

            if (conteo >= 1)
                OtorgarInsigniaAutomatica(
                    usuarioId, "Primeros pasos",
                    "Registró su primera asistencia", false);

            if (conteo >= 3)
                OtorgarInsigniaAutomatica(
                    usuarioId, "Racha Rojinegra",
                    "Completó 3 asistencias registradas", false);

            if (conteo >= 4)
                OtorgarInsigniaAutomatica(
                    usuarioId, "Constante",
                    "Completó 4 asistencias", false);

            if (conteo >= 10)
                OtorgarInsigniaAutomatica(
                    usuarioId, "Disciplinado",
                    "Completó 10 asistencias", false);

            if (conteo >= 20)
                OtorgarInsigniaAutomatica(
                    usuarioId, "Atleta destacado",
                    "Completó 20 asistencias", false);

            if (conteo >= 40)
                OtorgarInsigniaAutomatica(
                    usuarioId, "Leyenda Fit.CR",
                    "Completó 40 asistencias", false);

            // Se revisa la fecha de la última asistencia.
            var ultimaAsistencia = todas
                .Where(a => a.UsuarioId.Equals(
                    usuarioId, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(a => a.Fecha)
                .FirstOrDefault();

            var insignias = _repoInsignias.ObtenerTodos();

            // La insignia negativa se elimina cuando vuelve a entrenar.
            bool inactivo = ultimaAsistencia != null &&
                (DateTime.Today - ultimaAsistencia.Fecha.Date).TotalDays >= 30;

            var negativas = insignias.FindAll(i =>
                i.UsuarioId.Equals(
                    usuarioId, StringComparison.OrdinalIgnoreCase) &&
                i.Titulo.Equals(
                    "Inactivo", StringComparison.OrdinalIgnoreCase));

            if (inactivo)
            {
                OtorgarInsigniaAutomatica(
                    usuarioId, "Inactivo",
                    "Tiene 30 días o más sin asistir", true);
            }
            else if (negativas.Count > 0)
            {
                insignias.RemoveAll(i => negativas.Contains(i));
                _repoInsignias.GuardarTodos(insignias);
            }
        }

        /// <summary>
        /// Otorga una insignia automática solamente si no existe.
        /// </summary>
        private void OtorgarInsigniaAutomatica(
            string usuarioId,
            string titulo,
            string descripcion,
            bool esDeVerguenza)
        {
            var insignias = _repoInsignias.ObtenerTodos();

            bool existe = insignias.Exists(i =>
                i.UsuarioId.Equals(
                    usuarioId, StringComparison.OrdinalIgnoreCase) &&
                i.Titulo.Equals(
                    titulo, StringComparison.OrdinalIgnoreCase));

            if (existe)
                return;

            OtorgarInsignia(
                usuarioId, titulo, descripcion, esDeVerguenza);
        }

        /// <summary>
        /// Genera el siguiente identificador disponible.
        /// </summary>
        private static string GenerarSiguienteId(
            IEnumerable<string> identificadores,
            string prefijo,
            int digitos)
        {
            int mayor = 0;

            foreach (string id in identificadores)
            {
                if (id.StartsWith(
                        prefijo, StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(
                        id[prefijo.Length..], out int numero) &&
                    numero > mayor)
                {
                    mayor = numero;
                }
            }

            return prefijo + (mayor + 1).ToString($"D{digitos}");
        }
    }
}
