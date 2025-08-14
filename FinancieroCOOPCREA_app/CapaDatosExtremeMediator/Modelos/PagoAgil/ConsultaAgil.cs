using CapaDatosExtremeMediator.Modelos.PagoAgil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos
{
    public class ConsultaAgil
    {
        public string consulta { get; set; }
        public string propietario { get; set; }
        public string identificacion { get; set; }
        public string chasis { get; set; }
        public string codigo { get; set; }
        public string valor { get; set; }
        public string comision { get; set; }
        public string autorizacionSri { get; set; }
        public string criterio { get; set; }
        public string categoria { get; set; }
        public string numeroCuenta { get; set; }
        public string fechaEmision { get; set; }
        public string numeroFactura { get; set; }
        public string fechaValidez { get; set; }
        public string mesesImpagos { get; set; }
        public string tipoServicio { get; set; }        
        public string codigo_consulta { get; set; }
        public string mensaje_respuesta { get; set; }
        public string consulta_xml { get; set; }

        public DetalleConsultaAgil detalle { get; set; }
    }

    public class DatosTerminal
    {
        public string sDireccionIp { get; set; }
        public string sPuntoRecaudacion { get; set; }
        public string sLogonUsuario { get; set; }
        public string sDireccionAgencia { get; set; }
        public string sServicioCatalogo { get; set; }
        public string sDireccionCliente { get; set; }
        public string sTelefonoCliente { get; set; }
        public string sEmailCliente { get; set; }

    }
}
