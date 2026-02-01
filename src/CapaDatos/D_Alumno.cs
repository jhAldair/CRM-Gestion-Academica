using CapaEntidad;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CapaDatos
{
    public class D_Alumno
    {
        // 1. REGISTRO RÁPIDO (Solo Identidad)
        public int RegistrarBasico(Alumno obj, out string Mensaje)
        {
            int idGenerado = 0;
            Mensaje = string.Empty;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_CrearAlumnoBasico", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DNI", obj.DNI);
                    cmd.Parameters.AddWithValue("@ApePaterno", obj.ApellidoPaterno);
                    cmd.Parameters.AddWithValue("@ApeMaterno", obj.ApellidoMaterno);
                    cmd.Parameters.AddWithValue("@Nombres", obj.Nombres);
                    cmd.Parameters.AddWithValue("@FechaNac", obj.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@RutaFoto", obj.RutaFoto ?? "");
                    cmd.Parameters.AddWithValue("@AnioIngreso", obj.AnioIngreso);

                    oConexion.Open();
                    idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex) { idGenerado = 0; Mensaje = ex.Message; }
            return idGenerado;
        }

        // MÉTODO PARA EDITAR (UPDATE)
        public bool EditarBasico(Alumno obj, out string Mensaje)
        {
            bool exito = false;
            Mensaje = string.Empty;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_EditarAlumnoBasico", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumno", obj.IdAlumno);
                    cmd.Parameters.AddWithValue("@ApePaterno", obj.ApellidoPaterno);
                    cmd.Parameters.AddWithValue("@ApeMaterno", obj.ApellidoMaterno);
                    cmd.Parameters.AddWithValue("@Nombres", obj.Nombres);
                    cmd.Parameters.AddWithValue("@FechaNac", obj.FechaNacimiento);
                    cmd.Parameters.AddWithValue("@RutaFoto", obj.RutaFoto ?? "");
                    cmd.Parameters.AddWithValue("@AnioIngreso", obj.AnioIngreso);

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    exito = true;
                }
            }
            catch (Exception ex) { Mensaje = ex.Message; }
            return exito;
        }

        // 2. ACTUALIZAR CONTACTO
        public bool ActualizarContacto(AlumnoContacto obj, out string Mensaje)
        {
            bool exito = false;
            Mensaje = string.Empty;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ActualizarContacto", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumno", obj.IdAlumno);
                    cmd.Parameters.AddWithValue("@Celular", obj.Celular ?? "");
                    cmd.Parameters.AddWithValue("@Correo", obj.CorreoPersonal ?? "");

                    // Manejo de Nulos para enteros
                    if (obj.IdDistrito == 0) cmd.Parameters.AddWithValue("@IdDistrito", DBNull.Value);
                    else cmd.Parameters.AddWithValue("@IdDistrito", obj.IdDistrito);

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    exito = true;
                }
            }
            catch (Exception ex) { Mensaje = ex.Message; }
            return exito;
        }

        // 3. ACTUALIZAR PERFIL
        public bool ActualizarPerfil(AlumnoPerfil obj, out string Mensaje)
        {
            bool exito = false;
            Mensaje = string.Empty;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ActualizarPerfil", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumno", obj.IdAlumno);

                    if (obj.IdCanalCaptacion == 0) cmd.Parameters.AddWithValue("@IdCanal", DBNull.Value); else cmd.Parameters.AddWithValue("@IdCanal", obj.IdCanalCaptacion);
                    if (obj.IdMotivoIngreso == 0) cmd.Parameters.AddWithValue("@IdMotivo", DBNull.Value); else cmd.Parameters.AddWithValue("@IdMotivo", obj.IdMotivoIngreso);
                    if (obj.IdSituacionLaboral == 0) cmd.Parameters.AddWithValue("@IdSituacion", DBNull.Value); else cmd.Parameters.AddWithValue("@IdSituacion", obj.IdSituacionLaboral);

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    exito = true;
                }
            }
            catch (Exception ex) { Mensaje = ex.Message; }
            return exito;
        }

        // 4. ASIGNAR APODERADO
        public bool AsignarApoderado(int idAlumno, Apoderado apo, out string Mensaje)
        {
            bool exito = false;
            Mensaje = string.Empty;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_AsignarApoderado", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumno", idAlumno);
                    cmd.Parameters.AddWithValue("@Nombre", apo.NombreCompleto);
                    cmd.Parameters.AddWithValue("@Celular", apo.Celular);

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    exito = true;
                }
            }
            catch (Exception ex) { Mensaje = ex.Message; }
            return exito;
        }

        // 5. ASIGNAR UBICACIÓN ACADÉMICA 
        public bool ActualizarUbicacion(UbicacionAcademica obj, out string Mensaje)
        {
            bool exito = false;
            Mensaje = string.Empty;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ActualizarUbicacion", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumno", obj.IdAlumno);
                    cmd.Parameters.AddWithValue("@IdCiclo", obj.IdCiclo);
                    cmd.Parameters.AddWithValue("@Turno", obj.Turno);

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    exito = true;
                }
            }
            catch (Exception ex) { Mensaje = ex.Message; }
            return exito;
        }

        //ACTUALIZAR FICHA MÉDICA
        public bool ActualizarFichaMedica(FichaMedica obj, out string Mensaje)
        {
            bool exito = false;
            Mensaje = string.Empty;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ActualizarFichaMedica", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdAlumno", obj.IdAlumno);
                    // Enviamos cadenas vacías si es nulo para limpiar el campo en BD si el usuario lo borró
                    cmd.Parameters.AddWithValue("@TipoSangre", obj.TipoSangre ?? "");
                    cmd.Parameters.AddWithValue("@Seguro", obj.SeguroMedico ?? "");
                    cmd.Parameters.AddWithValue("@Alergias", obj.Alergias ?? "");
                    cmd.Parameters.AddWithValue("@Condiciones", obj.CondicionesMedicas ?? "");

                    oConexion.Open();
                    cmd.ExecuteNonQuery();
                    exito = true;
                }
            }
            catch (Exception ex) { Mensaje = ex.Message; }
            return exito;
        }

        // ACTUALIZACIÓN: Agregar parámetro idCiclo 
        public List<AlumnoResumen> ListarPadron(string busqueda, int? idCiclo)
        {
            List<AlumnoResumen> lista = new List<AlumnoResumen>();
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ListarPadronAlumnos", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Lógica de parámetros para el SP inteligente
                    cmd.Parameters.AddWithValue("@Busqueda", string.IsNullOrEmpty(busqueda) ? (object)DBNull.Value : busqueda);

                    if (idCiclo.HasValue && idCiclo.Value > 0)
                        cmd.Parameters.AddWithValue("@FiltroCiclo", idCiclo.Value);
                    else
                        cmd.Parameters.AddWithValue("@FiltroCiclo", DBNull.Value);

                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new AlumnoResumen()
                            {
                                IdAlumno = Convert.ToInt32(dr["IdAlumno"]),
                                DNI = dr["DNI"].ToString(),
                                NombreCompleto = dr["NombreCompleto"].ToString(),
                                Estado = dr["Estado"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception) { /* Manejo de errores */ }
            return lista;
        }

        // 2. OBTENER FICHA COMPLETA 
        public AlumnoFichaCompleta ObtenerPorId(int idAlumno)
        {
            AlumnoFichaCompleta obj = null;
            try
            {
                using (SqlConnection oConexion = ConexionDB.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("SP_ObtenerAlumnoPorId", oConexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdAlumno", idAlumno);
                    oConexion.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            obj = new AlumnoFichaCompleta();
                            // Mapeo masivo
                            obj.IdAlumno = Convert.ToInt32(dr["IdAlumno"]);
                            obj.DNI = dr["DNI"].ToString();
                            obj.Nombres = dr["Nombres"].ToString();
                            obj.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                            obj.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                            obj.FechaNacimiento = Convert.ToDateTime(dr["FechaNacimiento"]);
                            obj.RutaFoto = dr["RutaFoto"].ToString();
                            obj.AnioIngreso = Convert.ToInt32(dr["AnioIngreso"]);

                            obj.Celular = dr["Celular"].ToString();
                            obj.Correo = dr["Correo"].ToString();
                            obj.IdDistrito = Convert.ToInt32(dr["IdDistrito"]);

                            obj.IdCiclo = Convert.ToInt32(dr["IdCiclo"]);
                            obj.Turno = dr["Turno"].ToString();

                            obj.IdCanal = Convert.ToInt32(dr["IdCanal"]);
                            obj.IdMotivo = Convert.ToInt32(dr["IdMotivo"]);
                            obj.IdSituacion = Convert.ToInt32(dr["IdSituacion"]);

                            obj.NombreApo = dr["NombreApo"].ToString();
                            obj.CelularApo = dr["CelularApo"].ToString();

                            obj.TipoSangre = dr["TipoSangre"].ToString();
                            obj.SeguroMedico = dr["SeguroMedico"].ToString();
                            obj.Alergias = dr["Alergias"].ToString();
                            obj.Condiciones = dr["Condiciones"].ToString();
                        }
                    }
                }
            }
            catch (Exception) { obj = null; }
            return obj;
        }

        // DASHBOARD
        /*public List<DashboardItem> ObtenerDashboard(string tipoReporte)
        {
            // Nota: En un caso real mapearías el SP_DashboardCoordinacion completo.
            // Aquí devolvemos una estructura genérica para simplificar el ejemplo.
            return new List<DashboardItem>();
        }*/
    }
}