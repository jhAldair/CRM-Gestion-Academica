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
    public class D_Periodos
    {
        
        // 1. OBTENER ESTADO 
        public Periodo ObtenerEstadoPeriodo()
        {
            Periodo obj = null;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ObtenerEstadoPeriodo", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    oConexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            obj = new Periodo();
                            obj.IdPeriodo = Convert.ToInt32(dr["IdPeriodo"]);
                            obj.Codigo = dr["Nombre"].ToString();

                            
                            obj.TipoSemestre = Convert.ToInt32(dr["TipoSemestre"]);
                            
                        }
                    }
                }
            }
            catch { obj = null; }
            return obj;
        }

        // 2. OBTENER LA LISTA PARA PROMOVER
        public List<PropuestaPromocion> ObtenerPropuestaPromocion()
        {
            List<PropuestaPromocion> lista = new List<PropuestaPromocion>();
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ObtenerPropuestaPromocion", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    oConexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new PropuestaPromocion()
                            {
                                IdAlumno = Convert.ToInt32(dr["IdAlumno"]),
                                DNI = dr["DNI"].ToString(),
                                NombreCompleto = dr["NombreCompleto"].ToString(),
                                CicloOrigen = dr["CicloOrigen"].ToString(),
                                TurnoOrigen = dr["TurnoOrigen"].ToString(),
                                IdCicloDestino = Convert.ToInt32(dr["IdCicloDestino"]),
                                NombreCicloDestino = dr["NombreCicloDestino"].ToString(),
                                TurnoSugerido = dr["TurnoSugerido"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
                 throw ex; 

            }
            return lista;
        }

        // 3. APERTURAR 
        public bool AperturarPeriodo(string nombre, int tipo, out string Mensaje)
        {
            Mensaje = string.Empty;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_AperturarPeriodo", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NombreCodigo", nombre);
                    cmd.Parameters.AddWithValue("@TipoSemestre", tipo); // 1 o 2

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { Mensaje = ex.Message; return false; }
        }

        // 4. CERRAR 
        public bool CerrarPeriodo(out string Mensaje)
        {
            Mensaje = string.Empty;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_CerrarPeriodoActual", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    // Este SP no pide parámetros, usa la lógica interna

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex) { Mensaje = ex.Message; return false; }
        }

        //Listar alumnos activos para llenar el acta
        public List<AlumnoActa> ListarAlumnosParaCierre()
        {
            List<AlumnoActa> lista = new List<AlumnoActa>();
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ListarAlumnosEnCurso", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    oConexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new AlumnoActa()
                            {
                                IdAlumno = Convert.ToInt32(dr["IdAlumno"]),
                                DNI = dr["DNI"].ToString(),
                                NombreCompleto = dr["NombreCompleto"].ToString(),
                                Ciclo = dr["Ciclo"].ToString(),
                                Turno = dr["Turno"].ToString(),
                                CondicionCierre = dr["Condicion"].ToString(),
                                Observaciones = dr["Observaciones"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception) { /* Manejo de error o log */ }
            return lista;
        }

        //condición individual
        public bool GuardarNotaCierre(int idAlumno, string condicion, string observaciones)
        {
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ActualizarNotasCierre", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumno", idAlumno);
                    cmd.Parameters.AddWithValue("@Condicion", condicion);
                    cmd.Parameters.AddWithValue("@Observaciones", observaciones ?? "");

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception) { return false; }
        }
    }
}
