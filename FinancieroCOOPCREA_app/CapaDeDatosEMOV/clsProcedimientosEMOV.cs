using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Diagnostics;

namespace CapaDeDatosEMOV
{
    public class clsProcedimientosEMOV : clsConectar
    {
        public clsProcedimientosEMOV(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarCredenciales(string sCodigoIP, string sAmbiente, string sPlataforma, string sCodigoSucursal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_OBTENER_CREDENCIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
            myCMD.Parameters.Add(new OracleParameter("pn_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
            myCMD.Parameters.Add(new OracleParameter("pv_plaraforma", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_MENSAJES_ERROR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**10/11/2020
        //*******************EMOV/EMOV_Recaudacion.aspx
        public DataSet CargarTipoBusqueda(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_TIPO_BUSQUEDA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**10/11/2020
        //*******************EMOV/EMOV_Recaudacion.aspx
        public DataSet SecuenciaConsulta(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_SEQ_INFO_CONSULTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //10/11/2020
        //******EMOV/EMOV_Recaudacion.aspx
        public Boolean GuardarConsultaRecaudacion(string sSecuencialConsulta, string sCodigoUsuario,
                                                  DataTable dt, DataTable dtCab, DataTable dtDet, out string sPVError, out string sError)
        {
            int aux = 1;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";

            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_RECAUDACION_EMOV.P_GRABAR_SDTDATOS";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pv_nombre1", OracleDbType.NVarchar2)).Value = dt.Rows[i]["nombre1"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_nombre2", OracleDbType.NVarchar2)).Value = dt.Rows[i]["nombre2"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = dt.Rows[i]["total"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuencialConsulta;
                    myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramter2.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                    if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    aux++;
                }

                if (dtCab != null)
                {
                    aux = 1;

                    for (int i = 0; i < dtCab.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_RECAUDACION_EMOV.P_GRABAR_SDTCABSERV";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = dtCab.Rows[i]["codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_rubro", OracleDbType.NVarchar2)).Value = dtCab.Rows[i]["rubro"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_descrip", OracleDbType.NVarchar2)).Value = dtCab.Rows[i]["desccrip"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = dtCab.Rows[i]["total"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuencialConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }


                if (dtDet != null)
                {
                    aux = 1;
                    for (int i = 0; i < dtDet.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_RECAUDACION_EMOV.P_GRABAR_SDTDETSERV";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_rubro", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["rubro"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_descrip", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["descrip"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["fecha"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = dtDet.Rows[i]["valor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_iva", OracleDbType.Decimal)).Value = dtDet.Rows[i]["iva"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = dtDet.Rows[i]["total"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_refere", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["refere"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_item", OracleDbType.Decimal)).Value = dtDet.Rows[i]["item"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_otros", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["otros"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_placa", OracleDbType.NVarchar2)).Value = dtDet.Rows[i]["placa"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuencialConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception : " + ex.Message + " linea: " + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //10/11/2020
        //***EMOV/EMOV_Recaudacion.aspx
        public DataSet DatosConsulta(string sTipoBusqueda, string sSecuenciaConsulta, string sRubro, string sNumeroIdentificacion, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_DATOS_CONSULTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuenciaConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_rubro", OracleDbType.NVarchar2)).Value = sRubro;
            myCMD.Parameters.Add(new OracleParameter("pv_mcli_numero_id", OracleDbType.NVarchar2)).Value = sNumeroIdentificacion;

            myCMD.Parameters.Add("c_sdtdatos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_sdtcabserv", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_sdtdetserv", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**10/11/2020
        //****EMOV/EMOV_Recaudacion.aspx
        public DataSet DatosIVA(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_DATOS_IVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**20/11/2020
        //*******************EMOV/EMOV_Recaudacion.aspx
        public DataSet SecuenciaPago(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_SEQ_PAGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***23/11/2020
        //****EMOV/EMOV_Recaudacion.aspx
        public Boolean GuardarPagoEMOV(string sAccion, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal, string sCodigoAgencia,
                                      string sCodigoProductoTN, string sCodigoTransaccionTN, string sCodigoConceptoTN, string sCuentaBancos, string sNumeroCuenta,
                                      string sIdentificacion, string sNumeroComprobante, string sValorEfectivo, string sValorCheque, string sObservaciones, string sNombreMaquina,
                                      string sCodigoUsuario, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa, DataTable dtDinero, DataTable dtSeries,
                                      string sValorTransaCodDesglose, out string sDevFechaTN, out string sDevConcepTN, out string sDevNumeTransaccionTN,

                                      //----TRANSACCION COMISION--
                                      string sCodigoOTTransaccionesOT, string sCodigoConceptoOT, string sCuentaBancosOT, string sNumeroComprobanteOT, string sValorEfectivoOT,
                                      string sValorChequeOT, string sObservacionesOT, string sCodigoSucursalDestinoOT, string sCodTransaOTElimina,
                                      DataTable dtDineroOT, out string sDevFechaOT, out string sDevNumeTransaccionOT,

                                      //----DATOS WEB SERVICES PAGO
                                      string sUrl, string sParametrosJSON, out string sCodigoError, out string sMensajeError,

                                      //----DATOS TRANSACCIONES
                                      string sSecuenciaPago, string sReferencia, string sTipoIdentificacion, string sIndentificacion, string sEsSocio,
                                      string sCodigoSocio, string sNombres, string sApellidos, string sTelefono, string sCelular, string sEmail, string sDireccion,
                                      string sTotalRubros, string sComision, string sTotalPagar, string sPlataforma, string sSecuenciaConsulta,DataTable dsRubros,
                                      string aObservacionesAnula, string sCodigoIP, string sTipoPago, string sNombreTitular, string sNumerotarjeta, string sCvv,
                                      string sFechaExpiracion, string sValorVaucher, string sValorTarjetaCredito, string sConsumidorFinal,

                                      //----DATOS CONTABILIZACION TARJETAS DE CREDITO
                                      string sCodigoActividadFinanciera, string sCodigoProductoConta, string sCodigoProcContable, string sCodigoTransaccionConta,
                                      string sCodigoConceptoConta, string sCodigoSucElaboraConta, string sCodigoSucOfiPertSocioConta, string sFechaConta, string sCodigoRubro,

                                      //----DATOS ANULACION TARJETA
                                      string sCodigoOtTransaAnula, string sCodigoConceptoOtAnula,

                                      //---DATOS USUARIO TRANSACCION ANULACION
                                      string sCodigoUsuarioTransaccion, string sCodigoSucursalTransaccion, string sCodigoAgenciaTransaccion,
                                      out string sPVError, out string sError)
        {
            Boolean r = false;
            Decimal sDecimal;
            sDevFechaTN = "";
            sDevConcepTN = "";
            sDevNumeTransaccionTN = "";
            sDevFechaOT = "";
            sDevNumeTransaccionOT = "";
            string sCuentaContable = "", sCodigoUsuarioTRX, sCodigoSucursalTRX, sCodigoAgenciaTRX;

            sCodigoError = ""; sMensajeError = "";

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                //--TIPO PAGO
                //--E = EFECTIVO
                //--T = TARJETA DE CREDITO
                if (sTipoPago == "E")
                {
                    if (sAccion == "GRABAR")
                    {
                        sCodigoUsuarioTRX = sCodigoUsuario;
                        sCodigoSucursalTRX = sCodigoSucursal;
                        sCodigoAgenciaTRX = sCodigoAgencia;
                    }
                    else
                    {
                        sCodigoUsuarioTRX = sCodigoUsuarioTransaccion;
                        sCodigoSucursalTRX = sCodigoSucursalTransaccion;
                        sCodigoAgenciaTRX = sCodigoAgenciaTransaccion;
                    }

                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursalTRX;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgenciaTRX;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProductoTN;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccionTN;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConceptoTN;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuarioTRX;//--Este usuario es se guarda dependiendo de tipo de proceso GRABAR REVERSO

                    myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                    myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

                    OracleParameter paramter0 = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
                    paramter0.Direction = ParameterDirection.Output;

                    OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);

                    paramter1.Direction = ParameterDirection.Output;
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);

                    paramter2.Direction = ParameterDirection.Output;
                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);

                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sDevFechaTN = paramter0.Value.ToString();

                    sDevConcepTN = Convert.ToString(paramter1.Value);

                    sDevNumeTransaccionTN = Convert.ToString(paramter2.Value);

                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    if (dtDinero != null)
                    {
                        for (int i = 0; i < dtDinero.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProductoTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccionTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConceptoTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;

                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramter2.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }

                    if (dtSeries != null)
                    {
                        for (int i = 0; i < dtSeries.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_SERIES_BILLETES";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtSeries.Rows[i]["Pn_codigo_Desglose"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProductoTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccionTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConceptoTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;
                            myCMD.Parameters.Add(new OracleParameter("pv_serie_billete", OracleDbType.NVarchar2, 200)).Value = dtSeries.Rows[i]["pv_serie_billete"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_val_transa_cod_desg", OracleDbType.Decimal)).Value = sValorTransaCodDesglose;

                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramter2.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                }
                //*****************************************************************************
                //***************GUARDAR TRANSACCIONES OT PARA LA COMISION*******************

                if (sAccion == "GRABAR") //--GRABAR, REVERSO
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ot_Transaccion", OracleDbType.Decimal)).Value = sCodigoOTTransaccionesOT;//34
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot", OracleDbType.Decimal)).Value = sCodigoConceptoOT;//00
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancosOT;//N
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobanteOT;//COD TRAN EMPRESA ELECTRICA
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivoOT, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorChequeOT, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservacionesOT;//NUMCONTRATO NOM PERSONA
                    myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_destino", OracleDbType.Decimal)).Value = sCodigoSucursalDestinoOT;

                    myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                    OracleParameter paramter0OT = myCMD.Parameters.Add("Pd_fecha_transaccion", OracleDbType.Date);
                    paramter0OT.Direction = ParameterDirection.Output;

                    OracleParameter paramter1OT = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
                    paramter1OT.Direction = ParameterDirection.Output;

                    OracleParameter paramter2OT = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramter2OT.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sDevFechaOT = Convert.ToString(paramter0OT.Value);

                    sDevNumeTransaccionOT = Convert.ToString(paramter1OT.Value);

                    sPVError = paramter2OT.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2OT.Value.ToString();

                    if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
                    {
                        if (dtDineroOT != null)
                            for (int i = 0; i < dtDinero.Rows.Count; i++)
                            {
                                myCMD = new OracleCommand();
                                myCMD.Transaction = myTrans;
                                myCMD.Connection = cn;
                                myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECT_OT";
                                myCMD.CommandType = CommandType.StoredProcedure;
                                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccionOT;

                                paramter2OT = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                                paramter2OT.Direction = ParameterDirection.Output;

                                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                                sPVError = paramter2OT.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2OT.Value.ToString();
                                if (!r || sPVError.Trim().Length != 0)
                                {
                                    if (sError.Length != 0)
                                    {
                                        sError = "ERROR : DESGLOSE_EFECT_OT <br>" + sError;
                                    }
                                    if (sPVError.Length != 0)
                                    {
                                        sPVError = "MENSAJE BD : DESGLOSE_EFECT_OT <br>" + sPVError;
                                    }
                                    myTrans.Rollback();
                                    cn.Close();
                                    return r;
                                }
                            }
                    }
                    else
                    {
                        if (sError.Length != 0)
                        {
                            sError = "ERROR : OT COMISIÓN <br>" + sError;
                        }
                        if (sPVError.Length != 0)
                        {
                            sPVError = "MENSAJE BD : OT COMISIÓN <br>" + sPVError;
                        }

                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sDevNumeTransaccionOT = "0";

                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "P_BORRAR_OTRA_TRANSA";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_cod_OT_Transa", OracleDbType.NVarchar2, 200)).Value = sCodTransaOTElimina;

                    OracleParameter paramter2EliminaComi = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramter2EliminaComi.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter2EliminaComi.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2EliminaComi.Value.ToString();

                    if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    if (sTipoPago == "T")
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_RECAUDACION_EMOV.P_ELIM_RECAU_EMOV";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sCodigoOtTransaAnula;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto_ot", OracleDbType.Decimal)).Value = sCodigoConceptoOtAnula;

                        OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
                //**************************FIN INGRESO TRANSACCIONES OT*****************************
                //***************************************************************************************


                //************GUARDAR DATOS TRANSACCIONES******
                if (sTipoPago == "T")
                    sDevNumeTransaccionTN = sSecuenciaPago;

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_RECAUDACION_EMOV.P_GRABAR_TRANSA_RECAUDACION";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = sTipoIdentificacion;
                myCMD.Parameters.Add(new OracleParameter("pv_identificacion", OracleDbType.NVarchar2)).Value = sIndentificacion;
                myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2)).Value = sEsSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombres;
                myCMD.Parameters.Add(new OracleParameter("pv_apellidos", OracleDbType.NVarchar2)).Value = sApellidos;
                myCMD.Parameters.Add(new OracleParameter("pv_telefono", OracleDbType.NVarchar2)).Value = sTelefono;
                myCMD.Parameters.Add(new OracleParameter("pv_celular", OracleDbType.NVarchar2)).Value = sCelular;
                myCMD.Parameters.Add(new OracleParameter("pv_e_mail", OracleDbType.NVarchar2)).Value = sEmail;
                myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = sDireccion;
                myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = Decimal.TryParse(sTotalRubros, out sDecimal) ? sDecimal : 0;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = Decimal.TryParse(sComision, out sDecimal) ? sDecimal : 0;
                myCMD.Parameters.Add(new OracleParameter("pn_total_pagar", OracleDbType.Decimal)).Value = Decimal.TryParse(sTotalPagar, out sDecimal) ? sDecimal : 0;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sDevNumeTransaccionOT.Trim().Length == 0 ? "0" : sDevNumeTransaccionOT;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2, 1000)).Value = sPlataforma;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuenciaConsulta;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones_anula", OracleDbType.NVarchar2, 500)).Value = aObservacionesAnula;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_nc", OracleDbType.Decimal)).Value = "0";

                OracleParameter paramterErrorTransa = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterErrorTransa.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pv_tipo_pago", OracleDbType.NVarchar2)).Value = sTipoPago;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_titular_tarjeta", OracleDbType.NVarchar2)).Value = sNombreTitular;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = sNumerotarjeta;
                myCMD.Parameters.Add(new OracleParameter("pn_cvv", OracleDbType.Decimal)).Value = sCvv;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_expiracion", OracleDbType.NVarchar2)).Value = sFechaExpiracion;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_vauche", OracleDbType.Decimal)).Value = sValorVaucher;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_tarjeta_credito", OracleDbType.Decimal)).Value = sValorTarjetaCredito;
                myCMD.Parameters.Add(new OracleParameter("pv_consumidor_final", OracleDbType.NVarchar2)).Value = sConsumidorFinal;
                
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorTransa.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTransa.Value.ToString();
                if (!r || sError.Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //************FIN GUARDAR DATOS TRANSACCIONES******

                //****GUARDAR RUBROS***
                if (dsRubros != null)
                {
                    int aux = 1;
                    for (int i = 0; i < dsRubros.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_RECAUDACION_EMOV.P_GRABAR_TRANSA_DETALLE";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_secuencia_pago"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_secuencia_consulta"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_rubro", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_rubro"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
                        myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
                        myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_total_rubros"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;
                        myCMD.Parameters.Add(new OracleParameter("pv_identificacion", OracleDbType.NVarchar2)).Value = sIndentificacion;
                        myCMD.Parameters.Add(new OracleParameter("pv_descripcion_rubro", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_descripcion_rubro"].ToString();

                        OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;

                        myCMD.Parameters.Add(new OracleParameter("pv_placa", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_placa"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_valor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_cantidad"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_total"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_pago", OracleDbType.NVarchar2)).Value = sTipoPago;
                        
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }
                //****FIN GUARDAR RUBROS

                if (sTipoPago == "T" && sAccion == "GRABAR")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "P_CONTABILIZA_PROCESO";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActividadFinanciera;//--1
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProductoConta;//--0
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;//--1
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;//--
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proc_contable", OracleDbType.Decimal)).Value = sCodigoProcContable;//--
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccionConta;//--
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodigoConceptoConta;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal_conta", OracleDbType.Decimal)).Value = sCodigoSucursal;//--0
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_suc_ofi_elabora", OracleDbType.Decimal)).Value = sCodigoSucElaboraConta;//--0
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_suc_ofi_pert_socio", OracleDbType.Decimal)).Value = sCodigoSucOfiPertSocioConta;//--0
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_contabiliza", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaConta).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movimiento", OracleDbType.Decimal)).Value = sSecuenciaPago;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_rubro", OracleDbType.Decimal)).Value = sCodigoRubro;
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor_contabiliza", OracleDbType.Decimal)).Value = sValorTarjetaCredito;
                    
                    OracleParameter paramterErrorConta = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterErrorConta.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterErrorConta.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorConta.Value.ToString();
                    if (!r || sError.Length != 0 || sPVError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                //*****CONSUMO DEL WEB SERVICES DEL MUNICIPIO
                (new clsWSEMOV()).WSPago(sUrl, sParametrosJSON, out sCodigoError, out sMensajeError);
                if (sMensajeError.Length == 0)
                {
                    if (sCodigoError == "E000")
                    {
                        myTrans.Commit();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //*****
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + sError + sPVError + " s1 " + sSecuenciaPago + " cs " + sCodigoSocio + " tn " + sDevNumeTransaccionTN + " ot " + sDevNumeTransaccionOT + " sc " + sSecuenciaConsulta + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //**24/11/2020
        //*******************EMOV/EMOV_Recaudacion.aspx
        public DataSet ListaTransaccionesUsuarios(string sCodigoUsuario, string sCodigoIP, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_LISTA_TRANSA_USUARIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TOTAL_RECAU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        
        //**25/11/2020
        //*******************EMOV/EMOV_Recaudacion.aspx
        public DataSet DetalleTransaccion(string sTipoBusqueda, string sSecuenciaConsulta, string sSecuenciaPago, string sRubro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_DATOS_TRANSACCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuenciaConsulta;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
            myCMD.Parameters.Add(new OracleParameter("pv_rubro", OracleDbType.NVarchar2)).Value = sRubro;

            myCMD.Parameters.Add("c_sdtdatos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_sdtcabserv", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_sdtdetserv", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***08/12/2020
        //****EMOV/EMOV_Recaudacion.aspx
        public Boolean GuardarTramasPagos(string sSecuenciaConsulta, string sSecuenciaPago,string sJson, string sCodigoEmpresa, string sCodigoSucursal,
                                          string sCodigoAgencia,string sCodigoUsuario,string sNombreMaquina,string sTipoTrama,string sCodigo, 
                                          string sMensaje,string sDescripcionError, string sCodigoSocio,string sPlataforma, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_GRABAR_AUDI_TRAMAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuenciaConsulta;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
            myCMD.Parameters.Add(new OracleParameter("pc_json", OracleDbType.Clob)).Value = sJson;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2,20)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo", OracleDbType.NVarchar2, 20)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2, 1000)).Value = sMensaje;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 3000)).Value = sDescripcionError;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;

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

        //14/12/2020
        //****EMOV/EMOV_Recaudacion.aspx
        public Boolean GeneraTransacciones(string sCodEmpresa, string sCodSucursal, string sValTransa,
                                           string sHost, string sCodUsuario, string sCodigoIP, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_GENERA_TRANSA_EMOV", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Transaccion", OracleDbType.Decimal)).Value = sValTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
            
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_codigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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

        //04/01/2021
        //****EMOV/EMOV_Recaudacion.aspx
        public Boolean GenerarCierre(string sAccion, string sCodigoUsuario, string sCodigoEmpresa,
                                     string sCodigoSucursal, string sCodigoAgencia, string sCodigoMaquina, string sTotalRecaudacion, string sCodigoIP, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_CIERRE_RECAUDACION", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_recua", OracleDbType.Decimal)).Value = sTotalRecaudacion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
            
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_codigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }

        //20/01/2021
        //****EMOV/EMOV_Recaudacion.aspx
        public Boolean ActualizarDatosSocio(string sCodigoSocio, string sActTelefono, string sNumerotelefono, string sDireccion, string sActCelular,
                                            string sNumeroCelular, string sActEmail, string sEmail, string sCodigoUsuario,string sCodigoSucursal,
                                            string sTerminal, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("P_ACTUALIZA_DATOS_SOCIO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_act_telefono", OracleDbType.NVarchar2)).Value = sActTelefono;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_telef", OracleDbType.NVarchar2)).Value = sNumerotelefono;
            myCMD.Parameters.Add(new OracleParameter("Pv_direcion", OracleDbType.NVarchar2)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_act_celular", OracleDbType.NVarchar2)).Value = sActCelular;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_ceular", OracleDbType.NVarchar2)).Value = sNumeroCelular;
            myCMD.Parameters.Add(new OracleParameter("Pv_act_email", OracleDbType.NVarchar2)).Value = sActEmail;
            myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_suursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pv_terminal", OracleDbType.NVarchar2)).Value = sTerminal;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Codigoerror", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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

        //**25/01/2021
        //*******************EMOV/EMOV_Recaudacion.aspx
        public DataSet ListaRubrosManuales(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_LISTA_RUBROS_MANUALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
           
            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**27/01/2021
        //*******************EMOV/EMOV_Recaudacion.aspx
        public DataSet DetalleRubrosManuales(string sSecuenciaPago, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_DETALLE_RUBROS_MANUALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**07/04/2021
        //*******************EMOV/MOV_RegistroPagos.aspx
        public DataSet ListaUsuarios(string sCodigoAgencia, string sCodigioSucursal, string sCodigoEmpresa, string sCodigoRol, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_USUARIOS_AGENCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigioSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**07/04/2021
        //*******************EMOV/MOV_RegistroPagos.aspx
        public DataSet ListaPagosUsuarios(string sCodigoUsuario, string sCodigioSucursal, string sCodigoEmpresa, string sCodigoRol, string sTipoBusqueda, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMOV.P_PAGOS_USUARIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigioSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            
            myCMD.Parameters.Add("C_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
