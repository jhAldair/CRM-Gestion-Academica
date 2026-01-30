using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class N_Alumno
    {
        private D_Alumno objDato = new D_Alumno();

        public string GuardarFotoLocalmente(string rutaOrigen, string dni)
        {
            try
            {
                if (string.IsNullOrEmpty(rutaOrigen)) return "";

                // A. Definir carpeta destino (Carpeta del .exe + \Imagenes)
                string carpetaDestino = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imagenes");

                // B. Crear carpeta si no existe (Automático)
                if (!Directory.Exists(carpetaDestino))
                    Directory.CreateDirectory(carpetaDestino);

                // C. Definir nombre único (DNI.jpg)
                string extension = Path.GetExtension(rutaOrigen);
                string nombreArchivo = $"{dni}{extension}";
                string rutaDestino = Path.Combine(carpetaDestino, nombreArchivo);

                // D. Copiar el archivo
                // Si la ruta origen es distinta a la destino (es decir, es una foto nueva), copiamos.
                if (rutaOrigen != rutaDestino)
                {
                    File.Copy(rutaOrigen, rutaDestino, true); // true = sobrescribir si existe
                }

                return rutaDestino; 
            }
            catch (Exception)
            {
                return ""; // Si falla (ej: disco lleno), guardamos sin foto
            }
        }

        public bool GuardarFichaIdentidad(Alumno obj, bool esEdicion, out string Mensaje)
        {
            Mensaje = string.Empty;

            // Validaciones de Negocio
            if (string.IsNullOrEmpty(obj.DNI) || obj.DNI.Length != 8)
            {
                Mensaje = "El DNI debe tener 8 dígitos.";
                return false;
            }
            if (string.IsNullOrEmpty(obj.Nombres) || string.IsNullOrEmpty(obj.ApellidoPaterno))
            {
                Mensaje = "Nombres y Apellidos son obligatorios.";
                return false;
            }

            // LÓGICA DE FOTO:
            // Antes de llamar a la BD, aseguramos la foto en nuestra carpeta
            if (!string.IsNullOrEmpty(obj.RutaFoto))
            {
                obj.RutaFoto = GuardarFotoLocalmente(obj.RutaFoto, obj.DNI);
            }

            if (esEdicion)
            {
                return objDato.EditarBasico(obj, out Mensaje);
            }
            else
            {
                // Para registro nuevo
                int id = objDato.RegistrarBasico(obj, out Mensaje);
                return id > 0;
            }
        }

        public bool ActualizarFichaMedica(FichaMedica obj, out string Mensaje)
        {
            return objDato.ActualizarFichaMedica(obj, out Mensaje);
        }

        public bool ActualizarContacto(AlumnoContacto obj, out string Mensaje)
        {
            return objDato.ActualizarContacto(obj, out Mensaje);
        }

        public bool ActualizarPerfil(AlumnoPerfil obj, out string Mensaje)
        {
            return objDato.ActualizarPerfil(obj, out Mensaje);
        }

        public bool ActualizarUbicacion(UbicacionAcademica obj, out string Mensaje)
        {
            return objDato.ActualizarUbicacion(obj, out Mensaje);
        }

        public bool AsignarApoderado(int idAlumno, string nombre, string celular, out string Mensaje)
        {
            Apoderado apo = new Apoderado { NombreCompleto = nombre, Celular = celular };
            return objDato.AsignarApoderado(idAlumno, apo, out Mensaje);
        }

        public List<AlumnoResumen> ListarPadron(string busqueda,int? idCiclo = null)
        {
            return objDato.ListarPadron(busqueda, idCiclo);
        }

        public AlumnoFichaCompleta ObtenerPorId(int id)
        {
            return objDato.ObtenerPorId(id);
        }
    }
}