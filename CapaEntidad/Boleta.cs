using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Boleta
    {
        public int IdBoleta { get; set; }
        public int IdAlumno { get; set; }
        public string NombreDocumento { get; set; }
        public string RutaArchivo { get; set; }
        public DateTime FechaSubida { get; set; }

    }
}
