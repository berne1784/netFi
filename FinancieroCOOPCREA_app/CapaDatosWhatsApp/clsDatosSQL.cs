using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDatosWhatsApp
{
    public class clsDatosSQL : clsConectar
    {
        public clsDatosSQL(objGeneral obj)
      : base(obj)
        { }


        public DataSet CargaDatosSQL(string sQl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }
    }
}
