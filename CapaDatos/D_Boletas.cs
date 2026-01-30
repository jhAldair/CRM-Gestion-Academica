using CapaEntidad;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class D_Boletas
    {
        public bool SubirBoleta(Boleta obj, out string Mensaje)
        {
            Mensaje = string.Empty;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_SubirBoleta", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumno", obj.IdAlumno);
                    cmd.Parameters.AddWithValue("@NombreDoc", obj.NombreDocumento);
                    cmd.Parameters.AddWithValue("@Ruta", obj.RutaArchivo);

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
                return false;
            }
        }

        public List<Boleta> Listar(int idAlumno)
        {
            List<Boleta> lista = new List<Boleta>();
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ListarBoletasAlumno", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumno", idAlumno);
                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Boleta()
                            {
                                IdBoleta = Convert.ToInt32(dr["IdBoleta"]),
                                NombreDocumento = dr["NombreDocumento"].ToString(),
                                RutaArchivo = dr["RutaArchivo"].ToString(),
                                FechaSubida = Convert.ToDateTime(dr["FechaSubida"])
                            });
                        }
                    }
                }
            }
            catch { }
            return lista;
        }

        public string ObtenerRutaArchivo(int idBoleta)
        {
            string ruta = "";
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    // Consulta directa simple, no requerimos SP complejo para esto
                    string query = "SELECT RutaArchivo FROM Boletas WHERE IdBoleta = @IdBoleta";
                    SqlCommand cmd = new SqlCommand(query, oConexion);
                    cmd.Parameters.AddWithValue("@IdBoleta", idBoleta);

                    oConexion.Open();
                    var resultado = cmd.ExecuteScalar();
                    if (resultado != null) ruta = resultado.ToString();
                }
            }
            catch { ruta = ""; }
            return ruta;
        }

        public bool EliminarBoleta(int idBoleta)
        {
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_EliminarBoleta", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdBoleta", idBoleta);

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
