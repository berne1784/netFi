using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosExtremeMediator.Modelos.MunicipioGualaceo
{
    public class RespuestaProceso
    {
        public string estado { get; set; }
        public Proceso procesos { get; set; }

        public Respuesta respuesta { get; set; }

        public string codigoMediator { get; set; }

    }
}
