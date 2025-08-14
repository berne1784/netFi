using CapaDatosExtremeMediator.Modelos.Generales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.Notificaciones
{
    public class DataNotificacionEmailSms
    {
        public string mensajeRespuesta { get; set; }
        public string tieneReverso { get; set; }
        public string nombreEntidad { get; set; }
        public string secuenciaPago { get; set; }
        public string referencia { get; set; }
        public string valorComision { get; set; }
        public string totalPagarSinComision { get; set; }
        public string totalPago { get; set; }
        public string nombreSocio { get; set; }
        public string cedulaSocio { get; set; }
        public string codigoSocio { get; set; }
        public string encabezado { get; set; }
        public bool voucher { get; set; }
        public List<rubrosPagar> rubros { get; set; }
    }
}
