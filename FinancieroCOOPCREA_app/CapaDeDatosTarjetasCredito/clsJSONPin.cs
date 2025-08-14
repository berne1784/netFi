using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosTarjetasCredito
{
    //--Autor:--
    //--Fecha
    public class clsJSONPin
    {
        public bool response { get; set; }
        public Status status { get; set; }
    }

    public class Status
    {
        public string codigoRespuesta { get; set; }
        public string mensajeRespuesta { get; set; }
        public int tiempoProcesamiento { get; set; }
    }

    public class clsJSONResetPin
    {
        public string response { get; set; }
        public Status status { get; set; }
    }
}
