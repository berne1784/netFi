using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.Etapa
{
    public class RespuestaConsulta
    {
        public string identificacionDeuda { get; set; }
        public string idReferencia { get; set; }
        public string tipoServicio { get; set; }
        public string servicioNombre { get; set; }
        public string clienteCod { get; set; }
        public string clienteCRP { get; set; }
        public string nombreRazonSocial { get; set; }
        public string documentosPendientes { get; set; }
        public string fechaUltimoPago { get; set; }
        public string catCliente { get; set; }
        public string deudaDocumentos { get; set; }
        public string deudaIntereses { get; set; }
        public string deudaCoactiva { get; set; }
        public string deudaActual { get; set; }
        public string estado { get; set; }
        public string medidor { get; set; }
        public string promedio { get; set; }
        public string ultLectura { get; set; }
        public string iva { get; set; }
        public string ice { get; set; }
        public string codigoRubroConta { get; set; }
        public string codigoEstado { get; set; }
    }
}
