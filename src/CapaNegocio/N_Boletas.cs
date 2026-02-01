using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class N_Boletas
    {
        private D_Boletas objDato = new D_Boletas();

        public List<Boleta> Listar(int idAlumno)
        {
            return objDato.Listar(idAlumno);
        }

        public bool SubirArchivo(int idAlumno, string nombreDoc, string rutaOrigen, out string Mensaje)
        {
            // 1. Validar
            if (string.IsNullOrEmpty(nombreDoc) || string.IsNullOrEmpty(rutaOrigen))
            {
                Mensaje = "Debe seleccionar un archivo y ponerle nombre.";
                return false;
            }

            try
            {
                // 2. Preparar Carpeta Destino (\Documentos)
                string carpetaDestino = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documentos");
                if (!Directory.Exists(carpetaDestino)) Directory.CreateDirectory(carpetaDestino);

                // 3. Generar nombre único para evitar que "Boleta1.pdf" sobrescriba a otro
                // Formato: [ID]_[NombreDoc]_[FechaHora].pdf
                string extension = Path.GetExtension(rutaOrigen);
                string nombreFisico = $"{idAlumno}_{nombreDoc.Replace(" ", "_")}_{DateTime.Now.Ticks}{extension}";
                string rutaFinal = Path.Combine(carpetaDestino, nombreFisico);

                // 4. Copiar archivo
                File.Copy(rutaOrigen, rutaFinal);

                // 5. Guardar en BD
                Boleta obj = new Boleta
                {
                    IdAlumno = idAlumno,
                    NombreDocumento = nombreDoc,
                    RutaArchivo = rutaFinal
                };

                return objDato.SubirBoleta(obj, out Mensaje);
            }
            catch (Exception ex)
            {
                Mensaje = "Error al copiar archivo: " + ex.Message;
                return false;
            }
        }

        public bool EliminarBoleta(int idBoleta)
        {
            // 1. Obtener la ruta del archivo ANTES de borrar el registro
            string rutaArchivo = objDato.ObtenerRutaArchivo(idBoleta);

            // 2. Intentar borrar el archivo físico
            if (!string.IsNullOrEmpty(rutaArchivo) && File.Exists(rutaArchivo))
            {
                try
                {
                    File.Delete(rutaArchivo);
                }
                catch
                {
                    // Si falla el borrado físico (archivo en uso, permisos
                    
                }
            }

            // 3. Borrar el registro de la Base de Datos
            return objDato.EliminarBoleta(idBoleta);
        }
    }
}
