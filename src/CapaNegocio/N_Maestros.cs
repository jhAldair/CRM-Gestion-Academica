using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class N_Maestros
    {
        private D_Maestros objDato = new D_Maestros();

        public List<Distrito> ListarDistritos() { return objDato.ListarDistritos(); }
        public List<CanalCaptacion> ListarCanales() { return objDato.ListarCanales(); }
        public List<MotivoIngreso> ListarMotivos() { return objDato.ListarMotivos(); }
        public List<SituacionLaboral> ListarSituaciones() { return objDato.ListarSituaciones(); }
        public List<Ciclo> ListarCiclos() { return objDato.ListarCiclos(); }
    }
}