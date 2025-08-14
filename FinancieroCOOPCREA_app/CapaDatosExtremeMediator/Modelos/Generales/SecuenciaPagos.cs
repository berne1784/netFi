using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.Generales
{
    public class SecuenciaPagos
    {
        public List<secuencias> secuencias { get; set; }
    }
    public class secuencias
    {
        public string secCREA { get; set; }
        public string secEntidad { get; set; }
        public string secGrupo { get; set; }
    }
}
