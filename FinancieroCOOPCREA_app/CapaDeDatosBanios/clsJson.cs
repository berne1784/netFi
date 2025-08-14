using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosBanios
{
    public class clsJson
    {

    }

    #region RUBROS
    public class clsInfoRubros
    {
        public int id { get; set; }
        public string codprovcli { get; set; }
        public string nombre { get; set; }
        public string direccion_comercial { get; set; }
        public string telefono_comercial { get; set; }
        public string trans { get; set; }
        public double saldo1 { get; set; }
        public string codcentro { get; set; }
        public string email { get; set; }
    }

    public class clsRubros
    {
        public List<clsInfoRubros> clsInfoRubros { get; set; }
    }
    #endregion

    #region PAGOS
    public class clsPago
    {
        public int id { get; set; }
        public decimal valor { get; set; }
    }

    public class clsJSONPago
    {
        public string codcentro { get; set; }
        public string codtrans { get; set; }
        public List<clsPago> pagos { get; set; }
        public string fecha { get; set; }
        public string hora { get; set; }
    }
    #endregion

    #region Mensaje
    public class clsMensaje
    {
        public string error { get; set; }
        public string message { get; set; }
    }
    #endregion
}
