using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.MunicipioGualaceo
{
    public class Detalle
    {
        public string codigo { get; set; }
        public string rubro { get; set; }
        public string descripcion { get; set; }
        public string subtotal { get; set; }
        public string interes { get; set; }
        public string descuento_recargo { get; set; }
        public string exoneracion { get; set; }
        public string valor { get; set; }
        public string referencia { get; set; }
        public string emision { get; set; }
        public string direccion { get; set; }
        public string impuestoId { get; set; }

    }

    public class ListaDetalles
    {
        [JsonProperty("detalle")]
        public List<Detalle> lstdetalle { get; set; }

        public ListaDetalles()
        {
            lstdetalle = new List<Detalle>();
        }
    }
}
