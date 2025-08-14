using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosCommons.Models
{
    public class CredencialesProducto
    {
        public string Descripcion { get; set; }
        public string Url { get; set; }
        public string Usuario { get; set; }
        public string Clave { get; set; }
        public int Ambiente { get; set; }
        public string IdProducto { get; set; }
    }
}
