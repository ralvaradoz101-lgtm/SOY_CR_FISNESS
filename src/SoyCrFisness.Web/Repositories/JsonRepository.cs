using System.Text.Json;

namespace SoyCrFisness.Repositories
{
        /// <summary>
        /// Permite leer y guardar información en archivos JSON.
        /// </summary>
        /// <typeparam name="T">
        /// Tipo de objeto que administra el repositorio.
        /// </typeparam>
    public class JsonRepository<T> : IRepository<T> where T : class
    {
        private readonly string _rutaArchivo;
        private static readonly JsonSerializerOptions _opcionesJson = new()
        {
            WriteIndented = true
        };




        /// <summary>
        /// Inicializa el repositorio con la ruta del archivo JSON.
        /// </summary>
        /// <param name="rutaArchivo">
        /// Ruta donde se almacenan los datos.
        /// </param>
        public JsonRepository(string rutaArchivo)
        {
            _rutaArchivo = rutaArchivo;
        }



        /// <summary>
        /// Lee y devuelve todos los registros del archivo JSON.
        /// Si el archivo no existe o está vacío, devuelve una lista vacía.
        /// </summary>
        /// <returns>Lista de registros almacenados.</returns>
        public List<T> ObtenerTodos()
        {
            if (!File.Exists(_rutaArchivo))
            {
                return [];
            }

            string contenido = File.ReadAllText(_rutaArchivo);
            if (string.IsNullOrWhiteSpace(contenido))
            {
                return [];
            }

            return JsonSerializer.Deserialize<List<T>>(contenido, _opcionesJson) ?? [];
        }
        /// <summary>
        /// Guarda los registros en un archivo JSON.
        /// Crea la carpeta de almacenamiento si no existe.
        /// </summary>
        /// <param name="elementos">
        /// Lista de registros que se guardarán.
        /// </param>
        public void GuardarTodos(List<T> elementos)
        {
            string? carpeta = Path.GetDirectoryName(_rutaArchivo);
            if (!string.IsNullOrEmpty(carpeta) && !Directory.Exists(carpeta))
            {
                Directory.CreateDirectory(carpeta);
            }

            string contenido = JsonSerializer.Serialize(elementos, _opcionesJson);
            File.WriteAllText(_rutaArchivo, contenido);
        }
    }
}