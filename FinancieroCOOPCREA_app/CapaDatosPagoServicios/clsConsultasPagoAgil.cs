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
    public class clsConsultasPagoAgil : clsConectar
    {
        public clsConsultasPagoAgil(objGeneral obj)
            : base(obj)
        { }

        public DataSet listadoPagoServicios(string sCanal, string sAmbiente, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_LISTADO_SERVICIOS_HABILITADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_canal", OracleDbType.NVarchar2)).Value = sCanal;
            myCMD.Parameters.Add(new OracleParameter("pv_ambiente", OracleDbType.NVarchar2)).Value = sAmbiente;
            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet P_CONSULTA_PAGOS_IMPRESION_ING_EFECTIVO(string sSecuenciaPago, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_CONSULTA_PAGOS_IMPRESION_ING_EFECTIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_pago", OracleDbType.NVarchar2)).Value = sSecuenciaPago;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        public DataSet listadoRecargas(string sCanal, string sAmbiente, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_LISTADO_RECARGAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_canal", OracleDbType.NVarchar2)).Value = sCanal;
            myCMD.Parameters.Add(new OracleParameter("pv_ambiente", OracleDbType.NVarchar2)).Value = sAmbiente;
            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet listadoRecargasCombos(string codigoEntidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_LISTADO_RECARGAS_COMBOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigoEntidad", OracleDbType.NVarchar2)).Value = codigoEntidad;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet P_PUNTO_RECAUDACION_VENTANILLA_PAGO_AGIL(string codigoSucursal, string codigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_PUNTO_RECAUDACION_PAGO_AGIL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ObtenerServiciosRegistroCivil(string codigo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_OBTIENE_SERVICIOS_REGISTRO_CIVIL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = codigo;            

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

    }
}
