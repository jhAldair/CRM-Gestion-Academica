using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace CapaDatos
{
    public class ConexionDB
    {
        private static string _cadena = "";

        public static SqlConnection ObtenerConexion()
        {
            if (string.IsNullOrEmpty(_cadena))
            {
                CargarConfiguracion();
            }
            return new SqlConnection(_cadena);
        }

        private static void CargarConfiguracion()
        {
            try
            {
                string rutaBase = AppDomain.CurrentDomain.BaseDirectory;
                string rutaArchivo = Path.Combine(rutaBase, "config.json");

                if (!File.Exists(rutaArchivo))
                {
                    // Fallback por si se borra el archivo
                    _cadena = "Data Source=.;Initial Catalog=;Integrated Security=True;TrustServerCertificate=True";
                    return;
                }

                string jsonTexto = File.ReadAllText(rutaArchivo);

                using (JsonDocument doc = JsonDocument.Parse(jsonTexto))
                {
                    JsonElement root = doc.RootElement;
                    if (root.TryGetProperty("ConnectionStrings", out JsonElement sectionConnection))
                    {
                        // 2. Buscamos la llave "DefaultConnection" dentro de esa sección
                        if (sectionConnection.TryGetProperty("DefaultConnection", out JsonElement cadenaElement))
                        {
                            _cadena = cadenaElement.GetString();
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Si falla la lectura del JSON, usamos la local de emergencia
                _cadena = "Data Source=.;Initial Catalog=;Integrated Security=True;TrustServerCertificate=True";
            }
        }
    }
}
