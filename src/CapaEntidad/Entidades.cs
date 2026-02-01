namespace CapaEntidad
{
    
    // 1. CLASES MAESTRAS (Para ComboBoxes)
    public class Distrito { public int IdDistrito { get; set; } public string Nombre { get; set; } }
    public class CanalCaptacion { public int IdCanal { get; set; } public string Nombre { get; set; } }
    public class MotivoIngreso { public int IdMotivo { get; set; } public string Descripcion { get; set; } }
    public class SituacionLaboral { public int IdSituacion { get; set; } public string Nombre { get; set; } }
    public class Ciclo { public int IdCiclo { get; set; } public string Nombre { get; set; } public int Numero { get; set; } }

 
    // 2. CLASE PRINCIPAL: ALUMNO (Identidad)
    public class Alumno
    {
        public int IdAlumno { get; set; }
        public string DNI { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public string Nombres { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string RutaFoto { get; set; } // URL o Path local
        public int AnioIngreso { get; set; }

        // Propiedad de solo lectura para mostrar nombre completo
        //public string NombreCompleto => $"{ApellidoPaterno} {ApellidoMaterno}, {Nombres}";
    }

    // 3. CLASES MODULARES (Para Edición 
    public class AlumnoContacto
    {
        public int IdAlumno { get; set; }
        public string Celular { get; set; }
        public string CorreoPersonal { get; set; }
        public int IdDistrito { get; set; }
    }

    public class AlumnoPerfil
    {
        public int IdAlumno { get; set; }
        public int IdCanalCaptacion { get; set; }
        public int IdMotivoIngreso { get; set; }
        public int IdSituacionLaboral { get; set; }
        
    }

    public class Apoderado
    {
        public string NombreCompleto { get; set; }
        public string Celular { get; set; }
    }

    public class FichaMedica
    {
        public int IdAlumno { get; set; }
        public string TipoSangre { get; set; }
        public string Alergias { get; set; }
        public string CondicionesMedicas { get; set; }
        public string SeguroMedico { get; set; }
    }

    public class UbicacionAcademica
    {
        public int IdAlumno { get; set; }
        public int IdCiclo { get; set; }
        public string Turno { get; set; } // "Mañana", "Noche"
    }

    
    // 4. CLASE PARA REPORTE (Grilla Principal)
    // Coincide con el SP_ListarPadronAlumnos


    // 1. PARA LA GRILLA (LIGERO)
    public class AlumnoResumen
    {
        public int IdAlumno { get; set; }
        public string DNI { get; set; }
        public string NombreCompleto { get; set; }
        public string Estado { get; set; } // Activo/Retirado
    }

    // 2. PARA EL FORMULARIO (PESADO - LECTURA CENTRALIZADA)
    // Esta clase recibe todo lo que manda SP_ObtenerAlumnoPorId
    public class AlumnoFichaCompleta
    {
        // Identidad
        public int IdAlumno { get; set; }
        public string DNI { get; set; }
        public string Nombres { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string RutaFoto { get; set; }
        public int AnioIngreso { get; set; }

        // Contacto
        public string Celular { get; set; }
        public string Correo { get; set; }
        public int IdDistrito { get; set; }

        // Ubicación
        public int IdCiclo { get; set; }
        public string Turno { get; set; }

        // Perfil
        public int IdCanal { get; set; }
        public int IdMotivo { get; set; }
        public int IdSituacion { get; set; }

        // Apoderado
        public string NombreApo { get; set; }
        public string CelularApo { get; set; }

        // Salud
        public string TipoSangre { get; set; }
        public string SeguroMedico { get; set; }
        public string Alergias { get; set; }
        public string Condiciones { get; set; }
    }

    // Clase simple para Dashboard
    /*public class DashboardItem
    {
        public string Etiqueta { get; set; }
        public int Cantidad { get; set; }
    }*/

    public class Periodo
    {
        public int IdPeriodo { get; set; }
        public string Codigo { get; set; } // Ej: "2025-2"
        public bool Estado { get; set; }   // True = Abierto
        public DateTime FechaInicio { get; set; }
        public int TipoSemestre { get; set; } // 1 o 2
        public bool EsActual { get; set; }

        // Propiedad auxiliar para mostrar en combos si fuera necesario
        //public string Descripcion => $"{Codigo} - {(Estado ? "ABIERTO" : "CERRADO")}";
    }

    // Clase especial para la grilla de "Promoción Masiva"
    public class PropuestaPromocion
    {
        public int IdAlumno { get; set; }
        public string DNI { get; set; }
        public string NombreCompleto { get; set; }

        // Datos Informativos (De dónde viene)
        public string CicloOrigen { get; set; }
        public string TurnoOrigen { get; set; }

        // Datos para la Acción (A dónde va)
        public int IdCicloDestino { get; set; }
        public string NombreCicloDestino { get; set; }
        public string TurnoSugerido { get; set; }

        // Auxiliar para la UI (Checkbox)
        public bool Seleccionado { get; set; } = true; // Por defecto todos marcados
    }

    public class AlumnoActa
    {
        public int IdAlumno { get; set; }
        public string DNI { get; set; }
        public string NombreCompleto { get; set; }
        public string Ciclo { get; set; }
        public string Turno { get; set; }

        // Datos Editables
        public string CondicionCierre { get; set; } 
        public string Observaciones { get; set; }
    }
}