using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDeDatosLDAP
{
    public class clsProcedimientosLDAP : clsConectar
    {
        public clsProcedimientosLDAP(objGeneral obj)
           : base(obj)
        { }

        //****19/03/2020
        //****Default.aspx
        public DataSet ConsultaURL(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACCESOS.P_OBTENER_URL_LDAP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_url", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }
    }
}
