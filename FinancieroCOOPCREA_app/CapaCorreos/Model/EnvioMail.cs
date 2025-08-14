using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaCorreos.Model
{
    public class EnvioMail
    {
        public string Nombres { get; set; }
        public string Referencia { get; set; }
        public string Valor_Pagado { get; set; }
        public string Valor_Subtotal { get; set; }
        public string Valor_Total { get; set; }
        public string FechaIngreso { get; set; }
        public string NombreProducto { get; set; }
        public string CodigoServicio { get; set; }
        public string Mensaje { get; set; }
        public string secuencia_switch_ret { get; set; }

        public override string ToString()
        {
            return "Nombres: " + Nombres
                + " Referencia: " + Referencia
                + " Valor_Pagado: " + Valor_Pagado
                + " Valor_Subtotal: " + Valor_Subtotal
                + " Valor_Total: " + Valor_Total
                + " FechaIngreso: " + FechaIngreso
                + " NombreProducto: " + NombreProducto
                + " CodigoServicio: " + CodigoServicio
                + " Mensaje: " + Mensaje
                + " secuencia_switch_ret: " + secuencia_switch_ret;
        }
    }
}
