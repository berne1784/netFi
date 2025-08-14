using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CapaDeDatos
{
	class clsJsonImpresionWord
	{
	}

	#region variables
	public class Root
    {
        public string path { get; set; }
        public string fileName { get; set; }
        public string mimeType { get; set; }
        public Data4 data { get; set; }
    }


    public class Data4
    {
        public string NOMBRE { get; set; }
        public string DIRECCION { get; set; }
        public string CIUDAD { get; set; }
        public string TELEFONO { get; set; }
        public string EMAIL { get; set; }
        public string IDENTIFICACION { get; set; }
        public string PROVINCIA { get; set; }
        public string CELULAR { get; set; }
        public string CI { get; set; }
        public string PA { get; set; }
        public string RUC { get; set; }
        public string FECHA { get; set; }
    }
    #endregion

    #region ERROR
    public class clsRespuesta
    {
        public string xError;
    }
    #endregion
}
