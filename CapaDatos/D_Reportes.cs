using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class D_Reportes
    {
        public DataTable ObtenerReporte(int tipoReporte)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_GenerarReporte", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TipoReporte", tipoReporte);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    oConexion.Open();
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                // En caso de error, devolvemos una tabla vacía para que no romper la UI
                dt = new DataTable();
            }
            return dt;
        }
    }
}
