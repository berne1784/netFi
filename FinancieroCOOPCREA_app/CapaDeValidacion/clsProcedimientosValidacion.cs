using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace CapaDeValidacion
{
    public class clsProcedimientosValidacion : clsConectar
    {
        public clsProcedimientosValidacion(objGeneral obj)
            : base(obj)
        { }

        public Boolean ValidaRUC_ID(string sNumID, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VALIDACIONES.P_VALIDA_IDENTIFICACION_SIS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumID;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }

        //***16/06/2020
        //****
        public Boolean GuardarAudiSistema(string sCodigoOpcion, string sNombreforma, string sDescripcionError, string sMensajeError, string sCodigoUsuario,
                                                 string sCodigoEmpresa,string sCodigoSucursal, string sCodigoAgencia, string sNombreMaquina,
                                                 out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ACCESOS.P_GUARDA_AUDITORIA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_forma", OracleDbType.NVarchar2)).Value = sNombreforma;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion_error", OracleDbType.NVarchar2, 200)).Value = sDescripcionError;
            myCMD.Parameters.Add(new OracleParameter("pc_mensaje_error", OracleDbType.Clob)).Value = sMensajeError;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
            
            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //**11/02/2022
        public DataSet enviaSMS(string sCodigoSocio,string sNumeroCelular, string sMensaje, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_ENVIA_MENSAJES_SMS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_celular", OracleDbType.NVarchar2)).Value = sNumeroCelular;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje_celular", OracleDbType.NVarchar2)).Value = sMensaje;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***27/04/2022
        //****
        public Boolean guardaErroresSistema(string sCodigoOpcion, string sNombreforma, string sReferencia, string sCodigoSocio, string sTipoError, string sMensajeError,
                                            string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sNombreMaquina,
                                            out string sCodigoErrorOUT,out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("P_GUARDA_ERRORES_SISTEMA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_forma", OracleDbType.NVarchar2)).Value = sNombreforma;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2, 200)).Value = sReferencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_error", OracleDbType.NVarchar2)).Value = sTipoError;
            myCMD.Parameters.Add(new OracleParameter("pc_mensaje_error", OracleDbType.Clob)).Value = sMensajeError;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;

            OracleParameter paramterCodigoError = myCMD.Parameters.Add("pn_codigo_error", OracleDbType.Decimal);
            paramterCodigoError.Direction = ParameterDirection.Output;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoErrorOUT = paramterCodigoError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoError.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //***06/10/2022
        //****
        public Boolean guardaAuditoriaProcesos(string codigoUsuario, string cuenNumeroCuenta, string codigoProducto, string codigoMaquina, string codigoSocio, 
                                               string codigoSucursal, string codigoOpcion, string referencia, string proceso, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("P_GUARDA_AUDITORIA_PROCESOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = cuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal, 200)).Value = codigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = codigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = codigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2, 200)).Value = referencia;
            myCMD.Parameters.Add(new OracleParameter("pv_proceso", OracleDbType.NVarchar2, 200)).Value = proceso;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //**10/04/2023
        public DataSet muestraMensajes(string codigoEmpresa, string codigoSocio, string cedulaSocio, out string outMensaje, out string outConitua, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_MUESTRA_MENSAJES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.NVarchar2)).Value = cedulaSocio;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensajeria", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterContinua = myCMD.Parameters.Add("Pv_continua", OracleDbType.NVarchar2, 5000);
            paramterContinua.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            outMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            outConitua = paramterContinua.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterContinua.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**25/10/2023
        public DataSet verificaSociosVinculado(string codigoSocio, out string vinculado, out string tipoVinculado, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_VALIDA_SOCIO_VINCULADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            OracleParameter paramterVinculado = myCMD.Parameters.Add("pv_vinculado", OracleDbType.NVarchar2, 5000);
            paramterVinculado.Direction = ParameterDirection.Output;

            OracleParameter paramterTipoVin = myCMD.Parameters.Add("pv_tipo_vinculado", OracleDbType.NVarchar2, 5000);
            paramterTipoVin.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            vinculado = paramterVinculado.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterVinculado.Value.ToString();
            tipoVinculado = paramterTipoVin.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterTipoVin.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
