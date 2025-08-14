using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using System.Diagnostics;
using Oracle.DataAccess.Types;

namespace CapaDeDatosEmpElecAzogues
{
    public class clsProcedimientosEMPELECAZO : clsConectar
    {
        //--Walter Acevedo
        //--13/07/2021
        public clsProcedimientosEMPELECAZO(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarCredenciales(string sCodigoIP, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMP_ELEC_AZO.P_DATOS_IP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_IP", OracleDbType.Decimal)).Value = sCodigoIP;
            
            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--13/07/2021
        //--EmpresaElectrica/EmpElecRecaudacionAzogues.aspx
        public DataSet _datosBeneficiario(string sNumeroID, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMP_ELEC_AZO.P_DATOS_BENEFICIARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_mcli_numero_id", OracleDbType.NVarchar2)).Value = sNumeroID;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--14/07/2021
        //--EmpresaElectrica/EmpElecRecaudacionAzogues.aspx
        public DataSet _secuenciaPago(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMP_ELEC_AZO.P_SEQ_TRANSA_PAGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public Boolean GuardarRecaudacion(string sAccion, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal,
                                        string sCodigoAgencia, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                        string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                        string sValorEfectivo, string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                        DataTable dtDinero, string sCodBanco, string sCodEfectiviza, string sNumCheque, string sNumCuentaCheque,
                                        out string sDevNumeTransaccion, out string sDevFecha, out string sDevConcep,

                                        //---PARAMETROS PARA EL INGRESO DE LA COMISION EN OTRAS TRANSACCIONES
                                        string sCodigoOTTransaccionesOT, string sCodigoConceptoOT, string sCuentaBancosOT, string sNumeroComprobanteOT,
                                        string sValorEfectivoOT, string sValorChequeOT, string sObservacionesOT, string sCodigoSucursalDestinoOT,
                                        DataTable dtDineroOT, out string sDevFechaOT, out string sDevNumeTransaccionOT,


                                        //---PARAMETROS TRANSACCIONES
                                        string sCodigoIP, string sSecuenciaPago, string sCuentaContrato, string sNombreTitular, string sTipoIdentificacion,
                                        string sNumeroIdentificacion, string sEsSocio, string sCodigoSocio, string sNombreBeneficiario, string sTelefono, string sEmail,
                                        string sDireccion, string sTotalPlanilla, string sTotal, string sTotalPagado, string sFormaPago, string sCodigoTransaIP, string sPlataforma, string sNumeroCheque, 
                                        string sCodigoBanco, string sDescripcionBanco, string sNumeroCtaBanco, string sCodigoPaisBanco, string sCodigoGrupoID, string sItemText, 
                                        string sObservacionesAnula, string sRefNumRecua, string sCodigoConceptoIngre,


                                        //----PARAMETROS DETALLE ULTIMA FACTURA
                                        string sCuentaActiva, string sNumeroMedidor, string sDireccionServicio, string sDirDistritoCanton, string sValConsumokwh, string sLecturaActual,
                                        string sClienteHorario, string sMesesPendientes, string sMontoEnergia, string sMontoSubsidios, string sMontoComercializacion, string sMontoAlumbrado,
                                        string sTotSerElecAlumPub, string sTotalPendientes, string sMontoBomberos, string sMontoBasura, string sTotalTerceros, string sTotalElectricidad,
                                        string sMontoCoccionElectrica, string sMontoCalentamientoAgua, string sMontoTarifaElectrica, string sMontoTarifaDignidad,


                                        //---PARAMETROS PARA EL INGRESO DE PAGO EN EFECTIVO EN LA EMPRESA ELECTRICA
                                        string sTipoPago,string sUserEMELEC, string sPasswordEMELEC, string sIdenEMELEC, DateTime dFechaActualEMELEC, string sCodCajaEMELEC,
                                        string sCodEmpresaEMELEC, string GrupoIdenEMELEC, string TransaIdenEMELEC, decimal sMontoPEMELEC,
                                        string MonedaEMELEC, string ItemTextEMELEC, string sNumContratoEMELEC,
                                        out string Tipo, out string Ident, out string NumeroEMELEC, out string MensajeErroEMELEC, out string Logo_no,
                                        out string Log_msg_no, out string Message_v1, out string Message_v2, out string Message_v3, out string Message_v4,
                                        out string Parametro, out string sROW, out string Field, out string Sistema,
                                         

                                         //---PARAMETROS PARA EL INGRESO  DE PAGO EN CHEQUE DE LA EMPRESA ELECTRICA*********************
                                         string sIdChequeEMELEC, string sNomBancoEMELEC, string sIdBancoEMELEC, string sCodigoPaisEMELEC,


                                        //---PARAMENTROS PAR ELIMINAR Y ANULAR LA TRNASACCION
                                        string sCodTransaOTElimina,

                                        //---PARAMETROS PARA LA PERSONA QUE REALIZA LA TRANSACCION******************
                                        DataTable dtSeries, string sValorTransaCodDesglose, string sNombrePersonaRealizaTransa, string sCedulaPersonaRealizaTransa,

                                        out string sPVError, out string sError)
        {
            clsWSEmpElecAzogues Datos = new clsWSEmpElecAzogues();

            string sCodigoMovimiento = "", sCodigoMovientoDC = "";

            Boolean r = false;
            Decimal sDecimal;
            sDevFechaOT = "";
            sDevNumeTransaccionOT = "";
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
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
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
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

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


                //*****************************************************************************
                //***************GUARDAR TRANSACCIONES OT PARA LA COMISION*******************

                if (sAccion == "GRABAR")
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
                    myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_destino", OracleDbType.Decimal)).Value = sCodigoSucursalDestinoOT;

                    myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                    OracleParameter paramter0OT = myCMD.Parameters.Add("Pd_fecha_transaccion", OracleDbType.Date);
                    paramter0OT.Direction = ParameterDirection.Output;

                    OracleParameter paramter1OT = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);//GRABAR EN CHEQUES
                    paramter1OT.Direction = ParameterDirection.Output;

                    OracleParameter paramter2OT = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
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

                                paramter2OT = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                                paramter2OT.Direction = ParameterDirection.Output;

                                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                                sPVError = paramter2OT.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2OT.Value.ToString();
                                if (!r || sPVError.Trim().Length != 0)
                                {
                                    if (sError.Length != 0)
                                    {
                                        sError = "ERROR : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECT_OT <br>" + sError;
                                    }
                                    if (sPVError.Length != 0)
                                    {
                                        sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECT_OT <br>" + sPVError;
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
                            sError = "ERROR : PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT <br>" + sError;
                        }
                        if (sPVError.Length != 0)
                        {
                            sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT <br>" + sPVError;
                        }

                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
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
                }
                //**************************FIN INGRESO TRANSACCIONES OT*****************************
                //***************************************************************************************



                //*************************************************************************************
                //*************************INGRESO EN LAS TABLAS CAPTA SRP****************************

                if (sAccion == "GRABAR")
                    sCodigoMovimiento = sDevNumeTransaccion;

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
                myCMD.Parameters.Add(new OracleParameter("pn_total_planilla", OracleDbType.Decimal)).Value = sTotalPlanilla;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sValorEfectivoOT;
                myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = sTotal;
                myCMD.Parameters.Add(new OracleParameter("pn_total_pagado", OracleDbType.Decimal)).Value = sTotalPagado;
                myCMD.Parameters.Add(new OracleParameter("pv_forma_pago", OracleDbType.NVarchar2, 100)).Value = sFormaPago;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transa_ip", OracleDbType.NVarchar2, 200)).Value = sCodigoTransaIP;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento.Length == 0 ? "0" : sCodigoMovimiento;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sDevNumeTransaccionOT.Length == 0 ? "0" : sDevNumeTransaccionOT;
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

                //-----DETALLE ULTIMA FACTURA
                if (sAccion == "GRABAR")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_RECAUDACION_EMP_ELEC_AZO.P_GUARDA_DETALLE_ULT_FACT";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_contrato", OracleDbType.NVarchar2, 100)).Value = sCuentaContrato;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_ip", OracleDbType.NVarchar2, 100)).Value = sCodigoTransaIP;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;
                    myCMD.Parameters.Add(new OracleParameter("pv_cuenta_activa", OracleDbType.NVarchar2, 200)).Value = sCuentaActiva;
                    myCMD.Parameters.Add(new OracleParameter("pv_numero_medidor", OracleDbType.NVarchar2, 100)).Value = sNumeroMedidor;
                    myCMD.Parameters.Add(new OracleParameter("pv_direccion_servicio", OracleDbType.NVarchar2, 100)).Value = sDireccionServicio;
                    myCMD.Parameters.Add(new OracleParameter("pv_dir_distrito_canton", OracleDbType.NVarchar2, 200)).Value = sDirDistritoCanton;
                    myCMD.Parameters.Add(new OracleParameter("pn_val_consumo_kwh", OracleDbType.Decimal)).Value = sValConsumokwh;
                    myCMD.Parameters.Add(new OracleParameter("pn_lectura_actual", OracleDbType.Decimal)).Value = sLecturaActual;
                    myCMD.Parameters.Add(new OracleParameter("pv_cliente_horario", OracleDbType.NVarchar2, 200)).Value = sClienteHorario;
                    myCMD.Parameters.Add(new OracleParameter("pn_meses_pendientes", OracleDbType.Decimal)).Value = sMesesPendientes;
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_energia", OracleDbType.Decimal)).Value = sMontoEnergia;
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_subsidios", OracleDbType.Decimal)).Value = sMontoSubsidios;
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_comercializacion", OracleDbType.Decimal)).Value = sMontoComercializacion;
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_alumbrado", OracleDbType.Decimal)).Value = sMontoAlumbrado;
                    myCMD.Parameters.Add(new OracleParameter("pn_tot_ser_elec_alum_pub", OracleDbType.Decimal)).Value = sTotSerElecAlumPub;
                    myCMD.Parameters.Add(new OracleParameter("pn_total_pendientes", OracleDbType.Decimal)).Value = sTotalPendientes;
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_bomberos", OracleDbType.Decimal)).Value = sMontoBomberos;
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_basura", OracleDbType.Decimal)).Value = sMontoBasura;
                    myCMD.Parameters.Add(new OracleParameter("pn_total_terceros", OracleDbType.Decimal)).Value = sTotalTerceros;
                    myCMD.Parameters.Add(new OracleParameter("pn_total_electricidad", OracleDbType.Decimal)).Value = sTotalElectricidad;
                    myCMD.Parameters.Add(new OracleParameter("pn_total_pagar", OracleDbType.Decimal)).Value = sTotal;
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_coccion_electrica", OracleDbType.Decimal)).Value = sMontoCoccionElectrica;
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_calentamiento_agua", OracleDbType.Decimal)).Value = sMontoCalentamientoAgua;
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_tarifa_electrica", OracleDbType.Decimal)).Value = sMontoTarifaElectrica;
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_tarifa_dignidad", OracleDbType.Decimal)).Value = sMontoTarifaDignidad;

                    OracleParameter paramterErrorULTFACT = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterErrorULTFACT.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterErrorULTFACT.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorULTFACT.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                //-----

                if (sAccion == "GRABAR")
                {
                    //---PAGO EN EFECTIVO
                    if (sTipoPago == "E")
                    {
                        Datos.PagoEfectivo(sUserEMELEC, sPasswordEMELEC, sIdenEMELEC, dFechaActualEMELEC, sCodCajaEMELEC, sCodEmpresaEMELEC, GrupoIdenEMELEC, TransaIdenEMELEC, sMontoPEMELEC,
                                           MonedaEMELEC, dFechaActualEMELEC, ItemTextEMELEC, sNumContratoEMELEC, out Tipo, out Ident, out NumeroEMELEC, out MensajeErroEMELEC, out Logo_no, out Log_msg_no,
                                           out Message_v1, out Message_v2, out Message_v3, out Message_v4, out Parametro, out sROW, out Field, out Sistema);
                        Tipo = Tipo.Substring(Tipo.Length - 1, 1);
                        if (Tipo != "S")
                        {
                            MensajeErroEMELEC = "MENSAJE : EMPRESA ELECTRICA PAGO EN EFECTIVO <br>" + MensajeErroEMELEC;
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                    //---PAGO CHEQUE
                    if (sTipoPago == "C")
                    {
                        Datos.PagoCheque(sUserEMELEC, sPasswordEMELEC, sIdenEMELEC, dFechaActualEMELEC, sCodCajaEMELEC, sCodEmpresaEMELEC, GrupoIdenEMELEC, TransaIdenEMELEC, sMontoPEMELEC, MonedaEMELEC,
                                          dFechaActualEMELEC, ItemTextEMELEC, sNumContratoEMELEC, sIdChequeEMELEC, sNomBancoEMELEC, sIdBancoEMELEC, sCodigoPaisEMELEC, out Tipo,
                                          out Ident, out NumeroEMELEC, out MensajeErroEMELEC, out Logo_no, out Log_msg_no, out Message_v1, out Message_v2, out Message_v3,
                                          out Message_v4, out Parametro, out sROW, out Field, out Sistema);

                        Tipo = Tipo.Substring(Tipo.Length - 1, 1);
                        if (Tipo != "S")
                        {
                            MensajeErroEMELEC = "MENSAJE : EMPRESA ELECTRICA PAGO EN CHEQUE <br>" + MensajeErroEMELEC;
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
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

        //--16/07/2021
        //--EmpresaElectrica/EmpElecRecaudacionAzogues.aspx
        public DataSet _transaccionesUsuairo(string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sCodigoUsuario, string sFecha, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMP_ELEC_AZO.P_TRANSACCIONES_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy"))); ;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TOTAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //04/01/2021
        //****EMOV/EMOV_Recaudacion.aspx
        public Boolean GenerarAnularCierre(string sAccion, string sCodigoUsuario, string sCodigoEmpresa,
                                     string sCodigoSucursal, string sCodigoAgencia, string sCodigoMaquina,
                                     string sTotalRecaudacion, string sCodigoIP, string sFechaCierre,

                                     string sUsuario, string sContrasena, string sIDEN, string sCodigoCaja, string sCodigoEempresaELEC, string sGrupoIden,
                                     out string Tipo, out string Ident, out string Numero, out string Mensaje, out string Logo_no, out string Log_msg_no, 
                                     out string Message_v1, out string Message_v2, out string Message_v3,
                                     out string Message_v4, out string Parametro, out string sROW, out string Field, out string Sistema,
                                     out string sMontoRecaudado, out string sMonRecaEsp, out string sNumTotPagos, out string sNumTotPagEsp,


                                     out string sPVError, out string sError)
        {
            clsWSEmpElecAzogues Datos = new clsWSEmpElecAzogues();

            Tipo = ""; Ident = ""; Numero = ""; Mensaje = ""; Logo_no = ""; Log_msg_no = "";
            Message_v1 = ""; Message_v2 = ""; Message_v3 = "";
            Message_v4 = ""; Parametro = ""; sROW = ""; Field = ""; Sistema = "";
            sMontoRecaudado = ""; sMonRecaEsp = ""; sNumTotPagos = ""; sNumTotPagEsp = "";

            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMP_ELEC_AZO.P_CIERRE_RECAUDACION", cn);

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
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_cierre", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCierre).ToString("dd/MM/yyyy hh:mm:ss"))); ;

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


            Datos.CerrarCaja(sUsuario, sContrasena, sIDEN, System.DateTime.Now, sCodigoCaja, sCodigoEempresaELEC, sGrupoIden, Convert.ToDecimal(sTotalRecaudacion), "USD", Convert.ToDateTime(sFechaCierre),
                                 out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no, out Message_v1, out Message_v2, out Message_v3,
                                 out Message_v4, out Parametro, out sROW, out Field, out Sistema,
                                 out sMontoRecaudado, out sMonRecaEsp, out sNumTotPagos, out sNumTotPagEsp);
            if (Mensaje.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }


        public Boolean GenerarAnulacionCierre(string sAccion, string sCodigoUsuario, string sCodigoEmpresa,
                                     string sCodigoSucursal, string sCodigoAgencia, string sCodigoMaquina,
                                     string sTotalRecaudacion, string sCodigoIP, string sFechaCierre,

                                     string sUsuario, string sContrasena, string sIDEN, string sCodigoCaja, string sCodigoEempresaELEC, string sGrupoIden,
                                     out string Tipo, out string Ident, out string Numero, out string Mensaje, out string Logo_no, out string Log_msg_no,
                                     out string Message_v1, out string Message_v2, out string Message_v3,
                                     out string Message_v4, out string Parametro, out string sROW, out string Field, out string Sistema,

                                     out string sPVError, out string sError)
        {
            clsWSEmpElecAzogues Datos = new clsWSEmpElecAzogues();

            Tipo = ""; Ident = ""; Numero = ""; Mensaje = ""; Logo_no = ""; Log_msg_no = "";
            Message_v1 = ""; Message_v2 = ""; Message_v3 = "";
            Message_v4 = ""; Parametro = ""; sROW = ""; Field = ""; Sistema = "";

            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMP_ELEC_AZO.P_CIERRE_RECAUDACION", cn);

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
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_cierre", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCierre).ToString("dd/MM/yyyy hh:mm:ss"))); ;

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


            Datos.CierreCajaAnulacion(sUsuario, sContrasena, sIDEN, System.DateTime.Now, sCodigoCaja, sCodigoEempresaELEC, sGrupoIden, Convert.ToDecimal(sTotalRecaudacion), "USD",
                                      out Tipo, out Ident, out Numero, out Mensaje, out Logo_no, out Log_msg_no, out Message_v1, out Message_v2, out Message_v3,
                                      out Message_v4, out Parametro, out sROW, out Field, out Sistema);
            if (Mensaje.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //***16/07/2021
        //*******~/EmpresaElectrica/EmpElecRecaudacionAzogues.aspx
        public DataSet _TotalRecaudacion(string sFechaCierre, string sCodigoIP, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMP_ELEC_AZO.P_TOTAL_RECAUDACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_cierre", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCierre).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_TOTAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        public Boolean GeneraTransacciones(string sCodEmpresa, string sCodSucursal, string sValTransa,
                                           string sHost, string sCodUsuario,string sCodigoIP, string sFechaCierre, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMP_ELEC_AZO.P_GENERA_TRANSA_EMP_AZO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Transaccion", OracleDbType.Decimal)).Value = sValTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_cierre", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCierre).ToString("dd/MM/yyyy")));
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
            }
            return r;
        }

        //28/01/2017
        //*************EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public Boolean AnulaCierreCaja(string sFecha, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_ANULA_CIERRE_CAJA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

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
            }
            return r;
        }

        public Boolean GuardaTransaEMELEC(DataTable dt, out string sMensaje, out string sPV_Error, out string sError)
        {

            sMensaje = "";
            sPV_Error = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SRP.P_INGRE_TEMP_TRANSA_EMP_ELEC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_PAGO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column1"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_EMP_ELEC", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column2"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_CAJA", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column3"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_GRUPO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column4"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_TRANSA_IP", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column5"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_VALOR", OracleDbType.Decimal)).Value = dt.Rows[i]["Column6"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_FECHA", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column7"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_ITEM_TEXT", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column8"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_CONTRATO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column9"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_NUM_REG", OracleDbType.Decimal)).Value = i;

                OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;


                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    if (sPV_Error.Length != 0 || sError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

            }

            myTrans.Commit();

            return r;
        }

        //***28/11/2016
        //*******~/EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet ListTransaAjustes(string sFecha, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_LIST_TRANSA_AJUSTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_FECHA", OracleDbType.NVarchar2, 200)).Value = sFecha;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //***18/02/2022
        //*******~/EmpresaElectrica/EmpElecRecuadacionAogues.aspx
        public DataSet verificaCierre(string sFecha, string sCodigoIP, out string sCierreCaja, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_EMP_ELEC_AZO.P_VERIFICA_CIERRE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_cierre", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;            

            OracleParameter paramterCierre = myCMD.Parameters.Add("pv_cierre", OracleDbType.NVarchar2, 10);
            paramterCierre.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCierreCaja = paramterCierre.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCierre.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }        
    }
}
