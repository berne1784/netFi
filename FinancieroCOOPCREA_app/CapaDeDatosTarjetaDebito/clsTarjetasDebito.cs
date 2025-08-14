using System;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Diagnostics;

namespace CapaDeDatosTarjetaDebito
{
    public class clsTarjetasDebito : clsConectar
    {
        public clsTarjetasDebito(objGeneral obj)
    : base(obj)
        { }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        public DataSet DatosSociosTarjetas(string sNombre, string sCedula, string sCodigo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_DEBITO.P_BUSCA_TARJETAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2)).Value   = sNombre;
            myCMD.Parameters.Add(new OracleParameter("PV_CEDULA", OracleDbType.NVarchar2)).Value    = sCedula;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO", OracleDbType.NVarchar2)).Value    = sCodigo;

            myCMD.Parameters.Add("C_SOCIOS_TARJETAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet CargaP_DATOS_SOCIO(string sCodigoEmpresa, string sNumTarjeta, string sCodigoUsuario,
                                    out string sNotificacion, out string sEstadoNot, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_DEBITO.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_TARJETA", OracleDbType.NVarchar2, 200)).Value = sNumTarjeta;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            OracleParameter paramter1 = myCMD.Parameters.Add("PN_NOTIFICACION", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("PN_ESTADO", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_NOTIF_RECIBIDAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sNotificacion = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sEstadoNot = paramter2.Value.ToString();
            return dt;
        }


        public Boolean GrabarP_GRABAR_NOTIFICACION(string sNumTarjeta, string sCodigoEmpresa, string sValor, string sObservaciones, string sCodigoUsuario,
                                                   string sEstado, string sTipoNot, string sFechaCompPago, out string sNumNotif, out string sPVError, out string sError)
        {
            Decimal sDecimal;

            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TARJETAS_DEBITO.P_GRABAR_NOTIFICACION";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_TARJETA", OracleDbType.NVarchar2, 30)).Value = sNumTarjeta;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_NOTIFICA", OracleDbType.NVarchar2, 200)).Value = sTipoNot;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValor, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_OBSERVACIONES_E", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_ESTADO", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("PN_FECHACOMP_PAGO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCompPago).ToString("dd/MM/yyyy")));

            OracleParameter paramter2 = myCMD.Parameters.Add("PN_NUMERO_NOTIFICACION", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("PV_ERROR ", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sNumNotif = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            sPVError = Convert.ToString(paramter3.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter3.Value);

            if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }


        public DataSet CargaP_DATOS_CUADRE(string sCodigoUsuario, string sFechaInicio, string sFechaFin, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_DEBITO.P_DATOS_CUADRE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INICIO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicio).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add("C_REPORTE_CUADRE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }


        //***10/05/2021
        //****TarjetasCredito/TCAvancesTarjetas.aspx
        public Boolean ActualizarAvances(string sAccion, string sID, string sNumeroAutorizacion, string sNumAutoAnula, out string sPVError, out string sError)
        {
            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_ACTUALIZA_AVANCES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = sID;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = sNumeroAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pv_num_auto_modifica", OracleDbType.NVarchar2)).Value = sNumAutoAnula;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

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
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        public DataSet ObtenerSaldoDisponible(string numeroCuenta, out string error, int codigoProducto = 1)
        {
            error = "";
            var myCmd = new OracleCommand(@"select cuen_saldo_disp as SALDO_DISPONIBLE
            from capta_cuentas_socios
            where codigo_producto = :CODIGO_PRODUCTO
            and cuen_numero_cuenta = :NUMERO_CUENTA
            and rownum = 1 
            ");
            myCmd.CommandType = CommandType.Text;
            myCmd.Connection = cn;
            myCmd.Parameters.Add("CODIGO_PRODUCTO", OracleDbType.Int16).Value = codigoProducto;
            myCmd.Parameters.Add("NUMERO_CUENTA", OracleDbType.Varchar2).Value = numeroCuenta;
            return DevolverDatasetFunciones(myCmd, out error);
        }
        
        /// <summary>
        /// Datos de la tarjeta en un dataset para mostrarse en gridview
        /// </summary>
        /// <param name="cedula">Cedula a buscar desde 4 caracteres</param>
        /// <param name="error">Error que se genera en la ejecución</param>
        /// <returns>Dataset con los datos de la tarjeta</returns>
        public DataSet CargarDatosTarjetaConDeuda(string cedula, out string error)
        {
            var myCmd = new OracleCommand("COOPCREA.PK_TARJETAS_DEBITO.LISTADO_TARJETAS_CON_DEUDA", cn);
            myCmd.CommandType = CommandType.StoredProcedure;
            myCmd.Parameters.Add(new OracleParameter("PV_IDENTIFICACION", OracleDbType.NVarchar2)).Value = cedula;
            myCmd.Parameters.Add("C_TARJETAS_DEUDA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCmd, out error);
        }
        
        /// <summary>
        /// Ejecuta el pago de renovación único
        /// </summary>
        /// <param name="codigoUsuario">Codigo del usuario</param>
        /// <param name="numeroCuenta">Numero de cuenta</param>
        /// <param name="tarjetaFormateada">Tarjeta formateada</param>
        /// <param name="idCliente">Id del cliente</param>
        /// <param name="actualizarAlFinal">Indica si se debe actualizar al final</param>
        /// <param name="error">Error que se genera en la ejecución</param>
        public bool EjecutarPagoRenovacionUnico(string codigoUsuario, string numeroCuenta, string tarjetaFormateada, string idCliente, string codigoMaquina, bool actualizarAlFinal, out string error)
        {
            error = "";
            cn.Open();
            var transaction = cn.BeginTransaction();

            try
            {
                var myCmd = new OracleCommand("COOPCREA.PK_TARJETAS_DEBITO.P_GENERA_PAGOS_RENOVACION_TARJDEB_UNICO");
                myCmd.Transaction = transaction;
                myCmd.Connection = cn;
                myCmd.CommandType = CommandType.StoredProcedure;
                myCmd.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = "1";
                myCmd.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = codigoUsuario;
                myCmd.Parameters.Add(new OracleParameter("PV_NUMERO_CUENTA", OracleDbType.Varchar2)).Value = numeroCuenta;
                myCmd.Parameters.Add(new OracleParameter("PV_TARJETA_FORMATEADA", OracleDbType.Varchar2)).Value = tarjetaFormateada;
                myCmd.Parameters.Add(new OracleParameter("PV_ID_CLIENTE", OracleDbType.Varchar2)).Value = idCliente;
                myCmd.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.Varchar2)).Value = codigoMaquina;
                myCmd.Parameters.Add(new OracleParameter("PB_ACTUALIZAR_AL_FINAL", OracleDbType.Boolean)).Value = actualizarAlFinal;
                var errorParameter = myCmd.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                errorParameter.Direction = ParameterDirection.Output;

                var resultado = GrabarActualizarEliminarTransaccion(myCmd, out error);
                error = errorParameter.Value.ToString().ToUpper().Equals("NULL") ? "" : errorParameter.Value.ToString().Trim();

                if (!resultado || !string.IsNullOrEmpty(error)) throw new Exception(error);
                
                // Funciona procedimiento
                transaction.Commit();
                return true;

            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                error = ex.Message;
                return false;
            }
            finally
            {
                if (cn.State == ConnectionState.Open)
                {
                    cn.Close();
                }
            }
        }

    }
}
