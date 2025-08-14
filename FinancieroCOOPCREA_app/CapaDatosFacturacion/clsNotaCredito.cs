using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Diagnostics;

namespace CapaDatosFacturacion
{
    public class clsNotaCredito : clsConectar
    {
        //--Walter Acevedo
        //--28/06/2021
        public clsNotaCredito(objGeneral obj)
            : base(obj)
        { }

        //--28/21/2017
        //--Facturacion/FactNotasCredito.aspx
        public DataSet _listaFacturas(string sTipoBusqueda, string sFiltro, string sFechaInicial, string sFechaFinal, string sDocumento, string sEstablecimiento,
                                    string sPuntoEmision, string sSecuencial, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FACTURACION.P_BUSCA_FACTURAS_NOTA_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_documento", OracleDbType.NVarchar2)).Value = sDocumento;
            myCMD.Parameters.Add(new OracleParameter("pv_establecimiento", OracleDbType.NVarchar2)).Value = sEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("pv_puntoemision", OracleDbType.NVarchar2)).Value = sPuntoEmision;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencial", OracleDbType.NVarchar2)).Value = sSecuencial;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATO_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***23/11/2020
        //****Facturacion/FactNotasCreditoTransa.aspx
        public Boolean _guardarNotaCreditoTransa(string sAccion, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal, string sCodigoAgencia,
                                                  string sCodigoProductoTN, string sCodigoTransaccionTN, string sCodigoConceptoTN, string sCuentaBancos, string sNumeroCuenta,
                                                  string sIdentificacion, string sNumeroComprobante, string sValorEfectivo, string sValorCheque, string sObservaciones, string sNombreMaquina,
                                                  string sCodigoUsuario, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa, string sCuentaContable, DataTable dtDinero, DataTable dtSeries,
                                                  string sValorTransaCodDesglose, out string sDevFechaTN, out string sDevConcepTN, out string sDevNumeTransaccionTN,
                                                  //---

                                                  //----OTRAS TRANSACCIONES--
                                                  string sCodigoOTTransaccionesOT, string sCodigoConceptoOT, string sCuentaBancosOT, string sNumeroComprobanteOT, string sValorEfectivoOT,
                                                  string sValorChequeOT, string sObservacionesOT, string sCodigoSucursalDestinoOT,
                                                  DataTable dtDineroOT, out string sDevFechaOT, out string sDevNumeTransaccionOT,

                                                  //--DATOS TRANSACCION NOTA DE CREDITO
                                                  string sTipoTransaccion, string sDocumentoFact, string sEstablecimientoFact, string sPuntoEmisionFact, string sSecuenciaFact,
                                                  string sCuenNumeroCuenta, string sCodigoSocio, string sValorTotal, string sObservacionesNC, string sEstado, string sDocumentoNC,
                                                  string sEstablecimientoNC, string sPuntoEmisionNC, string sSecuencialNC,

                                                  //--DATOS NOTA CREDITO CAB
                                                  string sRucEmpresa, string sAmbiente, string sRazonSocial, string sNombreComercial, string sDirMatriz, string sFechaEmision,
                                                  string sDirEstablecimiento, string sContribEspecial, string sObligadoContabil, string sTipoIdenComprador, string sRazonSocialComprador,
                                                  string sIdentComprador, string sTotSinImpuestos, string sTotDescuentos, string sDescuentoAdicional, string sPropina, string sImporteTot,
                                                  string sMoneda, string sGuiaRemision, string sCodDocModificado, string sNroModificado, string sFechaModificado, string sMotivo,
                                                  string sDireccion, string sTelefono, string sEmail, string sNomCampoadd1, string sValCampoadd1, string sNomCampoadd2, string sValCampoadd2,
                                                  string sClaveAcceso, string sNroAutoriza, string sMensError, string sEnviadoSri, string sFechaAutoriza, string sArchivoXml,
                                                  string sArchivoPdf, string sSubTotConIva, string sSubTotSinIva, string sIvaValor,

                                                  //--DATOS NOTA CREDITO DET 
                                                  DataTable dt, string SCodImpIva, string sCodPorcIva, string sBaseImpIva, string sValIva, string sCodImpIce, string sCodPorcIce, string sTarifIce,
                                                  string sBaseImpIce, string sValIce, string sCodAux, string sNomCampoadd3, string sValCamapoAdd3,


                                                  out string sPVError, out string sError)
        {
            Boolean r = false;
            Decimal sDecimal;
            sDevFechaTN = "";
            sDevConcepTN = "";
            sDevNumeTransaccionTN = "";
            sDevFechaOT = "";
            sDevNumeTransaccionOT = "";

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
                if (sTipoTransaccion == "TN")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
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
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                    myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                    myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

                    OracleParameter paramter0 = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
                    paramter0.Direction = ParameterDirection.Output;

                    OracleParameter paramterConcep = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);
                    paramterConcep.Direction = ParameterDirection.Output;

                    OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
                    paramter2.Direction = ParameterDirection.Output;

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sDevFechaTN = paramter0.Value.ToString();

                    sDevConcepTN = Convert.ToString(paramterConcep.Value);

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

