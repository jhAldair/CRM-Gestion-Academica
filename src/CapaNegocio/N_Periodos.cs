using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class N_Periodos
    {
        private D_Periodos objDato = new D_Periodos();

        public Periodo ObtenerEstadoActual()
        {
            return objDato.ObtenerEstadoPeriodo();
        }

        public List<PropuestaPromocion> ObtenerPropuesta()
        {
            return objDato.ObtenerPropuestaPromocion();
        }

        public bool Aperturar(string nombre, int tipo, out string msj)
        {
            if (string.IsNullOrEmpty(nombre)) { msj = "Debe poner un nombre (Ej: 2025-2)"; return false; }
            return objDato.AperturarPeriodo(nombre, tipo, out msj);
        }

        public bool Cerrar(out string msj)
        {
            return objDato.CerrarPeriodo(out msj);
        }
       
        public List<AlumnoActa> ObtenerActaBorrador()
        {
            return objDato.ListarAlumnosParaCierre();
        }

        public bool GuardarAvanceActa(int idAlumno, string condicion, string obs)
        {
            // Validación básica de negocio (opcional)
            if (string.IsNullOrEmpty(condicion)) condicion = "Aprobado";

            return objDato.GuardarNotaCierre(idAlumno, condicion, obs);
        }
    }
}
