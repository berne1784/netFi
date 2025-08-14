using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaCorreos.Model
{
    public class BodyNotify
    {
        public class Email
        {
            public string NroComprobante { get; set; }
            public string Producto { get; set; }
            public string RefProducto { get; set; }
            public string Comision { get; set; }
            public string SubTotal { get; set; }
            public string Total { get; set; }
            public string NombreSocio { get; set; }
            public string DniSocio { get; set; }
        }

        public class Sms
        {
            public string Producto { get; set; }
            public string NombreSocio { get; set; }
            public string Total { get; set; }
        }
    }
}
