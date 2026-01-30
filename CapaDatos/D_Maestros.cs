using CapaEntidad;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CapaDatos
{
    public class D_Maestros
    {
        public List<Distrito> ListarDistritos()
        {
            List<Distrito> lista = new List<Distrito>();
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ListarDistritos", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read()) lista.Add(new Distrito() { IdDistrito = Convert.ToInt32(dr["IdDistrito"]), Nombre = dr["Nombre"].ToString() });
                    }
                }
            }
            catch { lista = new List<Distrito>(); }
            return lista;
        }

        public List<CanalCaptacion> ListarCanales()
        {
            List<CanalCaptacion> lista = new List<CanalCaptacion>();
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ListarCanales", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read()) lista.Add(new CanalCaptacion() { IdCanal = Convert.ToInt32(dr["IdCanal"]), Nombre = dr["Nombre"].ToString() });
                    }
                }
            }
            catch { lista = new List<CanalCaptacion>(); }
            return lista;
        }

        public List<MotivoIngreso> ListarMotivos()
        {
            List<MotivoIngreso> lista = new List<MotivoIngreso>();
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ListarMotivos", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read()) lista.Add(new MotivoIngreso() { IdMotivo = Convert.ToInt32(dr["IdMotivo"]), Descripcion = dr["Descripcion"].ToString() });
                    }
                }
            }
            catch { lista = new List<MotivoIngreso>(); }
            return lista;
        }

        public List<SituacionLaboral> ListarSituaciones()
        {
            List<SituacionLaboral> lista = new List<SituacionLaboral>();
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ListarSituacion", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read()) lista.Add(new SituacionLaboral() { IdSituacion = Convert.ToInt32(dr["IdSituacion"]), Nombre = dr["Nombre"].ToString() });
                    }
                }
            }
            catch { lista = new List<SituacionLaboral>(); }
            return lista;
        }

        public List<Ciclo> ListarCiclos()
        {
            List<Ciclo> lista = new List<Ciclo>();
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ListarCiclos", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read()) lista.Add(new Ciclo() { IdCiclo = Convert.ToInt32(dr["IdCiclo"]), Nombre = dr["Nombre"].ToString(), Numero = Convert.ToInt32(dr["Numero"]) });
                    }
                }
            }
            catch { lista = new List<Ciclo>(); }
            return lista;
        }
    }
}