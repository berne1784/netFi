using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.Generales
{
    public class DetalleCabecera
    {
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string descuentoRecargo { get; set; }
        public string emision { get; set; }
        public string exoneracion { get; set; }
        public string interes { get; set; }
        public string referencia { get; set; }
        public string rubro { get; set; }
        public string subtotal { get; set; }
        public string valor { get; set; }
        public string codigoColor { get; set; }
        public string valorTarifa { get; set; }
        public string valorAPagar { get; set; }
        public string valorTotal { get; set; }
        public string descuento { get; set; }
        public string multa { get; set; }
        public string mora { get; set; }
        public string iva { get; set; }
        public string impuestoIdentificador { get; set; }
        public string descuentoCuenta { get; set; }
        public string nombreServicio { get; set; }
        public string concepto { get; set; }
        public string fecha { get; set; }
        public string valorEmision { get; set; }

    }

    public class clsDetalleCabecera
    {
        public List<DetalleCabecera> clsInfoDetalleCabecera { get; set; }
    }
}
