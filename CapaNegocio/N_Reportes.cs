using CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class N_Reportes
    {
        private D_Reportes objDato = new D_Reportes();

        public DataTable ObtenerReporte(int tipo)
        {
            return objDato.ObtenerReporte(tipo);
        }
    }
}
