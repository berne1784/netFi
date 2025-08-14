using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosPagoServicios
{
    public class clsCierreAnulacionCajas : clsConectar
    {
        public clsCierreAnulacionCajas(objGeneral obj)
            : base(obj)
        { }

        public DataSet EntidadesAnulacion(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS.P_INFO_ENTIDADES_ANULACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS_ENT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet EntidadesCierre(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS.P_INFO_ENTIDADES_CIERRE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS_ENT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet totalEntidad(string codigo, string fechaReal, out string sTotal, out string sError, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_CIERRE_SERVICIOS.P_TOTAL_RECAUDACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_entidad", OracleDbType.NVarchar2, 10)).Value = codigo;
            myCMD.Parameters.Add(new OracleParameter("pn_fecha", OracleDbType.NVarchar2, 10)).Value = fechaReal;

            OracleParameter sTotalEntidad = myCMD.Parameters.Add("pv_total", OracleDbType.NVarchar2, 200);
            sTotalEntidad.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sTotal = sTotalEntidad.Value.ToString().ToUpper().Equals("NULL") ? "" : sTotalEntidad.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }

        public DataSet cerrarCajaServicios(DateTime fechaCierre, string procedimiento, out string sError, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("P_GENERA_CIERRE_CISNERGIA_LOJA"/*procedimiento*/, cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("fechaCierre", OracleDbType.Date)).Value = fechaCierre;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
          
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }
    }
}
