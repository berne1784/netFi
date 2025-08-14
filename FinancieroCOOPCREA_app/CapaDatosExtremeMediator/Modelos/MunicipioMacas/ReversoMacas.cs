using System.Collections.Generic;

namespace CapaDatosExtremeMediator.Modelos.MunicipioMacas
{
    public class ReversoMacas
    {
        public List<rubrosReversar> rubrosReve { get; set; }
    }
    public class rubrosReversar
    {
        public string SolicitudId { get; set; }
        public string solicitudPago { get; set; }
        public string Motivo { get; set; }
    }
}
