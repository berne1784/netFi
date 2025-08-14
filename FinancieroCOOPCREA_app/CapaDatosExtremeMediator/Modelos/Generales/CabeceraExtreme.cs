using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.Generales
{
    public class CabeceraExtreme
    {
        public string nombreDeudor { get; set; }
        public string codigoDeudor { get; set; }
        public string cedulaDeudor { get; set; }
        public string medidor { get; set; }
        public string ultimaLectura { get; set; }
        public string valor { get; set; }
        public string nombreServicio { get; set; }
        public string idReferencia { get; set; }
        public string documentosPendientes { get; set; }
        public string fechaUltimoPagoVal { get; set; }
        public string deudaInteresesVal { get; set; }
        public string deudaActualVal { get; set; }
        public string estado { get; set; }
        public string mensaje { get; set; }
        public string vigencia { get; set; }
        public string horarioServicio { get; set; }
        public string nroTicket { get; set; }
        public string codigoEstado { get; set; }
        public List<DetalleCabecera> detallesList { get; set; }





    }
}
