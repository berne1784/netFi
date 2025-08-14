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
using CapaDeDatosEmpElecAzogues;
using CapaWebService;

namespace CapaDeDatosReversoInstituciones
{
    public class clsReversoInstituciones : clsConectar
    {
        public clsReversoInstituciones(objGeneral obj)
            : base(obj)
        { }

        //---07/07/2021
        //---ReversoRecaudaciones/RevRecaudaciones.aspx
        public DataSet ListaTransaEmpElec(string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoRol, string sTipoBusqueda, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REVERSO_INSTITUCIONES.P_LIST_TRANSA_EMP_ELEC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 100)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 100)).Value = sTipoBusqueda;

            OracleParameter parameterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //---07/07/2021
        //---ReversoRecaudaciones/RevRecaudaciones.aspx
        public Boolean GuardarAudiTramas(string sCodigoSocio, string sPlataforma, string sCodigoMovimiento, string sCodigoMoviOT,
                                         string sCodigoMoviNC, string sCodigoIP, string sCodigoContrato, string sValor, string sComision, string sTipoTrama,
                                         string sTipo, string sIden, string sNumero, string sMensaje, string sLogNO, string sLogMsgNO, string sMensajeV1,
                                         string sMensajeV2, string sMensajeV3, string sMensajeV4, string sParametro, string sROW, string sField, string sSistema,
                                         string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sCodigoUsuario, string sNombreMaquina,
                                         string sTipoError, string sPCError, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_GUARDA_TRAMAS_AUDI", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2, 200)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sCodigoMoviOT;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_nc", OracleDbType.Decimal)).Value = sCodigoMoviNC;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_ip", OracleDbType.NVarchar2, 200)).Value = sCodigoIP;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_contrato", OracleDbType.NVarchar2, 200)).Value = sCodigoContrato;
            myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = sValor;
            myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("pv_ident", OracleDbType.NVarchar2, 200)).Value = sIden;
            myCMD.Parameters.Add(new OracleParameter("pv_numero", OracleDbType.NVarchar2, 200)).Value = sNumero;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2, 200)).Value = sMensaje;
            myCMD.Parameters.Add(new OracleParameter("pv_logo_no", OracleDbType.NVarchar2, 200)).Value = sLogNO;
            myCMD.Parameters.Add(new OracleParameter("pv_log_msg_no", OracleDbType.NVarchar2, 200)).Value = sLogMsgNO;
            myCMD.Parameters.Add(new OracleParameter("pv_message_v1", OracleDbType.NVarchar2, 200)).Value = sMensajeV1;
            myCMD.Parameters.Add(new OracleParameter("pv_message_v2", OracleDbType.NVarchar2, 200)).Value = sMensajeV2;
            myCMD.Parameters.Add(new OracleParameter("pv_message_v3", OracleDbType.NVarchar2, 200)).Value = sMensajeV3;
            myCMD.Parameters.Add(new OracleParameter("pv_message_v4", OracleDbType.NVarchar2, 200)).Value = sMensajeV4;
            myCMD.Parameters.Add(new OracleParameter("pv_parametro", OracleDbType.NVarchar2, 200)).Value = sParametro;
            myCMD.Parameters.Add(new OracleParameter("pv_s_row", OracleDbType.NVarchar2, 200)).Value = sROW;
            myCMD.Parameters.Add(new OracleParameter("pv_field", OracleDbType.NVarchar2, 200)).Value = sField;
            myCMD.Parameters.Add(new OracleParameter("pv_sistema", OracleDbType.NVarchar2, 200)).Value = sSistema;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_error", OracleDbType.NVarchar2, 200)).Value = sTipoError;
            myCMD.Parameters.Add(new OracleParameter("pc_error", OracleDbType.Clob)).Value = sPCError;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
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

        public Boolean AnularRecaudacion(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal,
                                        string sCodigoAgencia, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                        string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                        string sValorEfectivo, string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                        DataTable dtDinero, string sCodBanco, string sCodEfectiviza, string sNumCheque, string sNumCuentaCheque,
                                        string sC, out string sDevNumeTransaccion,

                                        //*******************PARAMETROS PARA EL INGRESO DEL SRP**************************************
                                        string sAccionSRP, string sCodContratoSRP, string sCodIPSRP, string sCodTransaIPSRP,
                                        string sEstadoSRP, string sCodMoviEliminaSRP, string sCodSocioSRP,
                                        //******************************************************************************************


                                        //**********************PARAMETROS PARA EL INGRESO DE PAGO EN EFECTIVO EN LA EMPRESA ELECTRICA***************************
                                        string sUserEMELEC, string sPasswordEMELEC, string sIdenEMELEC, DateTime dFechaActualEMELEC, string sCodCajaEMELEC,
                                        string sCodEmpresaEMELEC, string TransaIdenEMELEC,
                                        out string Tipo, out string Ident, out string NumeroEMELEC, out string MensajeErroEMELEC, out string Logo_no,
                                        out string Log_msg_no, out string Message_v1, out string Message_v2, out string Message_v3, out string Message_v4,
                                        out string Parametro, out string sROW, out string Field, out string Sistema,
                                        //******************************************************************************************

                                        //**************PARAMENTROS PAR ELIMINAR Y ANULAR LA TRNASACCION***********************************
                                        string sCodTransaOTElimina,
                                        //*************************************************************************************************

                                        //***************************PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                        DataTable dtSeries, string sValorTransaCodDesglose, string sNombrePersonaRealizaTransa, string sCedulaPersonaRealizaTransa,

                                        //---PARAMETROS DE ANULACION--
                                        string sTotalRubros, string sComision, string sTotalAnulacion, string sCodigoUsuarioAnula, string sCodigoSucursalAnula, string sCodigoAgenciaAnula,

                                        out string sPVError, out string sDevFecha, out string sDevConcep, out string sError)
        {
            clsEmpresaElectrica Datos = new clsEmpresaElectrica();

            Boolean r = false;
            Decimal sDecimal;

            string sCuentaContable = "";

            Tipo = ""; Ident = ""; NumeroEMELEC = ""; MensajeErroEMELEC = ""; Logo_no = "";
            Log_msg_no = ""; Message_v1 = ""; Message_v2 = ""; Message_v3 = ""; Message_v4 = "";
            Parametro = ""; sROW = ""; Field = ""; Sistema = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursalAnula;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgenciaAnula;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuarioAnula;

            myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

            myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);

            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);

            paramter3.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sDevFecha = paramter0.Value.ToString();

            sDevConcep = Convert.ToString(paramter1.Value);

            sDevNumeTransaccion = Convert.ToString(paramter2.Value);

            //sPVError = Convert.ToString(paramter3.Value);
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtDinero != null)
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
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        //sPVError = Convert.ToString(paramter2.Value);
                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            if (sError.Length != 0)
                            {
                                sError = "ERROR : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO <br>" + sError;
                            }
                            if (sPVError.Length != 0)
                            {
                                sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO <br>" + sPVError;
                            }
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                if (sC == "1")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = sCodBanco;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Efectiviza", OracleDbType.Decimal)).Value = sCodEfectiviza;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheque;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCuentaCheque;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                    paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    //sPVError = Convert.ToString(paramter2.Value);
                    sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        if (sError.Length != 0)
                        {
                            sError = "ERROR : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES <br>" + sError;
                        }
                        if (sPVError.Length != 0)
                        {
                            sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES <br>" + sPVError;
                        }

                        myTrans.Rollback();
                        cn.Close();
                        return r;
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
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("pv_serie_billete", OracleDbType.NVarchar2, 200)).Value = dtSeries.Rows[i]["pv_serie_billete"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_val_transa_cod_desg", OracleDbType.Decimal)).Value = sValorTransaCodDesglose;

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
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


                //---ELIMINA LAS TRANSACCIONES DE LA COMISION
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


                //*************************************************************************************
                //*************************INGRESO EN LAS TABLAS CAPTA SRP****************************

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SRP.P_TRANSACCIONES_RECAU_PUB";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccionSRP;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_cliente", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_contrato", OracleDbType.NVarchar2, 200)).Value = sCodContratoSRP;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ip", OracleDbType.Decimal)).Value = sCodIPSRP;//--**
                myCMD.Parameters.Add(new OracleParameter("Pn_valor", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_valor_comisio", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pv_porce_valor", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_proceso", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pv_forma_pago", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movi", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_transa_ip", OracleDbType.NVarchar2, 200)).Value = sCodTransaIPSRP;//--**
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2, 200)).Value = sEstadoSRP;//**
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Banco", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pv_Descrip_Banco", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pv_Num_Cuenta_Banco", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Pais", OracleDbType.NVarchar2, 200)).Value = "";

                myCMD.Parameters.Add(new OracleParameter("Pn_cuenta_ip", OracleDbType.Decimal)).Value = "-1";
                myCMD.Parameters.Add(new OracleParameter("Pn_cod_concep_ingre", OracleDbType.Decimal)).Value = "-1";
                myCMD.Parameters.Add(new OracleParameter("Pv_ref_num_recau", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pv_ref_texto_recau", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pn_valor_recau_ip", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_cod_movi_elimina", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodMoviEliminaSRP, out sDecimal) ? sDecimal : 0);//**
                myCMD.Parameters.Add(new OracleParameter("Pv_Grup_ID", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("Pv_Item_Text", OracleDbType.NVarchar2, 200)).Value = "";

                myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_activa", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_MEDIDOR", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION_SERVICIO", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_DIR_DIST_CANTON", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_VAL_CONSUMO_KWH", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_LECTURA_ACTUAL", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PV_CLIENTE_HORARIO", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_MESES_PENDIENTES", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_ENERGIA", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_SUBSIDIOS", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_COMERCIALIZACION", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_ALUMBRADO", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_TOT_SER_ELEC_ALUM_PUB", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_PENDIENTES", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_BOMBEROS", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_BASURA", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_TERCEROS", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_ELECTRICIDAD", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_PAGAR", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_COCC_ELEC", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_CALEN_AGUA", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_TARIFA_ELEC", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PN_MONTO_TARIFA_DIG", OracleDbType.Decimal)).Value = "0";

                myCMD.Parameters.Add(new OracleParameter("PV_ID_BENE", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_TELEFONO_BENE", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_BENE", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PV_E_MAIL_BENE", OracleDbType.NVarchar2, 200)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("PN_COD_SOCIO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodSocioSRP, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PV_SOCIO", OracleDbType.NVarchar2, 200)).Value = "";

                myCMD.Parameters.Add(new OracleParameter("PN_COD_TRANSA_OT_COMI", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_IDENTIFICACION", OracleDbType.NVarchar2, 2)).Value = "";

                OracleParameter paramter2SRP = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter2SRP.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2SRP.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2SRP.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    if (sError.Length != 0)
                    {
                        sError = "ERROR : PK_SRP.P_TRANSACCIONES_RECAU_PUB <br>" + sError;
                    }
                    if (sPVError.Length != 0)
                    {
                        sPVError = "MENSAJE BD : PK_SRP.P_TRANSACCIONES_RECAU_PUB <br>" + sPVError;
                    }

                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //**************************FIN INGRESO TABLAS SRP*****************************
                //***************************************************************************************

                //--GUARDA LOS DATOS DE LA ANULACION
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_REVERSO_INSTITUCIONES.GUARDA_ANULACION_PAGOS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodIPSRP;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2, 200)).Value = sCodContratoSRP;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_ip", OracleDbType.NVarchar2, 200)).Value = sCodTransaIPSRP;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodMoviEliminaSRP;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_anula", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = sTotalRubros;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
                myCMD.Parameters.Add(new OracleParameter("pn_total_anulacion", OracleDbType.Decimal)).Value = sTotalAnulacion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }



                //****************************************************************************************
                //****************************INGRESO EN LA EMPRESA ELECTRICA*******************************
                if (sEstadoSRP == "E")
                {
                    Datos.AnulaPago(sUserEMELEC, sPasswordEMELEC, sIdenEMELEC, dFechaActualEMELEC, sCodCajaEMELEC, sCodEmpresaEMELEC, TransaIdenEMELEC, dFechaActualEMELEC,
                                    out Tipo, out Ident, out NumeroEMELEC, out MensajeErroEMELEC, out Logo_no, out Log_msg_no, out Message_v1, out Message_v2, out Message_v3,
                                    out Message_v4, out Parametro, out sROW, out Field, out Sistema);
                    Tipo = Tipo.Substring(Tipo.Length - 1, 1);

                    if (Tipo != "S")
                    {
                        MensajeErroEMELEC = "MENSAJE : EMPRESA ELECTRICA ANULACIÓN DE PAGO <br>" + MensajeErroEMELEC;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                //**************************FIN INGRESO EN LA EMPRESA ELECTRICA********************************
                //***********************************************************************************************
            }
            else
            {
                if (sError.Length != 0)
                {
                    sError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <BR>" + sError;
                }
                if (sPVError.Length != 0)
                {
                    sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <BR>" + sPVError;
                }
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            //******************
            myTrans.Commit();
            cn.Close();
            return r;

        }

        //---07/07/2021
        //---ReversoRecaudaciones/RevRecaudaciones.aspx
        public DataSet ListaTransaMuniPucara(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sCodigoRol, string sTipoBusqueda, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REVERSO_INSTITUCIONES.P_RECAUDACION_DIARIA_PUCARA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 100)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 100)).Value = sTipoBusqueda;

            myCMD.Parameters.Add("C_RECAUDACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //---07/07/2021
        //---ReversoRecaudaciones/RevRecaudaciones.aspx
        public Boolean AnularPagoRecaudadoPucara(string sCodigoEmpresa, string sCodUsuarioTRX, string sNumPago, 
                                                 
                                                 //---DATOS ANULACION
                                                 string sCodIPSRP, string sReferencia, string sCodMoviEliminaSRP, string  sTotalRubros, string sComision, string sTotalAnulacion,
                                                 string sCodigoAgencia, string sCodigoSucursal, string sCodigoUsuario, string sMaquina, string sObservaciones,

                                                 out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RECAUDACION_MUNICIPIO.P_ANULACION_RECAUDACION_PUCARA";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuarioTRX;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPVError.Length == 0 && sError.Length == 0)
            {
                //--GUARDA LOS DATOS DE LA ANULACION
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_REVERSO_INSTITUCIONES.GUARDA_ANULACION_PAGOS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodIPSRP;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2, 200)).Value = sReferencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_ip", OracleDbType.NVarchar2, 200)).Value = sNumPago;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodMoviEliminaSRP;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_anula", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = sTotalRubros;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
                myCMD.Parameters.Add(new OracleParameter("pn_total_anulacion", OracleDbType.Decimal)).Value = sTotalAnulacion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
               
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

        //---07/07/2021
        //---ReversoRecaudaciones/RevRecaudaciones.aspx
        public DataSet ListaTransaMuniMacas(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sCodigoRol, string sTipoBusqueda, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REVERSO_INSTITUCIONES.P_RECAUDACION_DIARIA_MACAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 100)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 100)).Value = sTipoBusqueda;

            myCMD.Parameters.Add("C_RECAUDACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //---07/07/2021
        //---ReversoRecaudaciones/RevRecaudaciones.aspx
        public Boolean AnularPagoRecaudadoMACAS(string sCodigoEmpresa, string sCodUsuarioTRX, string sNumPago,

                                               //---DATOS ANULACION
                                               string sCodIPSRP, string sReferencia, string sCodMoviEliminaSRP, string sTotalRubros, string sComision, string sTotalAnulacion,
                                               string sCodigoAgencia, string sCodigoSucursal, string sCodigoUsuario, string sMaquina, string sObservaciones,
                                           
                                               out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RECAUDACION_MUNICIPIO.P_ANULACION_RECAUDACION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuarioTRX;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPVError.Length == 0 && sError.Length == 0)
            {
                //--GUARDA LOS DATOS DE LA ANULACION
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_REVERSO_INSTITUCIONES.GUARDA_ANULACION_PAGOS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodIPSRP;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2, 200)).Value = sReferencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_ip", OracleDbType.NVarchar2, 200)).Value = sNumPago;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodMoviEliminaSRP;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_anula", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = sTotalRubros;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
                myCMD.Parameters.Add(new OracleParameter("pn_total_anulacion", OracleDbType.Decimal)).Value = sTotalAnulacion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        //---05/10/2021
        //---ReversoRecaudaciones/RevRecaudaciones.aspx
        public DataSet _listaTransaEmpElecAzo(string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoRol, string sTipoBusqueda, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REVERSO_INSTITUCIONES.P_LIST_TRANSA_EMP_ELEC_AZO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 100)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 100)).Value = sTipoBusqueda;

            OracleParameter parameterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        public Boolean _anulaRecaudacionEmpElecAzo(string sAccion, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal,
                                                    string sCodigoAgencia, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                                    string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                                    string sValorEfectivo, string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                                    DataTable dtDinero, string sCodBanco, string sCodEfectiviza, string sNumCheque, string sNumCuentaCheque,
                                                    out string sDevNumeTransaccion, out string sDevFecha, out string sDevConcep,

                                                    //---PARAMETROS TRANSACCIONES
                                                    string sCodigoIP, string sSecuenciaPago, string sCuentaContrato, string sNombreTitular, string sTipoIdentificacion,
                                                    string sNumeroIdentificacion, string sEsSocio, string sCodigoSocio, string sNombreBeneficiario, string sTelefono, string sEmail,
                                                    string sDireccion, string sTotal, string sTotalPagado, string sFormaPago, string sCodigoTransaIP, string sPlataforma, string sNumeroCheque,
                                                    string sCodigoBanco, string sDescripcionBanco, string sNumeroCtaBanco, string sCodigoPaisBanco, string sCodigoGrupoID, string sItemText,
                                                    string sObservacionesAnula, string sRefNumRecua, string sCodigoConceptoIngre,

                                                    //---PARAMETROS PARA EL INGRESO DE PAGO EN EFECTIVO EN LA EMPRESA ELECTRICA
                                                    string sTipoPago, string sUserEMELEC, string sPasswordEMELEC, string sIdenEMELEC, DateTime dFechaActualEMELEC, string sCodCajaEMELEC,
                                                    string sCodEmpresaEMELEC, string TransaIdenEMELEC,
                                                    out string Tipo, out string Ident, out string NumeroEMELEC, out string MensajeErroEMELEC, out string Logo_no,
                                                    out string Log_msg_no, out string Message_v1, out string Message_v2, out string Message_v3, out string Message_v4,
                                                    out string Parametro, out string sROW, out string Field, out string Sistema,

                                                    //---PARAMENTROS PAR ELIMINAR Y ANULAR LA TRNASACCION
                                                    string sCodTransaOTElimina,

                                                    //---PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                                    DataTable dtSeries, string sValorTransaCodDesglose, string sNombrePersonaRealizaTransa, string sCedulaPersonaRealizaTransa,

                                                    //--DATOS ANULACION
                                                    string sCodMoviEliminaSRP, string sValorComision, string sCodigoSucursalAnula, string sCodigoAgenciaAnula, string sCodigoUsuarioAnula,

                                                    out string sPVError, out string sError)
        {
            clsWSEmpElecAzogues Datos = new clsWSEmpElecAzogues();

            string sCodigoMovimiento = "", sCodigoMovientoDC = "";

            Boolean r = false;
            Decimal sDecimal;

            string sCuentaContable = "";

            Tipo = ""; Ident = ""; NumeroEMELEC = ""; MensajeErroEMELEC = ""; Logo_no = "";
            Log_msg_no = ""; Message_v1 = ""; Message_v2 = ""; Message_v3 = ""; Message_v4 = "";
            Parametro = ""; sROW = ""; Field = ""; Sistema = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursalAnula;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgenciaAnula;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuarioAnula;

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

            sDevFecha = paramter0.Value.ToString();

            sDevConcep = Convert.ToString(paramter1.Value);

            sDevNumeTransaccion = Convert.ToString(paramter2.Value);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtDinero != null)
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
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            if (sError.Length != 0)
                            {
                                sError = "ERROR : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO <br>" + sError;
                            }
                            if (sPVError.Length != 0)
                            {
                                sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO <br>" + sPVError;
                            }
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                if (sTipoPago == "C")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = sCodBanco;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Efectiviza", OracleDbType.Decimal)).Value = sCodEfectiviza;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheque;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = sNumCuentaCheque;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                    paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        if (sError.Length != 0)
                        {
                            sError = "ERROR : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES <br>" + sError;
                        }
                        if (sPVError.Length != 0)
                        {
                            sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES <br>" + sPVError;
                        }

                        myTrans.Rollback();
                        cn.Close();
                        return r;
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
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("pv_serie_billete", OracleDbType.NVarchar2, 200)).Value = dtSeries.Rows[i]["pv_serie_billete"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_val_transa_cod_desg", OracleDbType.Decimal)).Value = sValorTransaCodDesglose;

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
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

                //--ELIMINA LAS TRANSACCIONES DE LA COMISION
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

                //*************************************************************************************
                //*************************INGRESO EN LAS TABLAS CAPTA SRP****************************

                if (sAccion == "REVERSO")
                    sCodigoMovientoDC = sDevNumeTransaccion;


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_RECAUDACION_EMP_ELEC_AZO.P_GUARDA_TRANSACCIONES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
                myCMD.Parameters.Add(new OracleParameter("pv_cuenta_contrato", OracleDbType.NVarchar2, 200)).Value = sCuentaContrato;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_titular", OracleDbType.NVarchar2, 200)).Value = sNombreTitular;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_identificacion", OracleDbType.NVarchar2, 100)).Value = sTipoIdentificacion;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumeroIdentificacion;
                myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2, 200)).Value = sEsSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_beneficiario", OracleDbType.NVarchar2, 200)).Value = sNombreBeneficiario;
                myCMD.Parameters.Add(new OracleParameter("pv_telefono", OracleDbType.NVarchar2, 100)).Value = sTelefono;
                myCMD.Parameters.Add(new OracleParameter("pv_email", OracleDbType.NVarchar2, 200)).Value = sEmail;
                myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2, 200)).Value = sDireccion;
                myCMD.Parameters.Add(new OracleParameter("pn_total_planilla", OracleDbType.Decimal)).Value = sValorEfectivo;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sValorComision;
                myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = sTotal;
                myCMD.Parameters.Add(new OracleParameter("pn_total_pagado", OracleDbType.Decimal)).Value = sTotalPagado;
                myCMD.Parameters.Add(new OracleParameter("pv_forma_pago", OracleDbType.NVarchar2, 100)).Value = sFormaPago;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transa_ip", OracleDbType.NVarchar2, 200)).Value = sCodigoTransaIP;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento.Length == 0 ? "0" : sCodigoMovimiento;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_dc", OracleDbType.Decimal)).Value = sCodigoMovientoDC.Length == 0 ? "-1" : sCodigoMovientoDC;
                myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2, 200)).Value = sPlataforma;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_cheque", OracleDbType.NVarchar2, 2000)).Value = sNumeroCheque;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_banco", OracleDbType.NVarchar2, 200)).Value = sCodigoBanco;
                myCMD.Parameters.Add(new OracleParameter("pv_descrip_banco", OracleDbType.NVarchar2, 200)).Value = sDescripcionBanco;
                myCMD.Parameters.Add(new OracleParameter("pv_num_cta_banco", OracleDbType.NVarchar2, 200)).Value = sNumeroCtaBanco;
                myCMD.Parameters.Add(new OracleParameter("pv_cod_pais_banco", OracleDbType.NVarchar2, 200)).Value = sCodigoPaisBanco;
                myCMD.Parameters.Add(new OracleParameter("pv_cod_grupo_id", OracleDbType.NVarchar2, 200)).Value = sCodigoGrupoID;
                myCMD.Parameters.Add(new OracleParameter("pv_item_text", OracleDbType.NVarchar2, 200)).Value = sItemText;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservacionesAnula;
                myCMD.Parameters.Add(new OracleParameter("pv_ref_num_recau", OracleDbType.NVarchar2, 200)).Value = sRefNumRecua;
                myCMD.Parameters.Add(new OracleParameter("pn_cod_concep_ingre", OracleDbType.Decimal)).Value = sCodigoConceptoIngre;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //--GUARDA LOS DATOS DE LA ANULACION
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_REVERSO_INSTITUCIONES.GUARDA_ANULACION_PAGOS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2, 200)).Value = sCuentaContrato;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_ip", OracleDbType.NVarchar2, 200)).Value = sCodigoTransaIP;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodMoviEliminaSRP;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_anula", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = sValorEfectivo;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sValorComision;
                myCMD.Parameters.Add(new OracleParameter("pn_total_anulacion", OracleDbType.Decimal)).Value = sTotal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;

                OracleParameter paramterErrorAnula = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterErrorAnula.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorAnula.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorAnula.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                if (sAccion == "REVERSO")
                {
                    Datos.AnulaPago(sUserEMELEC, sPasswordEMELEC, sIdenEMELEC, dFechaActualEMELEC, sCodCajaEMELEC, sCodEmpresaEMELEC, TransaIdenEMELEC, dFechaActualEMELEC,
                                    out Tipo, out Ident, out NumeroEMELEC, out MensajeErroEMELEC, out Logo_no, out Log_msg_no, out Message_v1, out Message_v2, out Message_v3,
                                    out Message_v4, out Parametro, out sROW, out Field, out Sistema);
                    Tipo = Tipo.Substring(Tipo.Length - 1, 1);

                    if (Tipo != "S")
                    {
                        MensajeErroEMELEC = "MENSAJE : EMPRESA ELECTRICA ANULACIÓN DE PAGO <br>" + MensajeErroEMELEC;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                //**************************FIN INGRESO EN LA EMPRESA ELECTRICA********************************
                //***********************************************************************************************
            }
            else
            {
                if (sError.Length != 0)
                {
                    sError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <BR>" + sError;
                }
                if (sPVError.Length != 0)
                {
                    sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN <BR>" + sPVError;
                }
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            //******************
            myTrans.Commit();
            cn.Close();
            return r;

        }
    }
}
