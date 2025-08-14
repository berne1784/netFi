using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosWhatsApp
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

    public class clsRespuestaAPI
    {
        public List<clsContacts> contacts { get; set; }
        public List<clsMessages> messages { get; set; }
        public clsMeta meta { get; set; }
    }
    public class clsContacts
    {
        public string input { get; set; }
        public string wa_id { get; set; }
    }

    public class clsMessages
    {
        public string id { get; set; }
    }

    public class clsMeta
    {
        public string api_status { get; set; }
        public string version { get; set; }
    }
}
