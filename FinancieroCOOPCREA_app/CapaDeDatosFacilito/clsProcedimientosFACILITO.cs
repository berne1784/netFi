using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Data;

namespace CapaDeDatosFacilito
{
    public class clsProcedimientosFACILITO : clsConectar
    {
        public clsProcedimientosFACILITO(objGeneral obj)
            : base(obj)
        { }

        //***25/10/2016
        //*************FACILITO/FACILITO.aspx
        public DataSet CargarDatosEfectivo(string sCodigoEmpresa, string sCodigoMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_DESGLOSE_EFECTIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add("c_desglose_efectivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //*******FACILITO/FACILITO.aspx
        //*****06/07/2018--
        public DataSet DatosEmpresa(string sTipoPlataforma, string sCodigoSucursal, string sAmbiente, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_EMPRESA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_plataforma", OracleDbType.NVarchar2, 100)).Value = sTipoPlataforma;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_ambiente", OracleDbType.Decimal)).Value = sAmbiente;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaProductos(string sServicio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_PRODUCTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_servicio", OracleDbType.NVarchar2, 100)).Value = sServicio;
            myCMD.Parameters.Add("c_productos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaProductosV2(string sServicio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_PRODUCTOS_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_servicio", OracleDbType.NVarchar2, 100)).Value = sServicio;
            myCMD.Parameters.Add("c_productos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet Secuencia(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_SECUECIA_FACILITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_secuencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DatosProductos(string sIdProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2, 200)).Value = sIdProducto;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DatosProductosV2(string sIdProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_PRODUCTO_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2, 200)).Value = sIdProducto;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaTipoProductos(string sCodigoParametro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_TIPO_PROD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_parametro", OracleDbType.NVarchar2, 20)).Value = sCodigoParametro;

