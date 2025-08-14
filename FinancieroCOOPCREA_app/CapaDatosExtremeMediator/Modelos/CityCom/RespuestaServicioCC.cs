using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.CityCom
{
    public class RespuestaServicioCC
    {
        public string nombre { get; set; }
        public string estado { get; set; }
        public string mensaje { get; set; }
        public string cedDeudor { get; set; }
        public string codDeudor { get; set; }
        public string identificacion { get; set; }
        public List<DetallesServiciosBasicos> detallesServicioBasico { get; set; }
    }

    public class DetallesServiciosBasicos
    {
        public string referencia { get; set; }
        public string contrato { get; set; }
        public string referencia1 { get; set; }
        public int valor { get; set; }
        public int iva { get; set; }

    }
}
