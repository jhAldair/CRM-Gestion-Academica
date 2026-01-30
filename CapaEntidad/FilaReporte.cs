using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class FilaReporte
    {
        // Datos Básicos
        public string DNI { get; set; }
        public string NombreCompleto { get; set; }
        public int Edad { get; set; }
        public string Estado { get; set; }

        // Académico
        public string CicloActual { get; set; }
        public string Turno { get; set; }

        // Perfil
        public string Distrito { get; set; }
        public string CanalCaptacion { get; set; }
        public string SituacionLaboral { get; set; }
        public string TrabajaEnDiseno { get; set; } // "SÍ" / "NO"

        // Contacto
        public string Celular { get; set; }
        public string Correo { get; set; }
    }

    // Clase auxiliar para reportes agrupados (Como el de Distritos)
    public class ReporteAgrupado
    {
        public string Etiqueta { get; set; } // Ej: Nombre del Distrito
        public int Valor { get; set; }       // Ej: Cantidad de Alumnos
    }
}
