using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDeDatos;
using System.Data;

namespace CapaDeDatosMantenimiento
{
    public class clsPWUsuarios : clsConectar
    {
        public clsPWUsuarios(objGeneral obj)
           : base(obj)
        { }

        //--10/05/2021
        //--Mantenimiento/MantUsuariosConsultaWeb.aspx
        public DataSet DatosSocio(string sCodigoSocio, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGINA_WEB_USUARIOS.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;
            
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //--10/05/2021
        //--Mantenimiento/MantUsuariosConsultaWeb.aspx
        public DataSet DatosTipoUsuario(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGINA_WEB_USUARIOS.P_TIPO_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPO_USUARIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }
    }
}