            myCMD.Parameters.Add("c_tipo_productos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //---06/09/2018
        //----Facilito/FACILITO.aspx
        public Boolean GrabarTramaConsulta(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                           string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccion, string sDatoFactura,
                                           string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                           decimal sImpuestos, byte sIndicadorReverso, short sMoneda, string sNombres, string sNumeroContrato,
                                           string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                           string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                           decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal,

                                           string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                           string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas, int sTimeOUT,

                                           out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                           out string sDireccion, out string sFechaCompensacion,
                                           out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet, out string sMensaje, out string sNombresRet,
                                           out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet, out string sTerminal, out string sTypeTrn,
                                           out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet, out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,

                                           out string sPVError, out string sError)
        {
            string sExceptionWS = "";
            sPVError = "";
            sError = "";

            (new clsWebServicesFACILITO()).sConsultaPagoReversoProduccion(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente, sCodigoAutorizacion,
                                                      sCodigoTerminal, int.Parse(sCodigoTransaccion), sDatoFactura, sDatosTransaccionOrigi, sFechaHoraSwitch,
                                                      sFechaTransaccion, sHoraTransaccion, sImpuestos, sIndicadorReverso, sMoneda, sNombres,
                                                      sNumeroContrato, sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                      sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                      sValorPagado, sValorSubtotal, sValorTotal, sTipoTrama, sTimeOUT, 0,

                                                      out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                      out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet,
                                                      out sMensaje, out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal,
                                                      out sTypeTrn, out sValorTotalRet, out sXmlAddRet, out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta,
                                                      out sXmlReplyPagos, out sExceptionWS);

            string sOutIDTramas = "";

            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACILITO.P_GRABA_TRAMAS_FACILITO";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pv_trace_sw", OracleDbType.NVarchar2)).Value = sTraceSw;
            myCMD.Parameters.Add(new OracleParameter("pv_token_data", OracleDbType.NVarchar2)).Value = sTokenData;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_add", OracleDbType.NVarchar2)).Value = sXMLAdd;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_data", OracleDbType.NVarchar2)).Value = sXMLData;
            myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente", OracleDbType.NVarchar2)).Value = sAbaAdquiriente;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion", OracleDbType.NVarchar2)).Value = sCodigoAutorizacion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion", OracleDbType.NVarchar2)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pv_dato_factura", OracleDbType.NVarchar2)).Value = sDatoFactura;
            myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi", OracleDbType.NVarchar2)).Value = sDatosTransaccionOrigi;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch", OracleDbType.NVarchar2)).Value = sFechaHoraSwitch;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion", OracleDbType.NVarchar2)).Value = sFechaTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion", OracleDbType.NVarchar2)).Value = sHoraTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pn_impuestos", OracleDbType.Decimal)).Value = sImpuestos;
            myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso", OracleDbType.NVarchar2)).Value = sIndicadorReverso;
            myCMD.Parameters.Add(new OracleParameter("pv_moneda", OracleDbType.NVarchar2)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato", OracleDbType.NVarchar2)).Value = sNumeroContrato;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2)).Value = sNumeroFactura;
            myCMD.Parameters.Add(new OracleParameter("pn_operador", OracleDbType.Decimal)).Value = sOperador;
            myCMD.Parameters.Add(new OracleParameter("pv_producto", OracleDbType.NVarchar2)).Value = sProducto;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_password", OracleDbType.NVarchar2)).Value = sSbdPassword;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario", OracleDbType.NVarchar2)).Value = sSbdsUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch", OracleDbType.NVarchar2)).Value = sSecuenciaSwitch;
            myCMD.Parameters.Add(new OracleParameter("pv_seguridad", OracleDbType.NVarchar2)).Value = sSeguridad;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado", OracleDbType.Decimal)).Value = sValorPagado;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal", OracleDbType.Decimal)).Value = sValorSubtotal;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = sValorTotal;
            myCMD.Parameters.Add(new OracleParameter("pv_cedularuc", OracleDbType.NVarchar2)).Value = sCedularuc;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_ret", OracleDbType.NVarchar2)).Value = sCodigoAutorizacionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_resultado", OracleDbType.NVarchar2)).Value = sCodigoResultado;
            myCMD.Parameters.Add(new OracleParameter("pv_cod_pago", OracleDbType.NVarchar2)).Value = sCodPago;
            myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_compensacion", OracleDbType.NVarchar2)).Value = sFechaCompensacion;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_ret", OracleDbType.NVarchar2)).Value = sFechaTransaccionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_fechora_switch", OracleDbType.NVarchar2)).Value = sFechoraSwitch;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_ret", OracleDbType.NVarchar2)).Value = sHoraTransaccionRet;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2)).Value = sMensaje;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres_ret", OracleDbType.NVarchar2)).Value = sNombresRet;
            myCMD.Parameters.Add(new OracleParameter("pv_producto_ret", OracleDbType.NVarchar2)).Value = sProductoRet;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_ret", OracleDbType.NVarchar2)).Value = sSecuenciaAdquirenteRet;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch_ret", OracleDbType.NVarchar2)).Value = SecuenciaSwitchRet;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_type_trn", OracleDbType.NVarchar2)).Value = sTypeTrn;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_ret", OracleDbType.Decimal)).Value = sValorTotalRet;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_add_ret", OracleDbType.Clob)).Value = sXmlAddRet;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_data_ret", OracleDbType.Clob)).Value = sXmlDataRet;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_fact", OracleDbType.Clob)).Value = sXmlFact;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_consulta", OracleDbType.Clob)).Value = sXmlReplyConsulta;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_pagos", OracleDbType.Clob)).Value = sXmlReplyPagos;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_coop", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adqui_consul", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSecuenciaAdquiConsul, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = "0";

            OracleParameter paramterIdTramas = myCMD.Parameters.Add("pn_id_tramas", OracleDbType.Decimal);
            paramterIdTramas.Direction = ParameterDirection.InputOutput;
            paramterIdTramas.Value = new OracleDecimal(Decimal.TryParse(sIdTramas, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutIDTramas = Convert.ToString(paramterIdTramas.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterIdTramas.Value);

            sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                if (sExceptionWS.Length == 0)
                {
                    if (sCodigoResultado != "000")
                    {
                        sError = "Mensaje WS: <br>" + "Código Resultado: " + sCodigoResultado + "<br>" + sMensaje;

                    }
                }
                else
                {
                    sError = "Exception: WEB SERVICES<br>" + sExceptionWS;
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

        //---06/09/2018
        //----Facilito/FACILITO.asp
        public Boolean GrabarTramaPago(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                        string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccionPago, string sCodigoTransaccionRev, string sDatoFactura,
                                        string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                        decimal sImpuestos, byte sIndicadorReversoPago, byte sIndicadorReversoRev, short sMoneda, string sNombres, string sNombresPago, string sNumeroContrato,
                                        string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                        string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                        decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal,

                                        string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                        string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas, int sTimeOUT,

                                        //*****Datos Transacciones
                                        string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                        string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante, string sValorEfectivo,
                                        string sValorCheque, string sObservaciones, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,
                                        string sValorTransaCodDesglose, DataTable dtDinero, DataTable dtSeries,

                                        out string sDevFecha, out string sDevConcep, out string sDevNumeTransaccion,
                                        //**************************

                                        out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                        out string sDireccion, out string sFechaCompensacion,
                                        out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet, out string sMensaje, out string sNombresRet,
                                        out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet, out string sTerminal, out string sTypeTrn,
                                        out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet, out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,

                                        out string sPVError, out string sError)
        {
            string sExceptionWS = "", sOutIDTramas = "", sCuentaContable = "";
            sPVError = "";
            sError = "";
            sDevFecha = "";
            sDevConcep = "";
            sDevNumeTransaccion = "";

            sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
            sDireccion = ""; sFechaCompensacion = "";
            sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = ""; sMensaje = ""; sNombresRet = "";
            sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = ""; sTerminal = ""; sTypeTrn = "";
            sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = ""; sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";


            Boolean r = false;
            Decimal sDecimal;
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
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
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


                (new clsWebServicesFACILITO()).sConsultaPagoReversoProduccion(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente, sCodigoAutorizacion,
                                                      sCodigoTerminal, int.Parse(sCodigoTransaccionPago), sDatoFactura, sDatosTransaccionOrigi, sFechaHoraSwitch,
                                                      sFechaTransaccion, sHoraTransaccion, sImpuestos, sIndicadorReversoPago, sMoneda, sNombres,
                                                      sNumeroContrato, sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                      sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                      sValorPagado, sValorSubtotal, sValorTotal, sTipoTrama, sTimeOUT, int.Parse(sCodigoTransaccionRev),

                                                      out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                      out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet,
                                                      out sMensaje, out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal,
                                                      out sTypeTrn, out sValorTotalRet, out sXmlAddRet, out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta,
                                                      out sXmlReplyPagos, out sExceptionWS);
                if (sExceptionWS.Length == 0)
                {
                    if (sCodigoResultado != "000")
                    {
                        sError = "Mensaje WS: <br>" + "Código Resultado: " + sCodigoResultado + "<br>" + sMensaje;

                        myTrans.Rollback();
                        cn.Close();
                        return false;
                    }
                }
                else
                {
                    sError = "Exception: WEB SERVICES<br>" + sExceptionWS;
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_FACILITO.P_GRABA_TRAMAS_FACILITO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_trace_sw", OracleDbType.NVarchar2)).Value = sTraceSw;
                myCMD.Parameters.Add(new OracleParameter("pv_token_data", OracleDbType.NVarchar2)).Value = sTokenData;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_add", OracleDbType.NVarchar2)).Value = sXMLAdd;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_data", OracleDbType.NVarchar2)).Value = sXMLData;
                myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente", OracleDbType.NVarchar2)).Value = sAbaAdquiriente;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion", OracleDbType.NVarchar2)).Value = sCodigoAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion", OracleDbType.NVarchar2)).Value = sCodigoTransaccionPago;
                myCMD.Parameters.Add(new OracleParameter("pv_dato_factura", OracleDbType.NVarchar2)).Value = sDatoFactura;
                myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi", OracleDbType.NVarchar2)).Value = sDatosTransaccionOrigi;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch", OracleDbType.NVarchar2)).Value = sFechaHoraSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion", OracleDbType.NVarchar2)).Value = sFechaTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion", OracleDbType.NVarchar2)).Value = sHoraTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pn_impuestos", OracleDbType.Decimal)).Value = sImpuestos;
                myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso", OracleDbType.NVarchar2)).Value = sIndicadorReversoPago;
                myCMD.Parameters.Add(new OracleParameter("pv_moneda", OracleDbType.NVarchar2)).Value = sMoneda;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombresPago;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato", OracleDbType.NVarchar2)).Value = sNumeroContrato;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2)).Value = sNumeroFactura;
                myCMD.Parameters.Add(new OracleParameter("pn_operador", OracleDbType.Decimal)).Value = sOperador;
                myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2)).Value = sProducto;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_password", OracleDbType.NVarchar2)).Value = sSbdPassword;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario", OracleDbType.NVarchar2)).Value = sSbdsUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch", OracleDbType.NVarchar2)).Value = sSecuenciaSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_seguridad", OracleDbType.NVarchar2)).Value = sSeguridad;
                myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado", OracleDbType.Decimal)).Value = sValorPagado;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal", OracleDbType.Decimal)).Value = sValorSubtotal;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = sValorTotal;
                myCMD.Parameters.Add(new OracleParameter("pv_cedularuc", OracleDbType.NVarchar2)).Value = sCedularuc;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_ret", OracleDbType.NVarchar2)).Value = sCodigoAutorizacionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_resultado", OracleDbType.NVarchar2)).Value = sCodigoResultado;
                myCMD.Parameters.Add(new OracleParameter("pv_cod_pago", OracleDbType.NVarchar2)).Value = sCodPago;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
                myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = sDireccion;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_compensacion", OracleDbType.NVarchar2)).Value = sFechaCompensacion;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_ret", OracleDbType.NVarchar2)).Value = sFechaTransaccionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_fechora_switch", OracleDbType.NVarchar2)).Value = sFechoraSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_ret", OracleDbType.NVarchar2)).Value = sHoraTransaccionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2)).Value = sMensaje;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres_ret", OracleDbType.NVarchar2)).Value = sNombresRet;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_ret", OracleDbType.NVarchar2)).Value = sProductoRet;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_ret", OracleDbType.NVarchar2)).Value = sSecuenciaAdquirenteRet;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch_ret", OracleDbType.NVarchar2)).Value = SecuenciaSwitchRet;
                myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2)).Value = sTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_type_trn", OracleDbType.NVarchar2)).Value = sTypeTrn;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total_ret", OracleDbType.Decimal)).Value = sValorTotalRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_add_ret", OracleDbType.Clob)).Value = sXmlAddRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_data_ret", OracleDbType.Clob)).Value = sXmlDataRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_fact", OracleDbType.Clob)).Value = sXmlFact;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_consulta", OracleDbType.Clob)).Value = sXmlReplyConsulta;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_pagos", OracleDbType.Clob)).Value = sXmlReplyPagos;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_coop", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adqui_consul", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSecuenciaAdquiConsul, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDevNumeTransaccion, out sDecimal) ? sDecimal : 0);

                OracleParameter paramterIdTramas = myCMD.Parameters.Add("pn_id_tramas", OracleDbType.Decimal);
                paramterIdTramas.Direction = ParameterDirection.InputOutput;
                paramterIdTramas.Value = new OracleDecimal(Decimal.TryParse(sIdTramas, out sDecimal) ? sDecimal : 0);

                OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter4.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOutIDTramas = Convert.ToString(paramterIdTramas.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterIdTramas.Value);

                sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
                if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
                {
                    myTrans.Commit();
                    cn.Close();

                    cn.Open();
                    OracleTransaction myTrans1;
                    OracleCommand myCMD1 = new OracleCommand();
                    myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
                    myCMD1.Transaction = myTrans1;
                    myCMD1.Connection = cn;
                    myCMD1.CommandText = "PK_FACILITO.P_ACTUALIZAR_PROCESO_TRAMA";
                    myCMD1.CommandType = CommandType.StoredProcedure;
                    myCMD1.Parameters.Add(new OracleParameter("pn_secuencia_adquirente", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;
                    myCMD1.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD1.Parameters.Add(new OracleParameter("pn_id_tramas", OracleDbType.Decimal)).Value = sOutIDTramas;

                    OracleParameter paramterError = myCMD1.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD1, out sError);

                    sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        myTrans1.Commit();
                        cn.Close();
                    }

                    return r;
                    /*Llamar procesos internos si esta todo ok procesos = S*/
                }
                else
                {
                    (new clsWebServicesFACILITO()).sConsultaPagoReversoProduccion(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente, sCodigoAutorizacion,
                                                          sCodigoTerminal, int.Parse(sCodigoTransaccionRev), sDatoFactura, sDatosTransaccionOrigi, sFechaHoraSwitch,
                                                          System.DateTime.Now.ToString("yyyyMMdd"), System.DateTime.Now.ToString("hhmmss"), sImpuestos, sIndicadorReversoRev, sMoneda, sNombres,
                                                          sNumeroContrato, sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                          sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                          sValorPagado, sValorSubtotal, sValorTotal, "R", sTimeOUT, int.Parse(sCodigoTransaccionRev),

                                                          out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                          out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet,
                                                          out sMensaje, out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal,
                                                          out sTypeTrn, out sValorTotalRet, out sXmlAddRet, out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta,
                                                          out sXmlReplyPagos, out sExceptionWS);
                    if (sExceptionWS.Length == 0)
                    {
                        if (sCodigoResultado != "000")
                        {
                            sError = "Mensaje WS: <br>" + "Código Resultado: " + sCodigoResultado + "<br>" + sMensaje;
                        }
                    }
                    else
                    {
                        sError = "Exception: WEB SERVICES<br>" + sExceptionWS;
                    }

                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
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
        }


        //---29/10/2018
        //----Facilito/FACILITO.asp
        public Boolean GrabarTramaPagoOT(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                        string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccionPago, string sCodigoTransaccionRev, string sDatoFactura,
                                        string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                        decimal sImpuestos, byte sIndicadorReversoPago, byte sIndicadorReversoRev, short sMoneda, string sNombres, string sNombresPago, string sNumeroContrato,
                                        string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                        string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                        decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal,

                                        string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                        string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas, int sTimeOUT,

                                        //*****Datos Transacciones OT**
                                        string sCodigoMoneda, string sCodigoProductoOT, string sCodigoOTTransacciones, string sCodigoConcepto, string sCuentaBancos, string sNumeroComprobante,
                                        string sValorEfectivo, string sValorCheque, string sObservaciones, string sCodigoSucursalDestino, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,
                                        string sValorTransaCodDesglose, DataTable dtDinero, DataTable dtSeries, out string sDevFecha, out string sDevNumeTransaccion,
                                        //**************************

                                        out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                        out string sDireccion, out string sFechaCompensacion,
                                        out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet, out string sMensaje, out string sNombresRet,
                                        out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet, out string sTerminal, out string sTypeTrn,
                                        out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet, out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,

                                        out string sOutIDTramas, out string sMensajeErrorWS, out string sPVError, out string sError)
        {
            string sExceptionWS = "";
            sMensajeErrorWS = "";
            sPVError = "";
            sError = "";
            sDevFecha = "";
            sDevNumeTransaccion = "";
            sOutIDTramas = "";

            sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
            sDireccion = ""; sFechaCompensacion = "";
            sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = ""; sMensaje = ""; sNombresRet = "";
            sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = ""; sTerminal = ""; sTypeTrn = "";
            sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = ""; sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";


            Boolean r = false;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ot_Transaccion", OracleDbType.Decimal)).Value = sCodigoOTTransacciones;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_destino", OracleDbType.Decimal)).Value = sCodigoSucursalDestino;

            myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pd_fecha_transaccion", OracleDbType.Date);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sDevFecha = Convert.ToString(paramter0.Value);
            sDevNumeTransaccion = Convert.ToString(paramter1.Value);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtDinero != null)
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
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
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
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProductoOT;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoOTTransacciones;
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

                //--GUARDAMOS LA TRAMA DE SALIDA
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_FACILITO.P_GRABA_TRAMAS_PAGO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_trace_sw", OracleDbType.NVarchar2)).Value = sTraceSw;
                myCMD.Parameters.Add(new OracleParameter("pv_token_data", OracleDbType.NVarchar2)).Value = sTokenData;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_add", OracleDbType.NVarchar2)).Value = sXMLAdd;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_data", OracleDbType.NVarchar2)).Value = sXMLData;
                myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente", OracleDbType.NVarchar2)).Value = sAbaAdquiriente;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion", OracleDbType.NVarchar2)).Value = sCodigoAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion", OracleDbType.NVarchar2)).Value = sCodigoTransaccionPago;
                myCMD.Parameters.Add(new OracleParameter("pv_dato_factura", OracleDbType.NVarchar2)).Value = sDatoFactura;
                myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi", OracleDbType.NVarchar2)).Value = sDatosTransaccionOrigi;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch", OracleDbType.NVarchar2)).Value = sFechaHoraSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion", OracleDbType.NVarchar2)).Value = sFechaTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion", OracleDbType.NVarchar2)).Value = sHoraTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pn_impuestos", OracleDbType.Decimal)).Value = sImpuestos;
                myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso", OracleDbType.NVarchar2)).Value = sIndicadorReversoPago;
                myCMD.Parameters.Add(new OracleParameter("pv_moneda", OracleDbType.NVarchar2)).Value = sMoneda;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombresPago;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato", OracleDbType.NVarchar2)).Value = sNumeroContrato;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2)).Value = sNumeroFactura;
                myCMD.Parameters.Add(new OracleParameter("pn_operador", OracleDbType.Decimal)).Value = sOperador;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2)).Value = sProducto;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_password", OracleDbType.NVarchar2)).Value = sSbdPassword;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario", OracleDbType.NVarchar2)).Value = sSbdsUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch", OracleDbType.NVarchar2)).Value = sSecuenciaSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_seguridad", OracleDbType.NVarchar2)).Value = sSeguridad;
                myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado", OracleDbType.Decimal)).Value = sValorPagado;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal", OracleDbType.Decimal)).Value = sValorSubtotal;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = sValorTotal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_coop", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adqui_consul", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSecuenciaAdquiConsul, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDevNumeTransaccion, out sDecimal) ? sDecimal : 0);

                OracleParameter paramterIdTramas = myCMD.Parameters.Add("pn_id_tramas", OracleDbType.Decimal);
                paramterIdTramas.Direction = ParameterDirection.InputOutput;
                paramterIdTramas.Value = new OracleDecimal(Decimal.TryParse(sIdTramas, out sDecimal) ? sDecimal : 0);

                OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter4.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOutIDTramas = Convert.ToString(paramterIdTramas.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterIdTramas.Value);

                sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }


                    (new clsWebServicesFACILITO()).sConsultaPagoReversoProduccion(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente, sCodigoAutorizacion,
                                                sCodigoTerminal, int.Parse(sCodigoTransaccionPago), sDatoFactura, sDatosTransaccionOrigi, sFechaHoraSwitch,
                                                sFechaTransaccion, sHoraTransaccion, sImpuestos, sIndicadorReversoPago, sMoneda, sNombres,
                                                sNumeroContrato, sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                sValorPagado, sValorSubtotal, sValorTotal, sTipoTrama, sTimeOUT, int.Parse(sCodigoTransaccionRev),

                                                out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet,
                                                out sMensaje, out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal,
                                                out sTypeTrn, out sValorTotalRet, out sXmlAddRet, out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta,
                                                out sXmlReplyPagos, out sExceptionWS);
                if (sExceptionWS.Length == 0)
                {
                    if (sCodigoResultado != "000")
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
                else
                {
                    sMensajeErrorWS = sExceptionWS;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            else
            {
                if (sError.Length != 0)
                {
                    sError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT <BR>" + sError;
                }
                if (sPVError.Length != 0)
                {
                    sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT <BR>" + sPVError;
                }
                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }


        //---05/11/2018
        //----Facilito/FACILITO.asp
        public Boolean GrabarTramaReverso(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                        string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccionPago, string sCodigoTransaccionRev, string sDatoFactura,
                                        string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                        decimal sImpuestos, byte sIndicadorReversoPago, byte sIndicadorReversoRev, short sMoneda, string sNombres, string sNombresPago, string sNumeroContrato,
                                        string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                        string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                        decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal,

                                        string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                        string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas, int sTimeOUT,

                                        //*****Datos Transacciones
                                        string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                        string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante, string sValorEfectivo,
                                        string sValorCheque, string sObservaciones, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,

                                        out string sDevFecha, out string sDevConcep, out string sDevNumeTransaccion,
                                        //**************************

                                        out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                        out string sDireccion, out string sFechaCompensacion,
                                        out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet, out string sMensaje, out string sNombresRet,
                                        out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet, out string sTerminal, out string sTypeTrn,
                                        out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet, out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,

                                        out string sPVError, out string sError)
        {
            string sExceptionWS = "", sOutIDTramas = "", sCuentaContable="";
            sPVError = "";
            sError = "";
            sDevFecha = "";
            sDevConcep = "";
            sDevNumeTransaccion = "";

            sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
            sDireccion = ""; sFechaCompensacion = "";
            sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = ""; sMensaje = ""; sNombresRet = "";
            sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = ""; sTerminal = ""; sTypeTrn = "";
            sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = ""; sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";


            Boolean r = false;
            Decimal sDecimal;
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
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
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
            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);

            paramter3.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sDevFecha = paramter0.Value.ToString();

            sDevConcep = Convert.ToString(paramter1.Value);

            sDevNumeTransaccion = Convert.ToString(paramter2.Value);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                (new clsWebServicesFACILITO()).sConsultaPagoReversoProduccion(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente, sCodigoAutorizacion,
                                                      sCodigoTerminal, int.Parse(sCodigoTransaccionPago), sDatoFactura, sDatosTransaccionOrigi, sFechaHoraSwitch,
                                                      sFechaTransaccion, sHoraTransaccion, sImpuestos, sIndicadorReversoPago, sMoneda, sNombres,
                                                      sNumeroContrato, sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                      sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                      sValorPagado, sValorSubtotal, sValorTotal, sTipoTrama, sTimeOUT, int.Parse(sCodigoTransaccionRev),

                                                      out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                      out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet,
                                                      out sMensaje, out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal,
                                                      out sTypeTrn, out sValorTotalRet, out sXmlAddRet, out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta,
                                                      out sXmlReplyPagos, out sExceptionWS);
                if (sExceptionWS.Length == 0)
                {
                    if (sCodigoResultado != "000")
                    {
                        sError = "Mensaje WS: <br>" + "Código Resultado: " + sCodigoResultado + "<br>" + sMensaje;

                        myTrans.Rollback();
                        cn.Close();
                        return false;
                    }
                }
                else
                {
                    sError = "Exception: WEB SERVICES<br>" + sExceptionWS;
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_FACILITO.P_GRABA_TRAMAS_FACILITO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_trace_sw", OracleDbType.NVarchar2)).Value = sTraceSw;
                myCMD.Parameters.Add(new OracleParameter("pv_token_data", OracleDbType.NVarchar2)).Value = sTokenData;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_add", OracleDbType.NVarchar2)).Value = sXMLAdd;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_data", OracleDbType.NVarchar2)).Value = sXMLData;
                myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente", OracleDbType.NVarchar2)).Value = sAbaAdquiriente;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion", OracleDbType.NVarchar2)).Value = sCodigoAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion", OracleDbType.NVarchar2)).Value = sCodigoTransaccionPago;
                myCMD.Parameters.Add(new OracleParameter("pv_dato_factura", OracleDbType.NVarchar2)).Value = sDatoFactura;
                myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi", OracleDbType.NVarchar2)).Value = sDatosTransaccionOrigi;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch", OracleDbType.NVarchar2)).Value = sFechaHoraSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion", OracleDbType.NVarchar2)).Value = sFechaTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion", OracleDbType.NVarchar2)).Value = sHoraTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pn_impuestos", OracleDbType.Decimal)).Value = sImpuestos;
                myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso", OracleDbType.NVarchar2)).Value = sIndicadorReversoPago;
                myCMD.Parameters.Add(new OracleParameter("pv_moneda", OracleDbType.NVarchar2)).Value = sMoneda;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombresPago;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato", OracleDbType.NVarchar2)).Value = sNumeroContrato;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2)).Value = sNumeroFactura;
                myCMD.Parameters.Add(new OracleParameter("pn_operador", OracleDbType.Decimal)).Value = sOperador;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2)).Value = sProducto;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_password", OracleDbType.NVarchar2)).Value = sSbdPassword;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario", OracleDbType.NVarchar2)).Value = sSbdsUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch", OracleDbType.NVarchar2)).Value = sSecuenciaSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_seguridad", OracleDbType.NVarchar2)).Value = sSeguridad;
                myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado", OracleDbType.Decimal)).Value = sValorPagado;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal", OracleDbType.Decimal)).Value = sValorSubtotal;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = sValorTotal;
                myCMD.Parameters.Add(new OracleParameter("pv_cedularuc", OracleDbType.NVarchar2)).Value = sCedularuc;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_ret", OracleDbType.NVarchar2)).Value = sCodigoAutorizacionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_resultado", OracleDbType.NVarchar2)).Value = sCodigoResultado;
                myCMD.Parameters.Add(new OracleParameter("pv_cod_pago", OracleDbType.NVarchar2)).Value = sCodPago;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
                myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = sDireccion;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_compensacion", OracleDbType.NVarchar2)).Value = sFechaCompensacion;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_ret", OracleDbType.NVarchar2)).Value = sFechaTransaccionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_fechora_switch", OracleDbType.NVarchar2)).Value = sFechoraSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_ret", OracleDbType.NVarchar2)).Value = sHoraTransaccionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2)).Value = sMensaje;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres_ret", OracleDbType.NVarchar2)).Value = sNombresRet;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_ret", OracleDbType.NVarchar2)).Value = sProductoRet;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_ret", OracleDbType.NVarchar2)).Value = sSecuenciaAdquirenteRet;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch_ret", OracleDbType.NVarchar2)).Value = SecuenciaSwitchRet;
                myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2)).Value = sTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_type_trn", OracleDbType.NVarchar2)).Value = sTypeTrn;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total_ret", OracleDbType.Decimal)).Value = sValorTotalRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_add_ret", OracleDbType.Clob)).Value = sXmlAddRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_data_ret", OracleDbType.Clob)).Value = sXmlDataRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_fact", OracleDbType.Clob)).Value = sXmlFact;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_consulta", OracleDbType.Clob)).Value = sXmlReplyConsulta;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_pagos", OracleDbType.Clob)).Value = sXmlReplyPagos;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_coop", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adqui_consul", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSecuenciaAdquiConsul, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDevNumeTransaccion, out sDecimal) ? sDecimal : 0);

                OracleParameter paramterIdTramas = myCMD.Parameters.Add("pn_id_tramas", OracleDbType.Decimal);
                paramterIdTramas.Direction = ParameterDirection.InputOutput;
                paramterIdTramas.Value = new OracleDecimal(Decimal.TryParse(sIdTramas, out sDecimal) ? sDecimal : 0);

                OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter4.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOutIDTramas = Convert.ToString(paramterIdTramas.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterIdTramas.Value);

                sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
                if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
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
        }


        //---05/11/2018
        //----Facilito/FACILITO.asp
        public Boolean GrabarTramaReversoOT(string sAccion, string sTraceSw, string sTokenData, string sXMLAdd, string sXMLData, int sAbaAdquiriente,
                                   string sCodigoAutorizacion, string sCodigoTerminal, string sCodigoTransaccionPago, string sCodigoTransaccionRev, string sDatoFactura,
                                   string sDatosTransaccionOrigi, string sFechaHoraSwitch, string sFechaTransaccion, string sHoraTransaccion,
                                   decimal sImpuestos, byte sIndicadorReversoPago, byte sIndicadorReversoRev, short sMoneda, string sNombres, string sNombresPago, string sNumeroContrato,
                                   string sNumeroFactura, int sOperador, string sProducto, string sReferencia, string sSbdPassword,
                                   string sSbdsUsuario, int sSecuenciaAdquirente, int sSecuenciaSwitch, string sSeguridad, byte sServicioBancario,
                                   decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal,

                                   string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                   string sTipoTrama, string sSecuenciaAdquiConsul, string sIdTramas, int sTimeOUT,

                                   //*****Datos Transacciones OT**
                                   string sCodigoMoneda, string sCodigoProductoOT, string sCodigoOTTransacciones, string sCodigoConcepto, string sCuentaBancos, string sNumeroComprobante,
                                   string sValorEfectivo, string sValorCheque, string sObservaciones, string sCodigoSucursalDestino, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,
                                   
                                   out string sDevFecha, out string sDevNumeTransaccion,
                                   //**************************

                                   out string sCedularuc, out string sCodigoAutorizacionRet, out string sCodigoResultado, out string sCodPago, out decimal sComision,
                                   out string sDireccion, out string sFechaCompensacion,
                                   out string sFechaTransaccionRet, out string sFechoraSwitch, out string sHoraTransaccionRet, out string sMensaje, out string sNombresRet,
                                   out string sProductoRet, out string sSecuenciaAdquirenteRet, out string SecuenciaSwitchRet, out string sTerminal, out string sTypeTrn,
                                   out decimal sValorTotalRet, out string sXmlAddRet, out string sXmlDataRet, out string sXmlFact, out string sXmlReplyConsulta, out string sXmlReplyPagos,

                                    out string sPVError, out string sError)
        {
            string sExceptionWS = "", sOutIDTramas = "";
            sPVError = "";
            sError = "";
            sDevFecha = "";
            sDevNumeTransaccion = "";

            sCedularuc = ""; sCodigoAutorizacionRet = ""; sCodigoResultado = ""; sCodPago = ""; sComision = 0;
            sDireccion = ""; sFechaCompensacion = "";
            sFechaTransaccionRet = ""; sFechoraSwitch = ""; sHoraTransaccionRet = ""; sMensaje = ""; sNombresRet = "";
            sProductoRet = ""; sSecuenciaAdquirenteRet = ""; SecuenciaSwitchRet = ""; sTerminal = ""; sTypeTrn = "";
            sValorTotalRet = 0; sXmlAddRet = ""; sXmlDataRet = ""; sXmlFact = ""; sXmlReplyConsulta = ""; sXmlReplyPagos = "";


            Boolean r = false;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ot_Transaccion", OracleDbType.Decimal)).Value = sCodigoOTTransacciones;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_destino", OracleDbType.Decimal)).Value = sCodigoSucursalDestino;

            myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pd_fecha_transaccion", OracleDbType.Date);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sDevFecha = Convert.ToString(paramter0.Value);
            sDevNumeTransaccion = Convert.ToString(paramter1.Value);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                (new clsWebServicesFACILITO()).sConsultaPagoReversoProduccion(sTraceSw, sTokenData, sXMLAdd, sXMLData, sAbaAdquiriente, sCodigoAutorizacion,
                                                      sCodigoTerminal, int.Parse(sCodigoTransaccionPago), sDatoFactura, sDatosTransaccionOrigi, sFechaHoraSwitch,
                                                      sFechaTransaccion, sHoraTransaccion, sImpuestos, sIndicadorReversoPago, sMoneda, sNombres,
                                                      sNumeroContrato, sNumeroFactura, sOperador, sProducto, sReferencia, sSbdPassword,
                                                      sSbdsUsuario, sSecuenciaAdquirente, sSecuenciaSwitch, sSeguridad, sServicioBancario,
                                                      sValorPagado, sValorSubtotal, sValorTotal, sTipoTrama, sTimeOUT, int.Parse(sCodigoTransaccionRev),

                                                      out sCedularuc, out sCodigoAutorizacionRet, out sCodigoResultado, out sCodPago, out sComision,
                                                      out sDireccion, out sFechaCompensacion, out sFechaTransaccionRet, out sFechoraSwitch, out sHoraTransaccionRet,
                                                      out sMensaje, out sNombresRet, out sProductoRet, out sSecuenciaAdquirenteRet, out SecuenciaSwitchRet, out sTerminal,
                                                      out sTypeTrn, out sValorTotalRet, out sXmlAddRet, out sXmlDataRet, out sXmlFact, out sXmlReplyConsulta,
                                                      out sXmlReplyPagos, out sExceptionWS);
                if (sExceptionWS.Length == 0)
                {
                    if (sCodigoResultado != "000")
                    {
                        sError = "Mensaje WS: <br>" + "Código Resultado: " + sCodigoResultado + "<br>" + sMensaje;

                        myTrans.Rollback();
                        cn.Close();
                        return false;
                    }
                }
                else
                {
                    sError = "Exception: WEB SERVICES<br>" + sExceptionWS;
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_FACILITO.P_GRABA_TRAMAS_FACILITO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_trace_sw", OracleDbType.NVarchar2)).Value = sTraceSw;
                myCMD.Parameters.Add(new OracleParameter("pv_token_data", OracleDbType.NVarchar2)).Value = sTokenData;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_add", OracleDbType.NVarchar2)).Value = sXMLAdd;
                myCMD.Parameters.Add(new OracleParameter("pv_xml_data", OracleDbType.NVarchar2)).Value = sXMLData;
                myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente", OracleDbType.NVarchar2)).Value = sAbaAdquiriente;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion", OracleDbType.NVarchar2)).Value = sCodigoAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion", OracleDbType.NVarchar2)).Value = sCodigoTransaccionPago;
                myCMD.Parameters.Add(new OracleParameter("pv_dato_factura", OracleDbType.NVarchar2)).Value = sDatoFactura;
                myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi", OracleDbType.NVarchar2)).Value = sDatosTransaccionOrigi;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch", OracleDbType.NVarchar2)).Value = sFechaHoraSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion", OracleDbType.NVarchar2)).Value = sFechaTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion", OracleDbType.NVarchar2)).Value = sHoraTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pn_impuestos", OracleDbType.Decimal)).Value = sImpuestos;
                myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso", OracleDbType.NVarchar2)).Value = sIndicadorReversoPago;
                myCMD.Parameters.Add(new OracleParameter("pv_moneda", OracleDbType.NVarchar2)).Value = sMoneda;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2)).Value = sNombresPago;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato", OracleDbType.NVarchar2)).Value = sNumeroContrato;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2)).Value = sNumeroFactura;
                myCMD.Parameters.Add(new OracleParameter("pn_operador", OracleDbType.Decimal)).Value = sOperador;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2)).Value = sProducto;
                myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_password", OracleDbType.NVarchar2)).Value = sSbdPassword;
                myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario", OracleDbType.NVarchar2)).Value = sSbdsUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente", OracleDbType.Decimal)).Value = sSecuenciaAdquirente;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch", OracleDbType.NVarchar2)).Value = sSecuenciaSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_seguridad", OracleDbType.NVarchar2)).Value = sSeguridad;
                myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado", OracleDbType.Decimal)).Value = sValorPagado;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal", OracleDbType.Decimal)).Value = sValorSubtotal;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = sValorTotal;
                myCMD.Parameters.Add(new OracleParameter("pv_cedularuc", OracleDbType.NVarchar2)).Value = sCedularuc;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_ret", OracleDbType.NVarchar2)).Value = sCodigoAutorizacionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_resultado", OracleDbType.NVarchar2)).Value = sCodigoResultado;
                myCMD.Parameters.Add(new OracleParameter("pv_cod_pago", OracleDbType.NVarchar2)).Value = sCodPago;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
                myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = sDireccion;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_compensacion", OracleDbType.NVarchar2)).Value = sFechaCompensacion;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_ret", OracleDbType.NVarchar2)).Value = sFechaTransaccionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_fechora_switch", OracleDbType.NVarchar2)).Value = sFechoraSwitch;
                myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_ret", OracleDbType.NVarchar2)).Value = sHoraTransaccionRet;
                myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2)).Value = sMensaje;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres_ret", OracleDbType.NVarchar2)).Value = sNombresRet;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_ret", OracleDbType.NVarchar2)).Value = sProductoRet;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_ret", OracleDbType.NVarchar2)).Value = sSecuenciaAdquirenteRet;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch_ret", OracleDbType.NVarchar2)).Value = SecuenciaSwitchRet;
                myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2)).Value = sTerminal;
                myCMD.Parameters.Add(new OracleParameter("pv_type_trn", OracleDbType.NVarchar2)).Value = sTypeTrn;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total_ret", OracleDbType.Decimal)).Value = sValorTotalRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_add_ret", OracleDbType.Clob)).Value = sXmlAddRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_data_ret", OracleDbType.Clob)).Value = sXmlDataRet;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_fact", OracleDbType.Clob)).Value = sXmlFact;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_consulta", OracleDbType.Clob)).Value = sXmlReplyConsulta;
                myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_pagos", OracleDbType.Clob)).Value = sXmlReplyPagos;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_coop", OracleDbType.NVarchar2)).Value = sCodigoTerminalCoop;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2)).Value = sTipoTrama;
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adqui_consul", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSecuenciaAdquiConsul, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDevNumeTransaccion, out sDecimal) ? sDecimal : 0);

                OracleParameter paramterIdTramas = myCMD.Parameters.Add("pn_id_tramas", OracleDbType.Decimal);
                paramterIdTramas.Direction = ParameterDirection.InputOutput;
                paramterIdTramas.Value = new OracleDecimal(Decimal.TryParse(sIdTramas, out sDecimal) ? sDecimal : 0);

                OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter4.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOutIDTramas = Convert.ToString(paramterIdTramas.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterIdTramas.Value);

                sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
                if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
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
                if (sError.Length != 0)
                {
                    sError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT <BR>" + sError;
                }
                if (sPVError.Length != 0)
                {
                    sPVError = "MENSAJE BD : PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT <BR>" + sPVError;
                }
                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }


        public DataSet ListaPagos(string sTipoBusqueda, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal,
                                  string sCodigoAgencia, string sCodigoServicio, string sCodigoProducto,
                                  string sFechaInicial, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_PAGOS_SERV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_servicio", OracleDbType.NVarchar2, 200)).Value = sCodigoServicio;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2, 200)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***02/10/2018
        //***FACILITO/FACILITO.aspx
        public DataSet DatosValoresRecargas(string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_VALOR_RECARGAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2, 200)).Value = sCodigoProducto;

            myCMD.Parameters.Add("c_val_recargas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DatosValoresRecargasV2(string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_LISTA_VALOR_RECARGAS_V2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2, 200)).Value = sCodigoProducto;

            myCMD.Parameters.Add("c_val_recargas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***03/10/2018
        //***FACILITO/FACILITO.aspx
        public DataSet DatosImpresionComprobante(string sCodigoEmpresa, string sCodigoAdquirente, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_IMPRESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_adquirente", OracleDbType.Decimal)).Value = sCodigoAdquirente;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_datos_empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***12/10/2018
        //***FACILITO/FACILITO.aspx
        public DataSet DatosConciliacion(string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_CONCILIACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_datos_empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***29/10/2018
        //***FACILITO/FACILITO.aspx
        public DataSet DatosTotales(string sCodigoServicio,string sCodigoProducto, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_DATOS_TOTALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_servicio", OracleDbType.NVarchar2, 200)).Value = sCodigoServicio;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2, 200)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_total", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //---29/01/2020
        //---FACILITO/FACILITO.aspx
        public Boolean GuardaTramaSalida(string sTrace_sw_s, string sToken_data_s, string sXml_add_s,  string sXml_data_s, int sAba_adquirente_s, 
                                   string sCodigo_autorizacion_s, string sCodigo_terminal_s, string sCodigo_transaccion_s, string sDato_factura_s,
                                   string sDatos_transaccion_origi_s, string sFecha_hora_switch_s, string sFecha_transaccion_s, string sHora_transaccion_s,
                                   decimal sImpuestos_s, byte sIndicador_reverso_s, short sMoneda_s, string sNombres_s, string sNumero_contrato_s,
                                   string sNumero_factura_s, int sOperador_s, string sCodigo_producto_s, string sReferencia_s, string sSbd_password_s,
                                   string sSbd_usuario_s, int sSecuencia_adquirente_s, int sSecuencia_switch_s, string sSeguridad_s, byte sServicio_bancario_s,
                                   decimal sValor_pagado_s, decimal sValor_subtotal_s, decimal sValor_total_s, string sTipo_trama, string sEntrada_salida,
                                   string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                   string sCodigoSocio, string sIDProducto, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_GUARDA_TRAMAS_AUDI_S", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_trace_sw_s", OracleDbType.NVarchar2, 5000)).Value = sTrace_sw_s;
            myCMD.Parameters.Add(new OracleParameter("pv_token_data_s", OracleDbType.NVarchar2, 5000)).Value = sToken_data_s;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_add_s", OracleDbType.NVarchar2, 5000)).Value = sXml_add_s;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_data_s", OracleDbType.NVarchar2, 5000)).Value = sXml_data_s;
            myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente_s", OracleDbType.NVarchar2, 5000)).Value = sAba_adquirente_s;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_s", OracleDbType.NVarchar2, 5000)).Value = sCodigo_autorizacion_s;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_s", OracleDbType.NVarchar2, 5000)).Value = sCodigo_terminal_s;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sCodigo_transaccion_s;
            myCMD.Parameters.Add(new OracleParameter("pv_dato_factura_s", OracleDbType.NVarchar2, 5000)).Value = sDato_factura_s;
            myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi_s", OracleDbType.NVarchar2, 5000)).Value = sDatos_transaccion_origi_s;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch_s", OracleDbType.NVarchar2, 5000)).Value = sFecha_hora_switch_s;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sFecha_transaccion_s;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sHora_transaccion_s;
            myCMD.Parameters.Add(new OracleParameter("pn_impuestos_s", OracleDbType.Decimal)).Value = sImpuestos_s;
            myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso_s", OracleDbType.NVarchar2, 5000)).Value = sIndicador_reverso_s;
            myCMD.Parameters.Add(new OracleParameter("pv_moneda_s", OracleDbType.NVarchar2, 5000)).Value = sMoneda_s;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres_s", OracleDbType.NVarchar2, 5000)).Value = sNombres_s;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato_s", OracleDbType.NVarchar2, 5000)).Value = sNumero_contrato_s;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_factura_s", OracleDbType.NVarchar2, 5000)).Value = sNumero_factura_s;
            myCMD.Parameters.Add(new OracleParameter("pn_operador_s", OracleDbType.NVarchar2, 5000)).Value = sOperador_s;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_s", OracleDbType.NVarchar2, 5000)).Value = sCodigo_producto_s;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia_s", OracleDbType.NVarchar2, 5000)).Value = sReferencia_s;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_password_s", OracleDbType.NVarchar2, 5000)).Value = sSbd_password_s;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario_s", OracleDbType.NVarchar2, 5000)).Value = sSbd_usuario_s;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_s", OracleDbType.Decimal)).Value = sSecuencia_adquirente_s;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_switch_s", OracleDbType.Decimal)).Value = sSecuencia_switch_s;
            myCMD.Parameters.Add(new OracleParameter("pv_seguridad_s", OracleDbType.NVarchar2, 5000)).Value = sSeguridad_s;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario_s", OracleDbType.NVarchar2, 5000)).Value = sServicio_bancario_s;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado_s", OracleDbType.Decimal)).Value = sValor_pagado_s;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal_s", OracleDbType.Decimal)).Value = sValor_subtotal_s;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_s", OracleDbType.Decimal)).Value = sValor_total_s;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2, 5000)).Value = sTipo_trama;
            myCMD.Parameters.Add(new OracleParameter("pv_entrada_salida", OracleDbType.NVarchar2, 5000)).Value = sEntrada_salida;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_coop", OracleDbType.NVarchar2, 5000)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            //myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2)).Value = sIDProducto;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        public Boolean GuardaTramaSalidaV2(string sTrace_sw_s, string sToken_data_s, string sXml_add_s, string sXml_data_s, int sAba_adquirente_s,
                                   string sCodigo_autorizacion_s, string sCodigo_terminal_s, string sCodigo_transaccion_s, string sDato_factura_s,
                                   string sDatos_transaccion_origi_s, string sFecha_hora_switch_s, string sFecha_transaccion_s, string sHora_transaccion_s,
                                   decimal sImpuestos_s, byte sIndicador_reverso_s, short sMoneda_s, string sNombres_s, string sNumero_contrato_s,
                                   string sNumero_factura_s, int sOperador_s, string sCodigo_producto_s, string sReferencia_s, string sSbd_password_s,
                                   string sSbd_usuario_s, int sSecuencia_adquirente_s, int sSecuencia_switch_s, string sSeguridad_s, byte sServicio_bancario_s,
                                   decimal sValor_pagado_s, decimal sValor_subtotal_s, decimal sValor_total_s, string sTipo_trama, string sEntrada_salida,
                                   string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                   string sCodigoSocio, string sIDProducto, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_GUARDA_TRAMAS_AUDI_S_V2", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_trace_sw_s", OracleDbType.NVarchar2, 5000)).Value = sTrace_sw_s;
            myCMD.Parameters.Add(new OracleParameter("pv_token_data_s", OracleDbType.NVarchar2, 5000)).Value = sToken_data_s;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_add_s", OracleDbType.NVarchar2, 5000)).Value = sXml_add_s;
            myCMD.Parameters.Add(new OracleParameter("pv_xml_data_s", OracleDbType.NVarchar2, 5000)).Value = sXml_data_s;
            myCMD.Parameters.Add(new OracleParameter("pv_aba_adquirente_s", OracleDbType.NVarchar2, 5000)).Value = sAba_adquirente_s;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_s", OracleDbType.NVarchar2, 5000)).Value = sCodigo_autorizacion_s;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal_s", OracleDbType.NVarchar2, 5000)).Value = sCodigo_terminal_s;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sCodigo_transaccion_s;
            myCMD.Parameters.Add(new OracleParameter("pv_dato_factura_s", OracleDbType.NVarchar2, 5000)).Value = sDato_factura_s;
            myCMD.Parameters.Add(new OracleParameter("pv_datos_transaccion_origi_s", OracleDbType.NVarchar2, 5000)).Value = sDatos_transaccion_origi_s;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_hora_switch_s", OracleDbType.NVarchar2, 5000)).Value = sFecha_hora_switch_s;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sFecha_transaccion_s;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_s", OracleDbType.NVarchar2, 5000)).Value = sHora_transaccion_s;
            myCMD.Parameters.Add(new OracleParameter("pn_impuestos_s", OracleDbType.Decimal)).Value = sImpuestos_s;
            myCMD.Parameters.Add(new OracleParameter("pv_indicador_reverso_s", OracleDbType.NVarchar2, 5000)).Value = sIndicador_reverso_s;
            myCMD.Parameters.Add(new OracleParameter("pv_moneda_s", OracleDbType.NVarchar2, 5000)).Value = sMoneda_s;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres_s", OracleDbType.NVarchar2, 5000)).Value = sNombres_s;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_contrato_s", OracleDbType.NVarchar2, 5000)).Value = sNumero_contrato_s;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_factura_s", OracleDbType.NVarchar2, 5000)).Value = sNumero_factura_s;
            myCMD.Parameters.Add(new OracleParameter("pn_operador_s", OracleDbType.NVarchar2, 5000)).Value = sOperador_s;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_s", OracleDbType.NVarchar2, 5000)).Value = sCodigo_producto_s;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia_s", OracleDbType.NVarchar2, 5000)).Value = sReferencia_s;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_password_s", OracleDbType.NVarchar2, 5000)).Value = sSbd_password_s;
            myCMD.Parameters.Add(new OracleParameter("pv_sbd_usuario_s", OracleDbType.NVarchar2, 5000)).Value = sSbd_usuario_s;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_s", OracleDbType.Decimal)).Value = sSecuencia_adquirente_s;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_switch_s", OracleDbType.Decimal)).Value = sSecuencia_switch_s;
            myCMD.Parameters.Add(new OracleParameter("pv_seguridad_s", OracleDbType.NVarchar2, 5000)).Value = sSeguridad_s;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario_s", OracleDbType.NVarchar2, 5000)).Value = sServicio_bancario_s;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_pagado_s", OracleDbType.Decimal)).Value = sValor_pagado_s;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_subtotal_s", OracleDbType.Decimal)).Value = sValor_subtotal_s;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_s", OracleDbType.Decimal)).Value = sValor_total_s;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2, 5000)).Value = sTipo_trama;
            myCMD.Parameters.Add(new OracleParameter("pv_entrada_salida", OracleDbType.NVarchar2, 5000)).Value = sEntrada_salida;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_coop", OracleDbType.NVarchar2, 5000)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2)).Value = sIDProducto;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        //---29/01/2020
        //---FACILITO/FACILITO.aspx
        public Boolean GuardaTramaEntrada(string sEntrada_salida, string sCedularuc_e, string sCodigo_autorizacion_e, string sCodigo_resultado_e, string sCod_pago_e,
                                          Decimal sComision_e, string sDireccion_e, string sFecha_compensacion_e, string sFecha_transaccion_e,
                                          string sFechora_switch_e, string sHora_transaccion_e, string sMensaje_e, string sNombre_e, string sCodigoProducto_e,
                                          string sSecuencia_adquirente_e, string sSecuencia_switch_e, string sTerminal_e, string sType_trn_e, Decimal sValor_total_e,
                                          string sXml_add_e, string sXml_data_e, string sXml_fact_e, string sXml_reply_consulta_e, string sXml_reply_pagos_e, 
                                          string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                          string sCodigoSocio, string sIDTramas,string sTipoTrama, string sServicioBancario,string sIDProducto, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_GUARDA_TRAMAS_AUDI_E", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_entrada_salida", OracleDbType.NVarchar2, 5000)).Value = sEntrada_salida;
            myCMD.Parameters.Add(new OracleParameter("pv_cedularuc_e", OracleDbType.NVarchar2, 5000)).Value = sCedularuc_e;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_e", OracleDbType.NVarchar2, 5000)).Value = sCodigo_autorizacion_e;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_resultado_e", OracleDbType.NVarchar2, 5000)).Value = sCodigo_resultado_e;
            myCMD.Parameters.Add(new OracleParameter("pv_cod_pago_e", OracleDbType.NVarchar2, 5000)).Value = sCod_pago_e;
            myCMD.Parameters.Add(new OracleParameter("pn_comision_e", OracleDbType.Decimal)).Value = sComision_e;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion_e", OracleDbType.NVarchar2, 5000)).Value = sDireccion_e;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_compensacion_e", OracleDbType.NVarchar2, 5000)).Value = sFecha_compensacion_e;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_e", OracleDbType.NVarchar2, 5000)).Value = sFecha_transaccion_e;
            myCMD.Parameters.Add(new OracleParameter("pv_fechora_switch_e", OracleDbType.NVarchar2, 5000)).Value = sFechora_switch_e;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_e", OracleDbType.NVarchar2, 5000)).Value = sHora_transaccion_e;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje_e", OracleDbType.NVarchar2, 5000)).Value = sMensaje_e;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_e", OracleDbType.NVarchar2, 5000)).Value = sNombre_e;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_e", OracleDbType.NVarchar2, 5000)).Value = sCodigoProducto_e;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_e", OracleDbType.Decimal)).Value = sSecuencia_adquirente_e;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch_e", OracleDbType.NVarchar2, 5000)).Value = sSecuencia_switch_e;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_e", OracleDbType.NVarchar2, 5000)).Value = sTerminal_e;
            myCMD.Parameters.Add(new OracleParameter("pv_type_trn_e", OracleDbType.NVarchar2, 5000)).Value = sType_trn_e;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_e", OracleDbType.Decimal)).Value = sValor_total_e;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_add_e", OracleDbType.Clob)).Value = sXml_add_e;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_data_e", OracleDbType.Clob)).Value = sXml_data_e;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_fact_e", OracleDbType.Clob)).Value = sXml_fact_e;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_consulta_e", OracleDbType.Clob)).Value = sXml_reply_consulta_e;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_pagos_e", OracleDbType.Clob)).Value = sXml_reply_pagos_e;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_coop", OracleDbType.NVarchar2, 5000)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_id_tramas", OracleDbType.Decimal)).Value = sIDTramas;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2,10)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
            // myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2)).Value = sIDProducto;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        public Boolean GuardaTramaEntradaV2(string sEntrada_salida, string sCedularuc_e, string sCodigo_autorizacion_e, string sCodigo_resultado_e, string sCod_pago_e,
                                          Decimal sComision_e, string sDireccion_e, string sFecha_compensacion_e, string sFecha_transaccion_e,
                                          string sFechora_switch_e, string sHora_transaccion_e, string sMensaje_e, string sNombre_e, string sCodigoProducto_e,
                                          string sSecuencia_adquirente_e, string sSecuencia_switch_e, string sTerminal_e, string sType_trn_e, Decimal sValor_total_e,
                                          string sXml_add_e, string sXml_data_e, string sXml_fact_e, string sXml_reply_consulta_e, string sXml_reply_pagos_e,
                                          string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminalCoop,
                                          string sCodigoSocio, string sIDTramas, string sTipoTrama, string sServicioBancario, string sIDProducto, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_FACILITO.P_GUARDA_TRAMAS_AUDI_E_V2", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_entrada_salida", OracleDbType.NVarchar2, 5000)).Value = sEntrada_salida;
            myCMD.Parameters.Add(new OracleParameter("pv_cedularuc_e", OracleDbType.NVarchar2, 5000)).Value = sCedularuc_e;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_autorizacion_e", OracleDbType.NVarchar2, 5000)).Value = sCodigo_autorizacion_e;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_resultado_e", OracleDbType.NVarchar2, 5000)).Value = sCodigo_resultado_e;
            myCMD.Parameters.Add(new OracleParameter("pv_cod_pago_e", OracleDbType.NVarchar2, 5000)).Value = sCod_pago_e;
            myCMD.Parameters.Add(new OracleParameter("pn_comision_e", OracleDbType.Decimal)).Value = sComision_e;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion_e", OracleDbType.NVarchar2, 5000)).Value = sDireccion_e;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_compensacion_e", OracleDbType.NVarchar2, 5000)).Value = sFecha_compensacion_e;
            myCMD.Parameters.Add(new OracleParameter("pv_fecha_transaccion_e", OracleDbType.NVarchar2, 5000)).Value = sFecha_transaccion_e;
            myCMD.Parameters.Add(new OracleParameter("pv_fechora_switch_e", OracleDbType.NVarchar2, 5000)).Value = sFechora_switch_e;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_transaccion_e", OracleDbType.NVarchar2, 5000)).Value = sHora_transaccion_e;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje_e", OracleDbType.NVarchar2, 5000)).Value = sMensaje_e;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_e", OracleDbType.NVarchar2, 5000)).Value = sNombre_e;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto_e", OracleDbType.NVarchar2, 5000)).Value = sCodigoProducto_e;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_adquirente_e", OracleDbType.Decimal)).Value = sSecuencia_adquirente_e;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_switch_e", OracleDbType.NVarchar2, 5000)).Value = sSecuencia_switch_e;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_e", OracleDbType.NVarchar2, 5000)).Value = sTerminal_e;
            myCMD.Parameters.Add(new OracleParameter("pv_type_trn_e", OracleDbType.NVarchar2, 5000)).Value = sType_trn_e;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_total_e", OracleDbType.Decimal)).Value = sValor_total_e;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_add_e", OracleDbType.Clob)).Value = sXml_add_e;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_data_e", OracleDbType.Clob)).Value = sXml_data_e;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_fact_e", OracleDbType.Clob)).Value = sXml_fact_e;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_consulta_e", OracleDbType.Clob)).Value = sXml_reply_consulta_e;
            myCMD.Parameters.Add(new OracleParameter("pc_xml_reply_pagos_e", OracleDbType.Clob)).Value = sXml_reply_pagos_e;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal_coop", OracleDbType.NVarchar2, 5000)).Value = sCodigoTerminalCoop;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_id_tramas", OracleDbType.Decimal)).Value = sIDTramas;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2, 10)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_bancario", OracleDbType.NVarchar2)).Value = sServicioBancario;
            myCMD.Parameters.Add(new OracleParameter("pv_id_producto", OracleDbType.NVarchar2)).Value = sIDProducto;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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
    }
}
