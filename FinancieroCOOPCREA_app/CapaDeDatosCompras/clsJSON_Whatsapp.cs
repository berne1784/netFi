using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosCompras
{
	public class clsJSON_Whatsapp
	{
	}



    #region variables
    public class clsParametrosWhatsapp
    {
        public string codCliente { get; set; }
        public string template { get; set; }
        public string canal { get; set; }
        public string seguro { get; set; }
        public string idioma { get; set; }
        public string to { get; set; }
        public List<clsVariablesWh> variables { get; set; }
    }


    public class clsVariablesWh
    {
        public string text { get; set; }
    }

    #endregion

    #region ERROR
    public class clsRespuesta
    {
        public string xError;
    }
    #endregion
}
