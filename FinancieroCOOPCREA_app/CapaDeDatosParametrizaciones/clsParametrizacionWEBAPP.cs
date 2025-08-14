using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosParametrizaciones
{
    public class clsParametrizacionWEBAPP : clsConectar
    {
        public clsParametrizacionWEBAPP(objGeneral obj)
            : base(obj)
        { }

        public DataSet listarTokenSocio(int cSocio, int cSocioTitular, string iReferencia, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("COOPCREA.PK_SERVICIOS_WEB2.P_LISTAR_CANAL_TOKEN_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal, 10)).Value = cSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio_titular", OracleDbType.Decimal, 10)).Value = cSocioTitular;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_persona", OracleDbType.NVarchar2, 10)).Value = iReferencia;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        public DataSet ingresarSociosNaturales(int cSocio, string codigoCanal, string observacion, string usuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("COOPCREA.PK_SERVICIOS_WEB2.P_REGISTRO_CANAL_TOKEN_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal, 20)).Value = cSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_canal", OracleDbType.NVarchar2, 20)).Value = codigoCanal;
            myCMD.Parameters.Add(new OracleParameter("pv_observacion", OracleDbType.NVarchar2, 20)).Value = observacion;
            myCMD.Parameters.Add(new OracleParameter("pv_usuario", OracleDbType.NVarchar2, 100)).Value = usuario;         

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        public DataSet ingresarSociosJuridico(int cSocioTitular, string codigoCanal, string observacion, string usuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("COOPCREA.PK_SERVICIOS_WEB2.P_REGISTRO_CANAL_TOKEN_JURIDICAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio_titular", OracleDbType.Decimal, 20)).Value = cSocioTitular;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_canal", OracleDbType.NVarchar2, 20)).Value = codigoCanal;
            myCMD.Parameters.Add(new OracleParameter("pv_usuario", OracleDbType.NVarchar2, 20)).Value = usuario;
            myCMD.Parameters.Add(new OracleParameter("pv_observacion", OracleDbType.NVarchar2, 250)).Value = observacion;
            

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }
    }
}


