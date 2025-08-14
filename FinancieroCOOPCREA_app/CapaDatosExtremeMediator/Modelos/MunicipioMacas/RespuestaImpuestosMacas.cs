using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.MunicipioMacas
{
    public class RespuestaImpuestosMacas
    {
        public List<Respuesta> list { get; set; }
    }

    public class Respuesta
    {
        public int id { get; set; }
        public string denominacion { get; set; }
        public string identificador { get; set; }
        public int prioridad { get; set; }
    }
}
