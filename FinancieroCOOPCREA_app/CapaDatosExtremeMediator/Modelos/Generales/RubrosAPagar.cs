   using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.Generales
{
    public class RubrosAPagar
    {
        public List<rubrosPagar> rubros { get; set; }
    }
    public class rubrosPagar
    {
        public string DeudaId { get; set; }
        public string Valor { get; set; }
        public string SolicitudId { get; set; }
        public string multas { get; set; }
        public string iva { get; set; }
        public string mora { get; set; }
        public string descripcion { get; set; }
        public string descuento { get; set; }
        public string direccion { get; set; }
        public string fecha { get; set; }
        public string impuestoID { get; set; }
        public string impuestoNom { get; set; }

    }
}
