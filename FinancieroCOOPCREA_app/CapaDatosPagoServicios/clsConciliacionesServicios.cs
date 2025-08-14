using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using System.Data;

namespace CapaDatosPagoServicios
{
    public class clsConciliacionesServicios : clsConectar
    {

        public clsConciliacionesServicios(objGeneral obj)
            : base(obj)
        { }
        public DataSet DatosSecuenciasConciliacion(string sEntidad, string fechaInicio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES.P_SECUENCIAS_PAGO_PARA_CONCILIACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_entidad", OracleDbType.NVarchar2)).Value = sEntidad;
            myCMD.Parameters.Add(new OracleParameter("pn_fecha", OracleDbType.NVarchar2)).Value = fechaInicio;

            myCMD.Parameters.Add("lista_sec_pago", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet DatosConciliacion(string sEntidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES.P_CONCILIACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_entidad", OracleDbType.Decimal)).Value = sEntidad;
            myCMD.Parameters.Add("C_CAB_CONCILIACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_CONCILIACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet EntidadesConciliacion(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES.P_INFO_ENTIDADES_CONCILIACION", cn); //CAMBIAR
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS_ENT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        /******  GGeneracion del Reporte para PAGO DIRECTO ******/
        public DataSet DatosCompensacionBR(string sProcedure, string sEntidad, string fechaInicio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_CONCILIACIONES." + sProcedure, cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_entidad", OracleDbType.Decimal)).Value = sEntidad;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha", OracleDbType.NVarchar2)).Value = fechaInicio;
            myCMD.Parameters.Add("C_CAB_CONCILIACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_CONCILIACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet LisTransaccionesTranvia(string sFechaConciliacion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_TRANVIA.P_CONSULTA_PAGOS_TRANVIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha", OracleDbType.NVarchar2)).Value = sFechaConciliacion;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public void verificarDia(string sFechaConciliacion, out string diaConciliacion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_TRANVIA.P_VERIFICAR_FECHA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha", OracleDbType.NVarchar2)).Value = sFechaConciliacion;


            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.NVarchar2, 100);
            paramter3.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            diaConciliacion = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

        }
    }
}