                if (sTipoTransaccion == "OT")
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

                //--GUARDA LA NOTA DE CREDITO
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_FACTURACION.P_NOTACRED_ELECTRO_CAB";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sAmbiente, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 2)).Value = sDocumentoNC;
                myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimientoNC;
                myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmisionNC;
                myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencialNC;
                myCMD.Parameters.Add(new OracleParameter("lv_razonsocial", OracleDbType.NVarchar2, 60)).Value = sRazonSocial;
                myCMD.Parameters.Add(new OracleParameter("lv_nombrecomercial", OracleDbType.NVarchar2, 60)).Value = sNombreComercial;
                myCMD.Parameters.Add(new OracleParameter("lv_dirmatriz", OracleDbType.NVarchar2, 60)).Value = sDirMatriz;
                myCMD.Parameters.Add(new OracleParameter("ld_fechaemision", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaEmision).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("lv_direstablecimiento", OracleDbType.NVarchar2, 60)).Value = sDirEstablecimiento;
                myCMD.Parameters.Add(new OracleParameter("ln_contribuyenteespecial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sContribEspecial, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("lv_obligadocontabilidad", OracleDbType.NVarchar2, 2)).Value = sObligadoContabil;
                myCMD.Parameters.Add(new OracleParameter("lv_tipoidentificacioncomprador", OracleDbType.NVarchar2, 2)).Value = sTipoIdenComprador;
                myCMD.Parameters.Add(new OracleParameter("lv_razonsocialcomprador", OracleDbType.NVarchar2, 180)).Value = sRazonSocialComprador;
                myCMD.Parameters.Add(new OracleParameter("lv_identificacioncomprador", OracleDbType.NVarchar2, 13)).Value = sIdentComprador;
                myCMD.Parameters.Add(new OracleParameter("ln_totalsinimpuestos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotSinImpuestos, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("ln_totaldescuentos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotDescuentos, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("ln_descuentoadicional", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescuentoAdicional, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("ln_propina", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPropina, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("ln_importetotal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sImporteTot, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("lv_moneda", OracleDbType.NVarchar2, 30)).Value = sMoneda;
                myCMD.Parameters.Add(new OracleParameter("lv_guiaremision", OracleDbType.NVarchar2, 40)).Value = sGuiaRemision;
                myCMD.Parameters.Add(new OracleParameter("lv_coddocmodificado", OracleDbType.NVarchar2, 2)).Value = sCodDocModificado;
                myCMD.Parameters.Add(new OracleParameter("lv_numero_modificado", OracleDbType.NVarchar2, 47)).Value = sNroModificado;
                myCMD.Parameters.Add(new OracleParameter("ld_fecha_modificado", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaModificado).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("lv_motivo", OracleDbType.NVarchar2, 3000)).Value = sMotivo;
                myCMD.Parameters.Add(new OracleParameter("lv_direccion", OracleDbType.NVarchar2, 134)).Value = sDireccion;
                myCMD.Parameters.Add(new OracleParameter("lv_telefono", OracleDbType.NVarchar2, 30)).Value = sTelefono;
                myCMD.Parameters.Add(new OracleParameter("lv_email", OracleDbType.NVarchar2, 800)).Value = sEmail;
                myCMD.Parameters.Add(new OracleParameter("lv_nombre_campoadd1", OracleDbType.NVarchar2, 25)).Value = sNomCampoadd1;
                myCMD.Parameters.Add(new OracleParameter("lv_valor_campoadd1", OracleDbType.NVarchar2, 275)).Value = sValCampoadd1;
                myCMD.Parameters.Add(new OracleParameter("lv_nombre_campoadd2", OracleDbType.NVarchar2, 25)).Value = sNomCampoadd2;
                myCMD.Parameters.Add(new OracleParameter("lv_valor_campoadd2", OracleDbType.NVarchar2, 275)).Value = sValCampoadd2;
                myCMD.Parameters.Add(new OracleParameter("lv_clave_acceso", OracleDbType.NVarchar2, 300)).Value = sClaveAcceso;
                myCMD.Parameters.Add(new OracleParameter("lv_numero_autorizacion", OracleDbType.NVarchar2, 300)).Value = sNroAutoriza;
                myCMD.Parameters.Add(new OracleParameter("lv_mensaje_error", OracleDbType.NVarchar2, 3000)).Value = sMensError;
                myCMD.Parameters.Add(new OracleParameter("lv_enviado_sri", OracleDbType.NVarchar2, 300)).Value = sEnviadoSri;
                myCMD.Parameters.Add(new OracleParameter("ld_fecha_autorizacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaAutoriza).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("lv_archivo_xml", OracleDbType.NVarchar2, 300)).Value = sArchivoXml;
                myCMD.Parameters.Add(new OracleParameter("lv_archivo_pdf", OracleDbType.NVarchar2, 300)).Value = sArchivoPdf;
                myCMD.Parameters.Add(new OracleParameter("ln_subtotalcon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSubTotConIva, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("ln_subtotalsin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSubTotSinIva, out sDecimal) ? sDecimal : 0);


                OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                int TarifaIva = int.Parse(sIvaValor);

                if (r && sError.Trim().Length == 0)
                {
                    if (dt != null)// && snumComm.Trim().Length == 0)
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_FACTURACION.P_NOTACRED_ELECTRO_DET";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 20)).Value = sRucEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
                            myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 2)).Value = sDocumentoNC;
                            myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimientoNC;
                            myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmisionNC;
                            myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 10)).Value = sSecuencialNC;
                            myCMD.Parameters.Add(new OracleParameter("lv_codigoprincipal", OracleDbType.NVarchar2, 30)).Value = dt.Rows[i]["CODIGOPRINCIPAL"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("lv_descripcion", OracleDbType.NVarchar2, 300)).Value = dt.Rows[i]["DESCRIPCION"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("ln_cantidad", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CANTIDAD"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("ln_precio", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["PRECIO"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("ln_descuento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["DESCUENTO"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("ln_preciototalsinimpuesto", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["COSTO"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("ln_codimpuestoiva", OracleDbType.Decimal)).Value = SCodImpIva;
                            myCMD.Parameters.Add(new OracleParameter("ln_codigoporcentajeiva", OracleDbType.Decimal)).Value = sCodPorcIva;
                            myCMD.Parameters.Add(new OracleParameter("ln_tarifaiva", OracleDbType.Decimal)).Value = dt.Rows[i]["TARIFAIVA"].ToString().Equals("S") ? TarifaIva : 0;
                            myCMD.Parameters.Add(new OracleParameter("ln_baseimponibleiva", OracleDbType.Decimal)).Value = sBaseImpIva;
                            myCMD.Parameters.Add(new OracleParameter("ln_valoriva", OracleDbType.Decimal)).Value = sValIva;
                            myCMD.Parameters.Add(new OracleParameter("ln_codimpuestoice", OracleDbType.Decimal)).Value = sCodImpIce;
                            myCMD.Parameters.Add(new OracleParameter("ln_codigoporcentajeice", OracleDbType.Decimal)).Value = sCodPorcIce;
                            myCMD.Parameters.Add(new OracleParameter("ln_tarifaice", OracleDbType.Decimal)).Value = sTarifIce;
                            myCMD.Parameters.Add(new OracleParameter("ln_baseimponibleice", OracleDbType.Decimal)).Value = sBaseImpIce;
                            myCMD.Parameters.Add(new OracleParameter("ln_valorice", OracleDbType.Decimal)).Value = sValIce;
                            myCMD.Parameters.Add(new OracleParameter("lv_codigoaux", OracleDbType.NVarchar2, 30)).Value = sCodAux;
                            myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd1", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd1;
                            myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd1", OracleDbType.NVarchar2, 300)).Value = sValCampoadd1;
                            myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd2", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd2;
                            myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd2", OracleDbType.NVarchar2, 300)).Value = sValCampoadd2;
                            myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd3", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd3;
                            myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd3", OracleDbType.NVarchar2, 300)).Value = sValCamapoAdd3;

                            paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 300);
                            paramter1.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                            if (!r || sError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                }
                //---

                //**************************DATOS NOTA DE CREDITO*****************************
                //***************************************************************************************
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_FACTURACION.P_GUARDAR_TRANSA_NOTAS_CREDITO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_documento_fact", OracleDbType.NVarchar2)).Value = sDocumentoFact;
                myCMD.Parameters.Add(new OracleParameter("pv_establecimiento_fact", OracleDbType.NVarchar2)).Value = sEstablecimientoFact;
                myCMD.Parameters.Add(new OracleParameter("pv_puntoemision_fact", OracleDbType.NVarchar2)).Value = sPuntoEmisionFact;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencial_fact", OracleDbType.NVarchar2)).Value = sSecuenciaFact;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_transaccion", OracleDbType.NVarchar2)).Value = sTipoTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN.Trim().Length == 0? "0" : sDevNumeTransaccionTN;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sDevNumeTransaccionOT.Trim().Length == 0 ? "0" : sDevNumeTransaccionOT;
                myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = sValorTotal;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservacionesNC;
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
                myCMD.Parameters.Add(new OracleParameter("pv_documento_nc", OracleDbType.NVarchar2)).Value = sDocumentoNC;
                myCMD.Parameters.Add(new OracleParameter("pv_establecimiento_nc", OracleDbType.NVarchar2)).Value = sEstablecimientoNC;
                myCMD.Parameters.Add(new OracleParameter("pv_puntoemision_nc", OracleDbType.NVarchar2)).Value = sPuntoEmisionNC;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencial_nc", OracleDbType.NVarchar2)).Value = sSecuencialNC;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

                OracleParameter paramterErrorTransa = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterErrorTransa.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorTransa.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTransa.Value.ToString();
                if (!r || sError.Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //************FIN GUARDAR DATOS TRANSACCIONES******

                myTrans.Commit();
                cn.Close();
                return r;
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

                sError = "Exception CAPA : " + ex.Message + "ERRO: " + sError +" MENSAJE BD: " + sPVError + " linea: " + linea ;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }
    }
}
