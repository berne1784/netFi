using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosScoringCrediticio.Models.Equifax360
{
    public class RequestEquifax360
    {
        public long codigoSocio { get; set; }
        public string cedula { get; set; }
        public string tipoDocumento { get; set; }
        public int canal { get; set; }
        public int codigoUsuario { get; set; }
        public int esSocio { get; set; }
        public int codigoProducto { get; set; }
        public string nombreDispositivo { get; set; }
        public bool complete { get; set; }
    }
}
