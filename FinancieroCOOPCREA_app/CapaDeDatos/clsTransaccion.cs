using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using System.Data.SqlClient;

namespace CapaDeDatos
{
    public class clsTransaccion : clsConectar
    {
        public clsTransaccion(objGeneral obj)
            : base(obj)
        { }


        public Boolean GrabarTransaccion(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente,
                                         string sCodigoSucursal, string sCodigoAgencia, string sCodigoProducto,
                                         string sCodigoTransaccion, string sCodigoConcepto, string sCuentaBancos,
                                         string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                         string sValorEfectivo, string sValorCheque, string sObservaciones,
                                         string sMaquina, string sCodigoUsuario, DataTable dtDinero,
                                         DataTable dtCheques, DataTable dtSeries, string sValorTransaCodDesglose,
                                         string sNombrePersonaRealizaTransa, string sCedulaPersonaRealizaTransa,
                                         string sCodigoBloqueo, string sNumeroAutorizacion, string sCuentaContable, string tipoIdPersRealizaTransa,
                                         DataSet ds,
                                         out string sDevNumeTransaccion, out string sPVError,
                                         out string sDevFecha, out string sDevConcep, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD;
            Boolean r = true;
            sPVError = "";
            sError = "";
            sDevNumeTransaccion = "";
            sDevFecha = "";
            sDevConcep = "";

            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            /*cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;*/

            if (sNumeroAutorizacion.Length != 0)
            {
                myCMD.CommandText = "P_DESBLOQUEA_CTA";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Desbloqueo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Bloqueo", OracleDbType.Decimal)).Value = sCodigoBloqueo;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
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

            /*cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;*/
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

            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("pv_id_pers_realiza_transa", OracleDbType.NVarchar2, 200)).Value = tipoIdPersRealizaTransa;
            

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
                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter2.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        //sPVError = Convert.ToString(paramter2.Value);
                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                if (dtCheques != null)
                    for (int i = 0; i < dtCheques.Rows.Count; i++)
                    {
                        if (dtCheques.Rows[i]["Valor"].ToString().Trim().Length != 0)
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
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["Bancos"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Efectiviza", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["PE"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NumCheque"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NumCuenta"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(dtCheques.Rows[i]["Valor"].ToString(), out sDecimal) ? sDecimal : 0;
                            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramter2.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            //sPVError = Convert.ToString(paramter2.Value);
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
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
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


                if (sNumeroAutorizacion.Length != 0)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SERVICIOS_WEB.P_GENERA_TRANSA_AUTORIZA";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_autorizacion", OracleDbType.NVarchar2, 200)).Value = sNumeroAutorizacion;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccion;

                    paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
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
                //if (sCodigoProducto.ToString()  == "1" && sCodigoTransaccion.ToString() == "3" && sCodigoConcepto.ToString() =="27")
                if (ds.Tables.Count>0) // TRANSACCION POR SPI SPL
                {                    
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_GUARDA_TRANSA_SPI_SPL";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVIMIENTO", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                    myCMD.Parameters.Add(new OracleParameter("PN_TIPO_INSTITUCION_FINANCIERA", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[0]["Column1"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION_FINANCIERA", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[0]["Column2"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_BENEFICIARIO_ORDENANTE", OracleDbType.NVarchar2, 500)).Value = ds.Tables["DETALLE"].Rows[0]["Column3"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_CTA_BENEFICIARIO_ORDENANTE", OracleDbType.NVarchar2, 200)).Value = ds.Tables["DETALLE"].Rows[0]["Column4"].ToString();


                    paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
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





                /*
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TRANSACCIONES.P_GUARDA_DATOS_SOCIO_SINDICATO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                myCMD.Parameters.Add(new OracleParameter("pv_identificacion", OracleDbType.NVarchar2)).Value = sIdentificacionSocioCuenta;
                myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2, 200)).Value = sNombresSocioCuenta;
                myCMD.Parameters.Add(new OracleParameter("pv_apellidos", OracleDbType.NVarchar2)).Value = sApellidosSocioCuenta;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObservacionesCuenta;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;

                paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }*/

                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public Boolean GrabarTransaccionOT(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSucursal,
                                    string sCodigoAgencia, string sCodigoOTTransacciones, string sCodigoConcepto,
                                    string sCuentaBancos, string sNumeroComprobante, string sValorEfectivo,
                                    string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                    string sCodigoSucursalDestino, DataTable dtDinero, DataTable dtCheques,

                                    DataTable dtSeries, string sCodigoProductoOT, string sValorTransaCodDesglose,
                                    string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa, 
                                    string sNumeroTransaccion, string sReverso, string sNumeroTranasAnt,
                                    out string sDevFecha, out string sDevNumeTransaccion, out string sPVError,
                                    out string sError)
        {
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
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_destino", OracleDbType.Decimal)).Value = sCodigoSucursalDestino;

            myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pd_fecha_transaccion", OracleDbType.Date);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTransac", OracleDbType.Decimal)).Value = sNumeroTransaccion;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sDevFecha = Convert.ToString(paramter0.Value);
            sDevNumeTransaccion = Convert.ToString(paramter1.Value);
            //sPVError = Convert.ToString(paramter2.Value);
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
                        //sPVError = Convert.ToString(paramter2.Value);
                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                if (dtCheques != null)
                    for (int i = 0; i < dtCheques.Rows.Count; i++)
                    {
                        if (dtCheques.Rows[i]["PE"].ToString().Trim().Length != 0)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES_OT";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["Bancos"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Efectiviza", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["PE"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NumCheque"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NumCuenta"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(dtCheques.Rows[i]["Valor"].ToString(), out sDecimal) ? sDecimal : 0;
                            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                            paramter2.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            //sPVError = Convert.ToString(paramter2.Value);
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
                        myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_SERIES_BILL_OT";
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

                if (sReverso == "S")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_GENERA_MOVIMIENTOS.P_ACTUALIZA_REVERSO_OT";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx_ant", OracleDbType.Decimal)).Value = sNumeroTranasAnt;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    if (!r || sError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }


                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }


        public Boolean GrabarTransferenciaCuentas(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal,
                                string sCodigoAgencia, string sCodigoProductoOrigen, string sCodigoTrasferenciaOrigen, string sCodigoConceptoOrigen,
                                string sNumCuentaOrigen, string sNumLibretaOrigen, string sCodigoProductoDestino, string sCodigoTrasferenciaDestino,
                                string sCodigoConceptoDestino, string sNumCuentaDestino, string sNumLibretaDestino, string sIdOrigen, string sIdDestino,
                                string sNumComprobante, string sValorTransferir, string sObservaciones, string sHost, string sUsuario,
                                out string sNumTransOrigen, out string sNumTransDestino, out string sNumTransferencia, out string sLicitud, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABAR_TRANSFERENCIA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto_Origen", OracleDbType.Decimal)).Value = sCodigoProductoOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion_Origen", OracleDbType.Decimal)).Value = sCodigoTrasferenciaOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_Origen", OracleDbType.Decimal)).Value = sCodigoConceptoOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta_Origen", OracleDbType.Decimal)).Value = sNumCuentaOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Libreta_Origen", OracleDbType.NVarchar2, 200)).Value = sNumLibretaOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto_Dest", OracleDbType.Decimal)).Value = sCodigoProductoDestino;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion_Dest", OracleDbType.Decimal)).Value = sCodigoTrasferenciaDestino;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_Dest", OracleDbType.Decimal)).Value = sCodigoConceptoDestino;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta_Dest", OracleDbType.Decimal)).Value = sNumCuentaDestino;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Libreta_Dest", OracleDbType.NVarchar2, 200)).Value = sNumLibretaDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion_Origen", OracleDbType.NVarchar2, 200)).Value = sIdOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion_dest", OracleDbType.NVarchar2, 200)).Value = sIdDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2, 200)).Value = sNumComprobante;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Transferido", OracleDbType.Decimal)).Value = sValorTransferir;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.NVarchar2)).Value = sUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_NumeroTrx_Origen", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx_Destino", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_Numero_Transferencia", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;

            OracleParameter paramter4 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter4.Direction = ParameterDirection.Output;

            OracleParameter paramterLicitud = myCMD.Parameters.Add("Pv_licitud", OracleDbType.NVarchar2, 200);
            paramterLicitud.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sNumTransOrigen = Convert.ToString(paramter1.Value);
            sNumTransDestino = Convert.ToString(paramter2.Value);
            sNumTransferencia = Convert.ToString(paramter3.Value);
            //sPVError = Convert.ToString(paramter4.Value);
            sPVError = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();
            sLicitud = paramterLicitud.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterLicitud.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public DataSet CargarP_DATOS_LICITUD_FONDOS(string sNumCuenta, string sCodigoProducto, string scodigoMoneda, string sCodigoEmpresa, string sSecuencia, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_DATOS_LICITUD_FONDOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = scodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_secuencia", OracleDbType.Decimal)).Value = sSecuencia;

            myCMD.Parameters.Add("C_LICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_LISTA_TRANSACCIONES_TN(string sCodigoEmpresa, string scodigoMoneda, string sCodigoProducto, string sNumCuenta,
                                                        string sFechaInicio, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_LISTA_TRANSACCIONES_TN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = scodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_Inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicio).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_Final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add("C_LISTA_TRANSACCIONES_TN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_BUSCA_TRANSACCIONES_TN(string sCodigoEmpresa, string scodigoMoneda, string sCodigoProducto, string sNumCuenta,
                                                        string sNumeroTra, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_BUSCA_TRANSACCIONES_TN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = scodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sNumeroTra;

            myCMD.Parameters.Add("C_TRANSACCION_TN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BILLETES_100", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_ADIC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DESGLOSE_MONEDA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DESGLOSE_CHEQUES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_LISTA_TRANSACCIONES_OT(string sCodigoEmpresa, string scodigoMoneda,
                                                        string sFechaInicio, string sFechaFinal, string sCodigosucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_LISTA_TRANSACCIONES_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = scodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_Inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicio).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_Final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigosucursal;
            myCMD.Parameters.Add("C_LISTA_TRANSACCIONES_OT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_BUSCA_TRANSACCIONES_OT(string sCodigoEmpresa, string scodigoMoneda, string sNumeroTra, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_BUSCA_TRANSACCIONES_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = scodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sNumeroTra;

            myCMD.Parameters.Add("C_TRANSACCION_OT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BILLETES_100", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_ADIC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DESGLOSE_MONEDA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DESGLOSE_CHEQUES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);

        }

        public DataSet CargarP_IMP_LIBRETA(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoProducto,
                                            string sNumCuenta, string sNumLibreta, string sCodigoUsuario, out string sMesaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMP_LIBRETA.P_IMP_LIBRETA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_libreta", OracleDbType.NVarchar2, 200)).Value = sNumLibreta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add("cabeceraLibreta_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("detalleCara1_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("detalleCara2_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;
            DataSet d = DevolverDataSet(myCMD, out sError);
            if (d.Tables[0].Rows[0][0].ToString().Trim().Length == 0)
                d.Tables[0].Rows.RemoveAt(0);
            //sMesaje = Convert.ToString(paramter1.Value);
            sMesaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return d;
        }

        public DataSet CargarP_CONS_BLOQ_DESBLOQ(string sNumCuenta, string sCodigoProducto, string sCodigoMoneda, string sTipoCliente,
                                                        string sCodigoEmpresa, string sCodigoUsuario, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_CONS_BLOQ_DESBLOQ", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add("C_DATOS_SOCIO_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS_BLOQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TIPOS_BLOQUEOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarP_GRABA_BLOQ_DESBLOQ(string sNumCuenta, string sCodigoProducto, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoEmpresa,
                            string sCodigoUsuario, DataSet dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD;
            Boolean r = true;
            sPVError = "";
            sError = "";
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            for (int i = 0; i < dt.Tables["desbloquear"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_BLOQ_DESBLOQ";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pv_Bloqueo_Desbloq", OracleDbType.NVarchar2, 20)).Value = "D";
                myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Bloq_Desbloq", OracleDbType.Decimal)).Value = dt.Tables["desbloquear"].Rows[i]["valor"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Bloq_Desbloq", OracleDbType.Decimal)).Value = dt.Tables["desbloquear"].Rows[i]["codigo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCuenta", OracleDbType.Decimal)).Value = sNumCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                //myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 2000)).Value = dt.Tables["desbloquear"].Rows[i]["observacion"].ToString();
                OracleParameter paramter1 = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                //sPVError = Convert.ToString(paramter1.Value);
                sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            for (int i = 0; i < dt.Tables["bloquear"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_BLOQ_DESBLOQ";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pv_Bloqueo_Desbloq", OracleDbType.NVarchar2, 20)).Value = "B";
                myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Bloq_Desbloq", OracleDbType.Decimal)).Value = dt.Tables["bloquear"].Rows[i]["valor"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Bloq_Desbloq", OracleDbType.Decimal)).Value = dt.Tables["bloquear"].Rows[i]["codigo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCuenta", OracleDbType.Decimal)).Value = sNumCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                //myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 2000)).Value = "";
                OracleParameter paramter1 = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                //sPVError = Convert.ToString(paramter1.Value);
                sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            myTrans.Commit();
            cn.Close();
            return r;
        }


        /******************************************************************************************************************************************
        * ****************************************************************************************************************************************
        * *************************************  JOSE ********************************************************************************************
        * ****************************************************************************************************************************************
        * ***************************************************************************************************************************************/

        public Boolean GrabarApertura(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSucursal, string sCodigoAgencia,
                      string sEfectivo, string sCheque, string sFecha,
                      string sMaquina, string sCodigoUsuario, DataTable dtDinero, DataTable dtCheques, out string sMovi, out string sPVError, out string sError)
        {//Jose (aperturaCaja.aspx) -

            Decimal sDecimal;
            cn.Open();
            string sTranx;
            OracleTransaction myTrans;
            OracleCommand comd = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "PK_APERTURA_CAJA_TN.P_GRABA";
            comd.CommandType = CommandType.StoredProcedure;
            //CABECERA
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comd.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comd.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comd.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sEfectivo, out sDecimal) ? sDecimal : 0);
            comd.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCheque, out sDecimal) ? sDecimal : 0);
            //OracleGlobalization info = OracleGlobalization.GetClientInfo();
            //info.DateFormat = "MM/DD/YYYY";
            //OracleGlobalization.SetThreadInfo(info);
            comd.Parameters.Add(new OracleParameter("Pn_Fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            //comd.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = "OK";
            comd.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter1 = comd.Parameters.Add("Pn_Codigo_Movimiento", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = comd.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sMovi = Convert.ToString(paramter1.Value);
            sTranx = Convert.ToString(paramter2.Value);
            //sPVError = Convert.ToString(paramter3.Value);
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
            {//ahora aqui graba detalle
                //DETALLE
                if (dtDinero != null)
                    for (int i = 0; i < dtDinero.Rows.Count; i++)
                    {
                        comd = new OracleCommand();
                        comd.Transaction = myTrans;
                        comd.Connection = cn;

                        comd.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECT_OT";
                        comd.CommandType = CommandType.StoredProcedure;
                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        comd.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sMovi;
                        paramter2 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(comd, out sError);
                        //sPVError = Convert.ToString(paramter2.Value);
                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                if (dtCheques != null)
                {

                    for (int i = 0; i < dtCheques.Rows.Count; i++)
                    {
                        if (dtCheques.Rows[i]["CODIGO_BANCO"].ToString().Trim().Length != 0)
                        {
                            comd = new OracleCommand();
                            comd.Transaction = myTrans;
                            comd.Connection = cn;

                            //PENDIENTE
                            comd.CommandText = "PK_APERTURA_CAJA_TN.P_COMP_TRANSA_DESGLOSE_CH_OT";
                            comd.CommandType = CommandType.StoredProcedure;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            comd.Parameters.Add(new OracleParameter("Pn_dCodigo_Banco", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["CODIGO_BANCO"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pn_dCodigo_Efectiviza", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["PECH_CODIGO"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pv_dNumero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NUMERO_CUENTA"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pv_dNumero_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NUMERO_CHEQUE"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pn_dValorCheque", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["VALOR"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pv_des_ot", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["ES_OT"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pn_dcodigo_producto", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["CODIGO_PRODUCTO"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pn_dcodigo_transaccion", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["CODIGO_TRANSACCION"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pn_dcodigo_concepto", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["CODIGO_CONCEPTO"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Movimiento", OracleDbType.Decimal)).Value = sMovi;

                            paramter1 = comd.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                            paramter1.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(comd, out sError);
                            //sPVError = Convert.ToString(paramter1.Value);
                            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                }
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }


        public Boolean GrabarCierreCaja(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda, string sFecha, string sCodigoUsuario,
            string sMaquina, string sNumApertura, string sArqueoEfectivo, string sArqueoCheque, string sObservaciones,
            DataTable dtDinero, DataTable dtCheques, out string sCodigoMovimiento, out string sDevNumeTransaccion,
            out string sPVError, out string sError)
        {//José (cierreCaja.aspx) V

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comd = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "PK_CIERRE_CAJA.P_GRABAR";
            comd.CommandType = CommandType.StoredProcedure;
            //CABECERA
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comd.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comd.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comd.Parameters.Add(new OracleParameter("Pn_Fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comd.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;
            comd.Parameters.Add(new OracleParameter("Pn_numero_apertura", OracleDbType.Decimal)).Value = sNumApertura;
            comd.Parameters.Add(new OracleParameter("Pn_arqueo_Efectivo", OracleDbType.Decimal)).Value = sArqueoEfectivo;
            comd.Parameters.Add(new OracleParameter("Pn_arqueo_Cheque", OracleDbType.Decimal)).Value = sArqueoCheque;
            comd.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;

            OracleParameter paramter1 = comd.Parameters.Add("Ln_Codigo_Movimiento", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = comd.Parameters.Add("Ln_NumeroTrx", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = comd.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sCodigoMovimiento = Convert.ToString(paramter1.Value);
            sDevNumeTransaccion = Convert.ToString(paramter2.Value);
            //sPVError = Convert.ToString(paramter3.Value);
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {//ahora aqui graba detalle
                //DETALLE
                if (dtDinero != null)
                    for (int i = 0; i < dtDinero.Rows.Count; i++)
                    {
                        comd = new OracleCommand();
                        comd.Transaction = myTrans;
                        comd.Connection = cn;
                        comd.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECT_OT";
                        comd.CommandType = CommandType.StoredProcedure;
                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        comd.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sCodigoMovimiento;
                        paramter1 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(comd, out sError);
                        //sPVError = Convert.ToString(paramter1.Value);
                        sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                if (dtCheques != null)
                {

                    for (int i = 0; i < dtCheques.Rows.Count; i++)//jaja
                    {
                        if (dtCheques.Rows[i]["CODIGO_BANCO"].ToString().Trim().Length != 0)
                        {
                            comd = new OracleCommand();
                            comd.Transaction = myTrans;
                            comd.Connection = cn;

                            comd.CommandText = "PK_CIERRE_CAJA.P_COMPLETA_DESGLOSE_CHEQUES_OT";
                            comd.CommandType = CommandType.StoredProcedure;

                            comd.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            comd.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            comd.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                            comd.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                            comd.Parameters.Add(new OracleParameter("pn_dcodigo_banco", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["CODIGO_BANCO"].ToString();
                            comd.Parameters.Add(new OracleParameter("pn_dcodigo_efectiviza", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["PECH_CODIGO"].ToString();
                            comd.Parameters.Add(new OracleParameter("pv_dnumero_cuenta_cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NUMERO_CUENTA"].ToString();
                            comd.Parameters.Add(new OracleParameter("pv_dnumero_cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NUMERO_CHEQUE"].ToString();
                            comd.Parameters.Add(new OracleParameter("pn_dcodigo_cheque", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["CODIGO_CHEQUE"].ToString();
                            comd.Parameters.Add(new OracleParameter("pn_dvalorcheque", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["VALOR"].ToString();
                            comd.Parameters.Add(new OracleParameter("pv_des_ot", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["ES_OT"].ToString();
                            comd.Parameters.Add(new OracleParameter("pn_dcodigo_act_financiera", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["CODIGO_ACT_FINANCIERA"].ToString();
                            comd.Parameters.Add(new OracleParameter("pn_dcodigo_producto", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["CODIGO_PRODUCTO"].ToString();
                            comd.Parameters.Add(new OracleParameter("pn_dcodigo_transaccion", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["CODIGO_TRANSACCION"].ToString();
                            comd.Parameters.Add(new OracleParameter("pn_dcodigo_concepto", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["CODIGO_CONCEPTO"].ToString();
                            comd.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;
                            comd.Parameters.Add(new OracleParameter("pn_codigo_cierre", OracleDbType.Decimal)).Value = sDevNumeTransaccion;

                            paramter1 = comd.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                            paramter1.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(comd, out sError);
                            //sPVError = Convert.ToString(paramter1.Value);
                            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                }

                comd = new OracleCommand();
                comd.Transaction = myTrans;
                comd.Connection = cn;

                comd.CommandText = "pk_cierre_caja.p_imprime_cierre_caja";
                comd.CommandType = CommandType.StoredProcedure;

                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;
                comd.Parameters.Add(new OracleParameter("Pn_CodigoCierre", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                comd.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2, 200)).Value = "DEFINITIVO";
                comd.Parameters.Add(new OracleParameter("Pv_Host_name", OracleDbType.NVarchar2, 200)).Value = sMaquina;
                comd.Parameters.Add(new OracleParameter("Pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
                comd.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                comd.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;

                paramter1 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(comd, out sError);
                //sPVError = Convert.ToString(paramter1.Value);
                sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myTrans.Commit();
            }
            else
                myTrans.Rollback();
            cn.Close();
            return r;
        }


        public Boolean grabaCertificadosDeposito(string sCodigoEmpresa, string sSecuencia, string sRdesde, string sRhasta, string sSucursal, string sAgencia,
            string sSucursalDesti, string sAgenciaDesti, string sUsuario, string sFechaIngreso, DataTable dt, out string sPVError, out string sError)
        {//José (certificadosDeposito.aspx)

            cn.Open();

            OracleTransaction myTrans;
            OracleCommand comd = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;

            comd.CommandText = "PK_CERTIFICADO_DEPOSITO.P_CAB_CONTROL_CERTIFICADOS";

            comd.CommandType = CommandType.StoredProcedure;
            //CABECERA
            comd.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comd.Parameters.Add(new OracleParameter("PN_SECUENCIA_ID", OracleDbType.Decimal)).Value = sSecuencia;
            comd.Parameters.Add(new OracleParameter("PN_RANGO_DESDE_CH", OracleDbType.Decimal)).Value = sRdesde;
            comd.Parameters.Add(new OracleParameter("PN_RANGO_HASTA_CH", OracleDbType.Decimal)).Value = sRhasta;
            comd.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sSucursal;
            comd.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sAgencia;
            comd.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL_DEST", OracleDbType.Decimal)).Value = sSucursalDesti;
            comd.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA_DEST", OracleDbType.Decimal)).Value = sAgenciaDesti;
            comd.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sUsuario;
            comd.Parameters.Add(new OracleParameter("PD_FECHA_INGRESO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIngreso).ToString("dd/MM/yyyy")));

            OracleParameter paramter1 = comd.Parameters.Add("Pv_codigoerror", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(comd, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {//ahora aqui graba detalle              
                //DETALLE

                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        comd = new OracleCommand();
                        comd.Transaction = myTrans;
                        comd.Connection = cn;
                        comd.CommandText = "pk_certificado_deposito.p_detalle_control_certificados";
                        comd.CommandType = CommandType.StoredProcedure;

                        //CONTROLAR NÚMERO DE CERTIFICADO

                        comd.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comd.Parameters.Add(new OracleParameter("pn_secuencia_id", OracleDbType.Decimal)).Value = sSecuencia;
                        comd.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sSucursal;
                        comd.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sAgencia;
                        comd.Parameters.Add(new OracleParameter("pn_codigo_sucursal_dest", OracleDbType.Decimal)).Value = sSucursalDesti;
                        comd.Parameters.Add(new OracleParameter("pn_codigo_agencia_dest", OracleDbType.Decimal)).Value = sAgenciaDesti;
                        comd.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;
                        comd.Parameters.Add(new OracleParameter("pd_fecha_ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIngreso).ToString("dd/MM/yyyy")));
                        comd.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = "P";
                        comd.Parameters.Add(new OracleParameter("pn_numero_certificado", OracleDbType.Decimal)).Value = dt.Rows[i]["CERTIFICADO_NUM"].ToString();

                        paramter1 = comd.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 200);
                        paramter1.Direction = ParameterDirection.Output;
                        //cn.Open();
                        r = GrabarActualizarEliminarTransaccion(comd, out sError);

                        //sPVError = Convert.ToString(paramter1.Value);
                        sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    myTrans.Commit();
                }
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }


        public Boolean grabarAhorroProgramado(string sCodigoEmpresa, string sActFinan, string sTipoCli, string sCodigoMoneda, string sCodigoProducto, string sCodigoTransac,
            string sCodigoConcept, string sCodigoSocio, string sTasa, string sNCuotas, string sCodPeriodi, string sApoPeriodo, string sDiasPrimer, string sDiasAtraso,
            string sDebitoAuto, string sCodigoUsuario, string sCodAhorroPrg, out string sSecuencia, out string sVEstado, out string sPVError, out string sError,
            DataTable tBeneficiarios, DataTable tCuentas, DataTable tTabla)
        {//AHORROLARGOPLAZO.ASPX
            Decimal sDecimal;
            cn.Open();
            string sDevNumeTransaccion;
            OracleTransaction myTrans;
            OracleCommand comd = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "PK_AHORRO_PROGRAMADO.P_GRABAR";

            comd.CommandType = CommandType.StoredProcedure;
            //CABECERA
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sActFinan;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sTipoCli;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransac;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcept;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            comd.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTasa;
            comd.Parameters.Add(new OracleParameter("pn_numero_cuotas", OracleDbType.Decimal)).Value = sNCuotas;
            comd.Parameters.Add(new OracleParameter("pv_codigo_periodicidad", OracleDbType.NVarchar2, 200)).Value = sCodPeriodi;
            comd.Parameters.Add(new OracleParameter("pn_aporte_periodico", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sApoPeriodo, out sDecimal) ? sDecimal : 0);
            comd.Parameters.Add(new OracleParameter("pn_dias_primer_pago", OracleDbType.Decimal)).Value = sDiasPrimer;
            comd.Parameters.Add(new OracleParameter("Pn_Dias_Atraso", OracleDbType.Decimal)).Value = sDiasAtraso;
            comd.Parameters.Add(new OracleParameter("Pn_Debito_automatico", OracleDbType.Decimal)).Value = sDebitoAuto;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comd.Parameters.Add(new OracleParameter("pn_codigo_ahorro_prog", OracleDbType.Decimal)).Value = sCodAhorroPrg;

            OracleParameter paramter1 = comd.Parameters.Add("Pn_Secuencia_Ahorro_Prog", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = comd.Parameters.Add("Pv_Estado", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(comd, out sError);

            sSecuencia = Convert.ToString(paramter1.Value);
            sVEstado = Convert.ToString(paramter2.Value);
            //sPVError = Convert.ToString(paramter3.Value);
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {//ahora aqui graba detalle
                //DETALLES
                if (tBeneficiarios != null)
                {
                    for (int i = 0; i < tBeneficiarios.Rows.Count - 1; i++)
                    {
                        comd = new OracleCommand();
                        comd.Transaction = myTrans;
                        comd.Connection = cn;
                        comd.CommandText = "PK_AHORRO_PROGRAMADO.P_GRABA_BENEFICIARIOS";
                        comd.CommandType = CommandType.StoredProcedure;

                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comd.Parameters.Add(new OracleParameter("Pn_Secuencia_Ahorro_Prog", OracleDbType.Decimal)).Value = sSecuencia;
                        comd.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 200)).Value = tBeneficiarios.Rows[i][1].ToString();
                        comd.Parameters.Add(new OracleParameter("Pv_Apellidos", OracleDbType.NVarchar2, 200)).Value = tBeneficiarios.Rows[i][2].ToString();
                        comd.Parameters.Add(new OracleParameter("Pv_nombres", OracleDbType.NVarchar2, 200)).Value = tBeneficiarios.Rows[i][3].ToString();
                        comd.Parameters.Add(new OracleParameter("Pv_Parentesco", OracleDbType.NVarchar2, 200)).Value = tBeneficiarios.Rows[i][4].ToString();

                        paramter1 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(comd, out sError);
                        //sPVError = Convert.ToString(paramter1.Value);
                        sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }

                if (tCuentas != null)
                {
                    int veces = 0;
                    int di = 0;
                    int ci = 0;

                    for (int i = 0; i < tCuentas.Rows.Count; i++)
                    {
                        if (tCuentas.Rows[i][6].ToString().Equals("Debitar") || tCuentas.Rows[i][6].ToString().Equals("Acreditar"))
                        {
                            veces++;
                            string ss;
                            if (tCuentas.Rows[i][6].ToString().Equals("Debitar"))
                            {
                                ss = "d";
                                di++;
                            }
                            else
                            {
                                ss = "c";
                                ci++;
                            }
                            comd = new OracleCommand();
                            comd.Transaction = myTrans;
                            comd.Connection = cn;
                            comd.CommandText = "PK_AHORRO_PROGRAMADO.P_GRABA_CUENTAS";
                            comd.CommandType = CommandType.StoredProcedure;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            comd.Parameters.Add(new OracleParameter("Pn_Secuencia_Ahorro_Prog", OracleDbType.Decimal)).Value = sSecuencia;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sActFinan;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sTipoCli;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = tCuentas.Rows[i][1].ToString();//3rror
                            string so = tCuentas.Rows[i][0].ToString();
                            comd.Parameters.Add(new OracleParameter("Pn_Cuen_numero_cuenta", OracleDbType.Decimal)).Value = so;
                            comd.Parameters.Add(new OracleParameter("Pv_Tipo_Transaccion", OracleDbType.NVarchar2, 200)).Value = ss;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                            paramter1 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramter1.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(comd, out sError);
                            //sPVError = Convert.ToString(paramter1.Value);
                            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    if (veces == 0 || (ci == 0 || di == 0 || ci != di))
                    {
                        myTrans.Rollback();
                        cn.Close();
                        sPVError = "Debe selecccionar Acreditar o Debitar Cuentas";
                        return false;
                    }
                }


                if (tTabla != null)
                {
                    for (int i = 0; i < tTabla.Rows.Count; i++)
                    {
                        comd = new OracleCommand();
                        comd.Transaction = myTrans;
                        comd.Connection = cn;
                        comd.CommandText = "PK_AHORRO_PROGRAMADO.P_GRABA_TABLA";
                        comd.CommandType = CommandType.StoredProcedure;

                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comd.Parameters.Add(new OracleParameter("Pn_Secuencia_Ahorro_Prog", OracleDbType.Decimal)).Value = sSecuencia;
                        comd.Parameters.Add(new OracleParameter("Pn_orden_cuota", OracleDbType.Decimal)).Value = tTabla.Rows[i]["ORDEN_CUOTA"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pd_fecha_vence", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(tTabla.Rows[i]["FECHA_VENCE"].ToString()));
                        comd.Parameters.Add(new OracleParameter("Pn_valor_cuota", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(tTabla.Rows[i]["VALOR_CUOTA"].ToString(), out sDecimal) ? sDecimal : 0);
                        comd.Parameters.Add(new OracleParameter("Pn_valor_acumulado", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(tTabla.Rows[i]["VALOR_ACUMULADO"].ToString(), out sDecimal) ? sDecimal : 0);
                        comd.Parameters.Add(new OracleParameter("Pn_interes", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(tTabla.Rows[i]["INTERES"].ToString(), out sDecimal) ? sDecimal : 0);
                        comd.Parameters.Add(new OracleParameter("Pn_Valor_Rubro", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(tTabla.Rows[i]["VALOR_RUBRO"].ToString(), out sDecimal) ? sDecimal : 0);
                        comd.Parameters.Add(new OracleParameter("Pn_total", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(tTabla.Rows[i]["TOTAL"].ToString(), out sDecimal) ? sDecimal : 0);

                        paramter1 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(comd, out sError);
                        //sPVError = Convert.ToString(paramter1.Value);
                        sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }//fin función


        public Boolean eliminaAhorroProgramado(string sCodigoEmpresa, string sSecuencia, out string sPvError, out string sError)
        {//AHORROLARGOPLAZO.aspx
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comd = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "PK_AHORRO_PROGRAMADO.P_ELIMINA_AHORRO_PROG";
            comd.CommandType = CommandType.StoredProcedure;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comd.Parameters.Add(new OracleParameter("Pn_Secuencia_Ahorro_Prog", OracleDbType.Decimal)).Value = sSecuencia;
            OracleParameter paramter1 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;
            bool r = GrabarActualizarEliminarTransaccion(comd, out sError);
            //sPvError = Convert.ToString(paramter1.Value);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            myTrans.Commit();//terminar

            return r;
        }


        public Boolean efectivizaChequess(string sCodigoEmpresa, string sSucursal, string sAgencia, string sCodigoMoneda, string sValCheque, string sCodigoUsuario,
                    DataTable tCheques, out string sNTrax, out string sPVError, out string sError)
        {//efectivizacionCheques.aspx
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comd = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "PK_EFECTIVIZACION_CHEQUES.P_GRABAR_EFECTIVIZACION";

            comd.CommandType = CommandType.StoredProcedure;
            //CABECERA
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sSucursal;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sAgencia;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comd.Parameters.Add(new OracleParameter("Pn_Valor_Cheque", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValCheque));
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter1 = comd.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(comd, out sError);

            sNTrax = Convert.ToString(paramter1.Value);
            //sPVError = Convert.ToString(paramter2.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {//ahora aqui graba detalle
                //DETALLES
                if (tCheques != null)
                {
                    for (int i = 0; i < tCheques.Rows.Count; i++)
                    {
                        comd = new OracleCommand();
                        comd.Transaction = myTrans;
                        comd.Connection = cn;
                        comd.CommandText = "PK_EFECTIVIZACION_CHEQUES.P_GRABA_EFECTIVIZACION_CHEQUES";
                        comd.CommandType = CommandType.StoredProcedure;

                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_MONEDA"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sSucursal;
                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sAgencia;
                        comd.Parameters.Add(new OracleParameter("Pn_dCodigo_Banco", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_BANCO"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_pech_codigo", OracleDbType.Decimal)).Value = tCheques.Rows[i]["PECH_CODIGO"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pv_dNumero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = tCheques.Rows[i]["NUMERO_CUENTA"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pv_dNumero_Cheque", OracleDbType.NVarchar2, 200)).Value = tCheques.Rows[i]["NUMERO_CHEQUE"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_dValorCheque", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(tCheques.Rows[i]["VALOR"].ToString()));
                        comd.Parameters.Add(new OracleParameter("Pn_dcodigo_act_financiera", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_ACT_FINANCIERA"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_dcodigo_producto", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_PRODUCTO"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_dcodigo_transaccion", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_TRANSACCION"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_dcodigo_concepto", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_CONCEPTO"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_dcodigo_Movimiento", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_MOVIMIENTO"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_TRANSACCION"].ToString();

                        paramter1 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(comd, out sError);
                        //sPVError = Convert.ToString(paramter1.Value);
                        sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                    }
                    myTrans.Commit();//terminar
                }
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public Boolean grabaGuiasDeposito(string sCodigoEmpresa, string sSucursal, string sAgencia, string sCodigoMoneda, string sFechaGuia, string sValEfectivo,
            string sValCheque, string sCodigoBanco, string sCodigoUsuario, string sVHost, DataTable tCheques, DataTable dtDinero,
            List<int> lis, out string sNTrax, out string sSecuencia, out string sPVError, out string sError)
        {//GUIASDEPOSITOBANCO.aspx
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comd = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "PK_GUIA_DEPOSITOS.P_GRABAR_GUIA";

            comd.CommandType = CommandType.StoredProcedure;
            //CABECERA
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sSucursal;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sAgencia;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comd.Parameters.Add(new OracleParameter("Pd_Fecha_GuiaDep", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaGuia).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("Pn_Valor_Efectivo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValEfectivo, out sDecimal) ? sDecimal : 0);
            comd.Parameters.Add(new OracleParameter("Pn_Valor_Cheque", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValCheque, out sDecimal) ? sDecimal : 0);
            comd.Parameters.Add(new OracleParameter("Pv_CueCodigo_banco", OracleDbType.NVarchar2, 200)).Value = sCodigoBanco;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter1 = comd.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = comd.Parameters.Add("Pn_Secuencia_GuiaDep", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(comd, out sError);

            sNTrax = Convert.ToString(paramter1.Value);
            sSecuencia = Convert.ToString(paramter2.Value);
            //sPVError = Convert.ToString(paramter3.Value);
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {//ahora aqui graba detalle
                //DETALLES
                if (tCheques != null)
                {
                    for (int i = 0; i < tCheques.Rows.Count; i++)
                    {
                        if (lis[i] == 1)
                        {
                            comd = new OracleCommand();
                            comd.Transaction = myTrans;
                            comd.Connection = cn;
                            comd.CommandText = "PK_GUIA_DEPOSITOS.P_GRABAR_CHEQUES";
                            comd.CommandType = CommandType.StoredProcedure;

                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sSucursal;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sAgencia;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_BANCO"].ToString(); ;
                            comd.Parameters.Add(new OracleParameter("Pn_Cod_Mov_Cheque", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_MOVIMIENTO"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pv_Num_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = tCheques.Rows[i]["NUMERO_CUENTA"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = tCheques.Rows[i]["NUMERO_CHEQUE"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pn_Valor_Cheque", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(tCheques.Rows[i]["VALOR"].ToString(), out sDecimal) ? sDecimal : 0);
                            comd.Parameters.Add(new OracleParameter("Pn_Pech_Codigo", OracleDbType.Decimal)).Value = tCheques.Rows[i]["PECH_CODIGO"].ToString();
                            if (tCheques.Rows[i]["PV_TIPO_TRANSACCION"].ToString().Equals("OT"))
                            {
                                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = 0;
                                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = 0;
                                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = 0;
                            }
                            else
                            {
                                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_PRODUCTO"].ToString();
                                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_TRANSACCION"].ToString();
                                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = tCheques.Rows[i]["CODIGO_CONCEPTO"].ToString();
                            }
                            comd.Parameters.Add(new OracleParameter("Pv_Tipo_transaccion", OracleDbType.NVarchar2, 200)).Value = tCheques.Rows[i]["PV_TIPO_TRANSACCION"].ToString();
                            comd.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sNTrax;
                            comd.Parameters.Add(new OracleParameter("Pn_Secuencia_GuiaDep", OracleDbType.Decimal)).Value = sSecuencia;

                            paramter1 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramter1.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(comd, out sError);
                            //sPVError = Convert.ToString(paramter1.Value);
                            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                }

                comd = new OracleCommand();
                comd.Transaction = myTrans;
                comd.Connection = cn;
                comd.CommandText = "PK_GUIA_DEPOSITOS.P_GRABAR_OTRAS_TRANSAC";
                comd.CommandType = CommandType.StoredProcedure;

                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sSucursal;
                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sAgencia;
                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                comd.Parameters.Add(new OracleParameter("Pn_Valor_Efectivo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValEfectivo, out sDecimal) ? sDecimal : 0);
                comd.Parameters.Add(new OracleParameter("Pn_Valor_Cheque", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValCheque, out sDecimal) ? sDecimal : 0);
                comd.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                comd.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sNTrax;
                comd.Parameters.Add(new OracleParameter("Pn_Secuencia_GuiaDep", OracleDbType.Decimal)).Value = sSecuencia;
                comd.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sVHost;

                paramter1 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(comd, out sError);
                //sPVError = Convert.ToString(paramter1.Value);
                sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                if (dtDinero != null)
                {
                    for (int i = 0; i < dtDinero.Rows.Count; i++)
                    {
                        comd = new OracleCommand();
                        comd.Transaction = myTrans;
                        comd.Connection = cn;
                        comd.CommandText = "PK_GUIA_DEPOSITOS.P_COMPLETA_DESGLOSE_EFECT_OT";
                        comd.CommandType = CommandType.StoredProcedure;
                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comd.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        comd.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString();
                        comd.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sNTrax;
                        paramter1 = comd.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(comd, out sError);
                        //sPVError = Convert.ToString(paramter1.Value);
                        sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    myTrans.Commit();
                }
            }//fin de if prin
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;


        }//fin func




        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++ ACTUALIZAR AÑO 2013 ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++


        public Boolean ingresoSociosInformal(out string sNumSol, out string sCodSocio, string s_sing_tipo_id, string s_sing_tip_id, string s_sing_num_id, string s_sing_tip_res,
             string s_sing_lugdir, string s_sing_calle_prin, string s_sing_calle_secu, string s_sing_sect, string s_sing_numcasa, string s_sing_telefon, string s_sing_lugsoli,
             string s_sing_fecsoli, string s_codigo_agencia, string s_sing_estado_soli, string s_sing_observac, string s_sing_fecha_hora_sis, string s_codigo_usuario,
             string s_codigo_empresa, string s_codigo_sucursal, string s_secuencia_arch_solicitud_ing, string s_codigo_clase_persona, string s_sing_telefono_celular,
             string s_tipo_sector, string s_codantmigra, string s_marginal, string s_codigo_gruporg,

             string sRazSoci, string sFinaOrg, string sApeRep1, string sNomRep1, string sCedRep1, string sFecNacRep1, string sApeRep2, string sNomRep2, string sCedRep2, string sFecNacRep2,
             string sEstado, string sSDirComer, string sSFueIngr, string sCodEmpresa, string sObserva, string sCodOcupaPrin, string sCodOcupa, string sCodDestD,
             // string sCodSoci
             string sTieneCuenOtrInsFinan, string sTieneFinalidadLucro,
             DataTable dtRef1, DataTable dtRef2, DataTable dtRef3, DataSet dtDetalle,

             out string sP_ERR, out string sError, out string sArchi)
        { //ingresosocios.aspx -->ORGANIZACION DE HECHO(?)
            bool r = false;

            cn.Open();
            OracleCommand comd = new OracleCommand();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;


            /*/////////////////////////////////////////////////////////////////////////////////////////////////////
             /////////////CODIGO AGREGADO PARA LA GENERACION DE LA SECUENCIAS//////////////////////////////////////
             /////////////////////////////////////////////////////////////////////////////////////////////////////*/
            bool s = devuelveSecuenciasIngresoSocio(sCodEmpresa, s_codigo_agencia, s_codigo_sucursal, out sNumSol,
                      out sCodSocio, out sArchi, out sP_ERR, out sError, myTrans);

            if (!s || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Error al Generar las Secuencias..." + sError;
                myTrans.Rollback();

                cn.Close();
                return false;
            }
            /*/////////////////////////////////////////////////////////////////////////////////////////////////////////////
             ///////////////////////////////////////////////////////////////////////////////////////////////////////////////*/



            bool b = ingresoSociosUbicacion(sNumSol, sCodSocio, s_sing_tipo_id, s_sing_tip_id, s_sing_num_id, s_sing_tip_res,
           s_sing_lugdir, s_sing_calle_prin, s_sing_calle_secu, s_sing_sect, s_sing_numcasa, s_sing_telefon, s_sing_lugsoli,
           s_sing_fecsoli, s_codigo_agencia, s_sing_estado_soli, s_sing_observac, s_sing_fecha_hora_sis, s_codigo_usuario,
           s_codigo_empresa, s_codigo_sucursal, s_secuencia_arch_solicitud_ing, s_codigo_clase_persona, s_sing_telefono_celular,
           s_tipo_sector, s_codantmigra, s_marginal, s_codigo_gruporg, sTieneCuenOtrInsFinan, sTieneFinalidadLucro,
           out sP_ERR, out sError, myTrans);

            if (!b || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los campos de Ubicación:" + sError;
                myTrans.Rollback();
                cn.Close();
                return false;
            }

            comd.CommandText = "pk_solicitud_socios.p_isolingre_informales";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_SING_RAZON_SOCIAL", OracleDbType.NVarchar2, 200)).Value = sRazSoci;

            comd.Parameters.Add(new OracleParameter("SING_FINALIDAD_ORGANIZACION", OracleDbType.NVarchar2, 200)).Value = sFinaOrg;

            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_REPRES1", OracleDbType.NVarchar2, 200)).Value = sApeRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRE_REPRES1", OracleDbType.NVarchar2, 200)).Value = sNomRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_REP1", OracleDbType.NVarchar2, 200)).Value = sCedRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_FECNACI_REP1", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNacRep1).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_REPRES2", OracleDbType.NVarchar2, 200)).Value = sApeRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRE_REPRES2", OracleDbType.NVarchar2, 200)).Value = sNomRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_REP2", OracleDbType.NVarchar2, 200)).Value = sCedRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_FECNACI_REP2", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNacRep2).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_SING_ESTADO", OracleDbType.NVarchar2, 200)).Value = sEstado;

            comd.Parameters.Add(new OracleParameter("P_SING_DIRECCION_COMERCIAL", OracleDbType.NVarchar2, 200)).Value = sSDirComer;
            comd.Parameters.Add(new OracleParameter("P_SING_FUENTE_INGRESOS", OracleDbType.NVarchar2, 200)).Value = sSFueIngr;

            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            comd.Parameters.Add(new OracleParameter("P_SING_OBSERVACIONES", OracleDbType.NVarchar2, 200)).Value = sObserva;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION_PRINCIPAL", OracleDbType.NVarchar2, 200)).Value = sCodOcupaPrin;
            comd.Parameters.Add(new OracleParameter("pn_CODIGO_DESTINO_DET", OracleDbType.NVarchar2, 200)).Value = sCodOcupaPrin;//number?
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION", OracleDbType.NVarchar2)).Value = sCodOcupaPrin;
            OracleParameter paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            //sP_ERR = Convert.ToString(paramter1.Value);

            r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sP_ERR = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (!r || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los datos de socio informal. " + sError;
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            bool bb = ingresoReferencias(sCodSocio, sCodEmpresa, sNumSol, dtRef1, dtRef2, dtRef3, null, null, out sP_ERR, out sError, myTrans);
            if (!bb || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return false;
            }
            else
            {
                myTrans.Commit();
                return true;
            }
        }
        ////Fin informal o de hecho

        public Boolean ingresoSociosJuridica(out string sNumSol, out string sCodSocio, string s_sing_tipo_id, string s_sing_tip_id, string s_sing_num_id, string s_sing_tip_res,
            string s_sing_lugdir, string s_sing_calle_prin, string s_sing_calle_secu, string s_sing_sect, string s_sing_numcasa, string s_sing_telefon, string s_sing_lugsoli,
            string s_sing_fecsoli, string s_codigo_agencia, string s_sing_estado_soli, string s_sing_observac, string s_sing_fecha_hora_sis, string s_codigo_usuario,
            string s_codigo_empresa, string s_codigo_sucursal, string s_secuencia_arch_solicitud_ing, string s_codigo_clase_persona, string s_sing_telefono_celular,
            string s_tipo_sector, string s_codantmigra, string s_marginal, string s_codigo_gruporg,

            string sRazSoci, string sApeRep1, string sNomRep1, string sCedRep1, string sFecNacRep1, string sApeRep2, string sNomRep2, string sCedRep2, string sFecNacRep2,
            string sEstado, string sSDirComer, string sSFueIngr, string sCodEmpresa, string sCodOcupaPrin, string sCodOcupa, string sCodDestD,
            string sGeneroRepres1, string sGeneroRepres2, string sCodigoIDRepre1, string sCodigoIDRepre2, string sEmailJuridico, string sFechaConstitucion, string sObjetoSocio,
            string sTieneCuenOtrInsFinan, string sTieneFinalidadLucro,
            string sPreg1, string sResp1, string sPreg2, string sPreg3, string sPreg4, string sPreg5, string resp5, string sPreg6, string sEsFinanciera,
            DataTable dtRef1, DataTable dtRef2, DataTable dtRef3, DataSet dtDetalle, DataTable dtResidFiscal, DataTable dtConsejoAccionistas,

            out string sP_ERR, out string sError, out string sArchi)
        { //ingresosocios.aspx

            bool r = false;

            cn.Open();
            OracleCommand comd = new OracleCommand();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;


            /*/////////////////////////////////////////////////////////////////////////////////////////////////////
             /////////////CODIGO AGREGADO PARA LA GENERACION DE LA SECUENCIAS//////////////////////////////////////
             /////////////////////////////////////////////////////////////////////////////////////////////////////*/
            bool s = devuelveSecuenciasIngresoSocio(sCodEmpresa, s_codigo_agencia, s_codigo_sucursal, out sNumSol,
                      out sCodSocio, out sArchi, out sP_ERR, out sError, myTrans);

            if (!s || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Error al Generar las Secuencias..." + sError;
                myTrans.Rollback();

                cn.Close();
                return false;
            }
            /*/////////////////////////////////////////////////////////////////////////////////////////////////////////////
             ///////////////////////////////////////////////////////////////////////////////////////////////////////////////*/



            bool b = ingresoSociosUbicacion(sNumSol, sCodSocio, s_sing_tipo_id, s_sing_tip_id, s_sing_num_id, s_sing_tip_res,
            s_sing_lugdir, s_sing_calle_prin, s_sing_calle_secu, s_sing_sect, s_sing_numcasa, s_sing_telefon, s_sing_lugsoli,
            s_sing_fecsoli, s_codigo_agencia, s_sing_estado_soli, s_sing_observac, s_sing_fecha_hora_sis, s_codigo_usuario,
            s_codigo_empresa, s_codigo_sucursal, s_secuencia_arch_solicitud_ing, s_codigo_clase_persona, s_sing_telefono_celular,
            s_tipo_sector, s_codantmigra, s_marginal, s_codigo_gruporg, sTieneCuenOtrInsFinan, sTieneFinalidadLucro,
            out sP_ERR, out sError, myTrans);

            if (!b || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los campos de Ubicación:" + sError;
                myTrans.Rollback();
                cn.Close();
                return false;
            }

            comd.CommandText = "pk_solicitud_socios.p_isolingre_juridica";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_SING_RAZON_SOCIAL", OracleDbType.NVarchar2, 200)).Value = sRazSoci;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_REPRES1", OracleDbType.NVarchar2, 200)).Value = sApeRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRE_REPRES1", OracleDbType.NVarchar2, 200)).Value = sNomRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_REP1", OracleDbType.NVarchar2, 200)).Value = sCedRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_FECNACI_REP1", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNacRep1).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_REPRES2", OracleDbType.NVarchar2, 200)).Value = sApeRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRE_REPRES2", OracleDbType.NVarchar2, 200)).Value = sNomRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_REP2", OracleDbType.NVarchar2, 200)).Value = sCedRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_FECNACI_REP2", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNacRep2).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_SING_ESTADO", OracleDbType.NVarchar2, 200)).Value = sEstado;

            comd.Parameters.Add(new OracleParameter("P_SING_DIRECCION_COMERCIAL", OracleDbType.NVarchar2, 200)).Value = sSDirComer;
            comd.Parameters.Add(new OracleParameter("P_SING_FUENTE_INGRESOS", OracleDbType.NVarchar2, 200)).Value = sSFueIngr;

            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION_PRINCIPAL", OracleDbType.NVarchar2, 200)).Value = sCodOcupaPrin;
            comd.Parameters.Add(new OracleParameter("PN_CODIGO_DESTINO_DET", OracleDbType.NVarchar2, 200)).Value = sCodDestD;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION", OracleDbType.NVarchar2, 200)).Value = sCodOcupa;

            comd.Parameters.Add(new OracleParameter("PV_GENERO_REPRES1", OracleDbType.NVarchar2, 200)).Value = sGeneroRepres1;
            comd.Parameters.Add(new OracleParameter("PV_GENERO_REPRES2", OracleDbType.NVarchar2, 200)).Value = sGeneroRepres2;
            comd.Parameters.Add(new OracleParameter("PV_IDENF_REP1", OracleDbType.NVarchar2, 200)).Value = sCodigoIDRepre1;
            comd.Parameters.Add(new OracleParameter("PV_IDENF_REP2", OracleDbType.NVarchar2, 200)).Value = sCodigoIDRepre2;
            comd.Parameters.Add(new OracleParameter("PV_EMAIL", OracleDbType.NVarchar2, 200)).Value = sEmailJuridico;
            comd.Parameters.Add(new OracleParameter("PD_FECHA_CONSTITUCION", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaConstitucion).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("PV_OBJETO_SOCIAL_EMPRESA", OracleDbType.NVarchar2, 1000)).Value = sObjetoSocio;

            OracleParameter paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sP_ERR = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (!r || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los datos de persona jurídica. " + sError;
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            bool bb = ingresoReferencias(sCodSocio, sCodEmpresa, sNumSol, dtRef1, dtRef2, dtRef3, dtResidFiscal, dtConsejoAccionistas, out sP_ERR, out sError, myTrans);
            if (!bb || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return false;
            }
            else
            {
                myTrans.Commit();
                return true;
            }

        }
        ////fin ingreso socios juridica

        public Boolean ingresoSociosNatural(out string sNumSol, out string sCodSocio, string s_sing_tipo_id, string s_sing_tip_id, string s_sing_num_id, string s_sing_tip_res,
            string s_sing_lugdir, string s_sing_calle_prin, string s_sing_calle_secu, string s_sing_sect, string s_sing_numcasa, string s_sing_telefon, string s_sing_lugsoli,
            string s_sing_fecsoli, string s_codigo_agencia, string s_sing_estado_soli, string s_sing_observac, string s_sing_fecha_hora_sis, string s_codigo_usuario,
            string s_codigo_empresa, string s_codigo_sucursal, string s_secuencia_arch_solicitud_ing, string s_codigo_clase_persona, string s_sing_telefono_celular,
            string s_tipo_sector, string s_codantmigra, string s_marginal, string s_codigo_gruporg,

            string sSiApePat, string sSiApeMat, string sNoms, string sEsCivil, string sLugNaci, string sFecNac, string sCodInstr, string sCodOcup, string sSSex, string sEtnia, string sSEstado,
            string sSDirComer, string sSFueIngr, string sSCedRep, string sSNomRep, string sSApePatRep, string sSApeMatRep, string sSCedConyug, string sSNomConyug,
            string sSApePatConyug, string sSApeMatConyug, string sSTipEdadSoc, string sCodProfes, string sCodEmp, string sCodOcupPrinc, string sSObsProfes,
            string sCodDestD, string sFecNacRep_O_Conyug, string sIdRepresentante, string sGeneroRepresentante, string sTieneCuenOtrInsFinan, string sTieneFinalidadLucro,
            string sPreg1, string sResp1, string sPreg2, string sPreg3, string sPreg4, string sPreg5, string resp5, string sPreg6, string sEsFinanciera,
            DataTable dtRef1, DataTable dtRef2, DataTable dtRef3, DataSet dtDetalle, DataTable dtResidFiscal,

            out string sP_ERR, out string sError, out string sArchi)//agregado la variable: out string sArchi para el envio de codigo de archivo
        { //ingresosocios.aspx

            bool r = false;

            cn.Open();
            OracleCommand comd = new OracleCommand();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;

            /*/////////////////////////////////////////////////////////////////////////////////////////////////////
             /////////////CODIGO AGREGADO PARA LA GENERACION DE LA SECUENCIAS//////////////////////////////////////
             /////////////////////////////////////////////////////////////////////////////////////////////////////*/
            bool s = devuelveSecuenciasIngresoSocio(sCodEmp, s_codigo_agencia, s_codigo_sucursal, out sNumSol,
                      out sCodSocio, out sArchi, out sP_ERR, out sError, myTrans);

            if (!s || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Error al Generar las Secuencias..." + sError;
                myTrans.Rollback();

                cn.Close();
                return false;
            }
            /*/////////////////////////////////////////////////////////////////////////////////////////////////////////////
             ///////////////////////////////////////////////////////////////////////////////////////////////////////////////*/
            bool b = ingresoSociosUbicacion(sNumSol, sCodSocio, s_sing_tipo_id, s_sing_tip_id, s_sing_num_id, s_sing_tip_res,
            s_sing_lugdir, s_sing_calle_prin, s_sing_calle_secu, s_sing_sect, s_sing_numcasa, s_sing_telefon, s_sing_lugsoli,
            s_sing_fecsoli, s_codigo_agencia, s_sing_estado_soli, s_sing_observac, s_sing_fecha_hora_sis, s_codigo_usuario,
            s_codigo_empresa, s_codigo_sucursal, s_secuencia_arch_solicitud_ing, s_codigo_clase_persona, s_sing_telefono_celular,
            s_tipo_sector, s_codantmigra, s_marginal, s_codigo_gruporg, sTieneCuenOtrInsFinan, sTieneFinalidadLucro,
            out sP_ERR, out sError, myTrans);

            if (!b || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los campos de Ubicación:" + sError;
                myTrans.Rollback();

                cn.Close();
                return false;
            }


            comd.CommandText = "pk_solicitud_socios.p_isolingre_natural";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_PAT", OracleDbType.NVarchar2, 200)).Value = sSiApePat;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_MAT", OracleDbType.NVarchar2, 200)).Value = sSiApeMat;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRES", OracleDbType.NVarchar2, 200)).Value = sNoms;
            comd.Parameters.Add(new OracleParameter("P_SING_ESTADO_CIVIL", OracleDbType.Decimal)).Value = sEsCivil;
            comd.Parameters.Add(new OracleParameter("P_SING_LUGNACI", OracleDbType.NVarchar2, 200)).Value = sLugNaci;
            comd.Parameters.Add(new OracleParameter("P_SING_FECNACI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNac).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_CODIGO_INSTRUCCION", OracleDbType.Decimal)).Value = sCodInstr;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION", OracleDbType.NVarchar2, 200)).Value = sCodOcup;
            comd.Parameters.Add(new OracleParameter("P_SING_SEXO", OracleDbType.NVarchar2, 200)).Value = sSSex;
            comd.Parameters.Add(new OracleParameter("P_SING_ETNIA", OracleDbType.Decimal)).Value = sEtnia;
            comd.Parameters.Add(new OracleParameter("P_SING_ESTADO", OracleDbType.Decimal)).Value = sSEstado;
            comd.Parameters.Add(new OracleParameter("P_SING_DIRECCION_COMERCIAL", OracleDbType.NVarchar2, 200)).Value = sSDirComer;
            comd.Parameters.Add(new OracleParameter("P_SING_FUENTE_INGRESOS", OracleDbType.NVarchar2, 200)).Value = sSFueIngr;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_REPRESENTANTE", OracleDbType.NVarchar2, 200)).Value = sSCedRep;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRES_REPRESENTANTE", OracleDbType.NVarchar2, 200)).Value = sSNomRep;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_PATERNO_REPRES", OracleDbType.NVarchar2, 200)).Value = sSApePatRep;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_MATERNO_REPRES", OracleDbType.NVarchar2, 200)).Value = sSApeMatRep;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_CONYUGE", OracleDbType.NVarchar2, 200)).Value = sSCedConyug;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRES_CONYUGE", OracleDbType.NVarchar2, 200)).Value = sSNomConyug;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_PATERNO_CONYU", OracleDbType.NVarchar2, 200)).Value = sSApePatConyug;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_MATERNO_CONYU", OracleDbType.NVarchar2, 200)).Value = sSApeMatConyug;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPO_EDAD_SOCIO", OracleDbType.Decimal)).Value = sSTipEdadSoc;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_PROFESION", OracleDbType.Decimal)).Value = sCodProfes;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION_PRINCIPAL", OracleDbType.NVarchar2, 200)).Value = sCodOcupPrinc;
            comd.Parameters.Add(new OracleParameter("P_SING_OBSERVACION_PROFESION", OracleDbType.NVarchar2, 200)).Value = sSObsProfes;
            OracleParameter paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            comd.Parameters.Add(new OracleParameter("pn_CODIGO_DESTINO_DET", OracleDbType.NVarchar2, 200)).Value = sCodDestD;
            comd.Parameters.Add(new OracleParameter("P_FECNACI_REPRES_O_CONY", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNacRep_O_Conyug).ToString("dd/MM/yyyy")));

            comd.Parameters.Add(new OracleParameter("P_IDENF_REPRES", OracleDbType.NVarchar2, 200)).Value = sIdRepresentante;
            comd.Parameters.Add(new OracleParameter("P_GENERO_REPRES", OracleDbType.NVarchar2, 200)).Value = sGeneroRepresentante;

            //sP_ERR = Convert.ToString(paramter1.Value);

            r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sP_ERR = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (!r || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los datos de persona natural. " + sError;
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            comd.CommandText = "pk_solicitud_socios.p_residencia_fiscal";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.NVarchar2, 1)).Value = "1";
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA1", OracleDbType.NVarchar2, 1)).Value = sPreg1;
            comd.Parameters.Add(new OracleParameter("P_RESPUESTA1", OracleDbType.NVarchar2, 200)).Value = sResp1;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA2", OracleDbType.NVarchar2, 1)).Value = sPreg2;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA3", OracleDbType.NVarchar2, 1)).Value = sPreg3;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA4", OracleDbType.NVarchar2, 1)).Value = sPreg4;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA5", OracleDbType.NVarchar2, 1)).Value = sPreg5;
            comd.Parameters.Add(new OracleParameter("P_RESPUESTA5", OracleDbType.NVarchar2, 200)).Value = sResp1;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA6", OracleDbType.NVarchar2, 1)).Value = sPreg6;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPO_PERSONA", OracleDbType.NVarchar2, 1)).Value = s_sing_tipo_id;
            comd.Parameters.Add(new OracleParameter("P_ES_FINANCIERA", OracleDbType.NVarchar2, 1)).Value = sEsFinanciera;

            OracleParameter paramter2 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            //sP_ERR = Convert.ToString(paramter1.Value);

            r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sP_ERR = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (!r || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los datos de RESIDENCIA FISCAL. " + sError;
                myTrans.Rollback();
                cn.Close();
                return r;
            }


            bool bb = ingresoReferencias(sCodSocio, sCodEmp, sNumSol, dtRef1, dtRef2, dtRef3, dtResidFiscal, null, out sP_ERR, out sError, myTrans);
            if (!bb || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return false;
            }
            else
            {

                myTrans.Commit();

                return true;
            }



        }

        //fin de función ingreso socios naturales


        public Boolean devuelveSecuenciasIngresoSocio(string sCodEmp, string s_codigo_agencia, string s_codigo_sucursal, out string sNumSol, out string sCodSocio, out string sArchi, out string sP_ERR, out string sError, OracleTransaction myTrans)
        {//ingresosocios.aspx

            OracleCommand comd = new OracleCommand();
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "pk_solicitud_socios.p_secuencias";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = sCodEmp;
            comd.Parameters.Add(new OracleParameter("pn_agencia", OracleDbType.Decimal)).Value = s_codigo_agencia;
            comd.Parameters.Add(new OracleParameter("pn_sucursal", OracleDbType.Decimal)).Value = s_codigo_sucursal;

            OracleParameter paramter1 = comd.Parameters.Add("pn_secuencia_solicitud", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = comd.Parameters.Add("pn_secuencia_socio", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = comd.Parameters.Add("pn_secuencia_archivo", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = comd.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 5000);
            paramter4.Direction = ParameterDirection.Output;


            bool r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sNumSol = Convert.ToString(paramter1.Value);
            sCodSocio = Convert.ToString(paramter2.Value);
            sArchi = Convert.ToString(paramter3.Value);

            sP_ERR = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();
            if (!r || sP_ERR.Trim().Length != 0)
            {
                return false;
            }
            return r;


        }

        private Boolean ingresoReferencias(string sCodSocio, string sCodEmp, string sNumReg, DataTable dtRef1, DataTable dtRef2, DataTable dtRef3, DataTable dtResidFiscal, DataTable dtConsejoAccionistas, out string sPVError, out string sError, OracleTransaction myTrans)
        {//usada internamente y reutilizada por 'ingresoSociosInformal', 'ingresoSociosJuridica' e 'ingresoSociosNatural'

            bool r = true;
            sPVError = "";
            sError = "";

            OracleCommand comd = new OracleCommand();
            comd.Transaction = myTrans;
            comd.Connection = cn;

            comd.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter1;

            if (dtRef1.Rows[0][0].ToString().Trim().Length != 0)
            {
                for (int i = 0; i < dtRef1.Rows.Count; i++)
                {
                    if (dtRef1.Rows[i][1].ToString().Trim().Length != 0)
                    {

                        comd = new OracleCommand();
                        comd.Transaction = myTrans;
                        comd.Connection = cn;
                        comd.CommandText = "pk_solicitud_socios.p_iref_bancarias";
                        comd.CommandType = CommandType.StoredProcedure;
                        comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
                        comd.Parameters.Add(new OracleParameter("P_REFB_TIPO_CTA", OracleDbType.NVarchar2, 200)).Value = dtRef1.Rows[i][1].ToString();
                        comd.Parameters.Add(new OracleParameter("P_REFB_NUM_CTA", OracleDbType.NVarchar2, 200)).Value = dtRef1.Rows[i][2].ToString();
                        comd.Parameters.Add(new OracleParameter("P_REFB_NOM_INST", OracleDbType.NVarchar2, 200)).Value = dtRef1.Rows[i][0].ToString();
                        comd.Parameters.Add(new OracleParameter("P_REFB_CIFRAS", OracleDbType.NVarchar2, 200)).Value = dtRef1.Rows[i][3].ToString();
                        comd.Parameters.Add(new OracleParameter("P_REFB_OBSERVAC", OracleDbType.NVarchar2, 200)).Value = dtRef1.Rows[i][4].ToString();
                        comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
                        comd.Parameters.Add(new OracleParameter("P_NUM_REGISTRO", OracleDbType.Decimal)).Value = i.ToString();
                        paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(comd, out sError);
                        //sPVError = Convert.ToString(paramter1.Value);
                        sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            sError = "Revise las referencias bancarias." + sError;
                            return false;
                        }
                    }
                }
            }

            if (dtRef2.Rows[0][0].ToString().Trim().Length != 0)
            {
                for (int i = 0; i < dtRef2.Rows.Count; i++)
                {
                    if (dtRef2.Rows[i][1].ToString().Trim().Length != 0)
                    {
                        comd = new OracleCommand();
                        comd.Transaction = myTrans;
                        comd.Connection = cn;
                        comd.CommandText = "pk_solicitud_socios.p_iref_comerciales";
                        comd.CommandType = CommandType.StoredProcedure;
                        comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
                        comd.Parameters.Add(new OracleParameter("P_RECO_ESTABLECI", OracleDbType.NVarchar2, 200)).Value = dtRef2.Rows[i][0].ToString();
                        comd.Parameters.Add(new OracleParameter("P_RECO_DEUDA", OracleDbType.Decimal)).Value = dtRef2.Rows[i][1].ToString();
                        comd.Parameters.Add(new OracleParameter("P_RECO_PLAZO", OracleDbType.NVarchar2, 200)).Value = dtRef2.Rows[i][2].ToString();
                        comd.Parameters.Add(new OracleParameter("P_RECO_PER_PLAZO", OracleDbType.NVarchar2, 200)).Value = dtRef2.Rows[i][3].ToString();
                        comd.Parameters.Add(new OracleParameter("P_RECO_TELEFONO", OracleDbType.NVarchar2, 200)).Value = dtRef2.Rows[i][4].ToString();
                        comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
                        comd.Parameters.Add(new OracleParameter("P_NUM_REGISTRO", OracleDbType.Decimal)).Value = i.ToString();
                        paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(comd, out sError);
                        //sPVError = Convert.ToString(paramter1.Value);
                        sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            sError = "Revise las referencias Comerciales." + sError;
                            return false;
                        }
                    }
                }
            }

            if (dtRef3.Rows[0][0].ToString().Trim().Length != 0)
            {
                for (int i = 0; i < dtRef3.Rows.Count; i++)
                {
                    if (dtRef3.Rows[i][1].ToString().Trim().Length != 0)
                    {
                        comd = new OracleCommand();
                        comd.Transaction = myTrans;
                        comd.Connection = cn;
                        comd.CommandText = "pk_solicitud_socios.p_iref_personales";
                        comd.CommandType = CommandType.StoredProcedure;
                        comd.Parameters.Add(new OracleParameter("CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
                        comd.Parameters.Add(new OracleParameter("RPER_NOMBRE", OracleDbType.NVarchar2, 200)).Value = dtRef3.Rows[i][0].ToString();
                        comd.Parameters.Add(new OracleParameter("RPER_DIRECCION", OracleDbType.NVarchar2, 200)).Value = dtRef3.Rows[i][1].ToString();
                        comd.Parameters.Add(new OracleParameter("RPER_TELEFONO", OracleDbType.NVarchar2, 200)).Value = dtRef3.Rows[i][2].ToString();
                        comd.Parameters.Add(new OracleParameter("CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
                        comd.Parameters.Add(new OracleParameter("P_NUM_REGISTRO", OracleDbType.Decimal)).Value = i.ToString();
                        paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(comd, out sError);
                        //sPVError = Convert.ToString(paramter1.Value);
                        sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            sError = "Revise las referencias personales." + sError;
                            return false;
                        }
                    }
                }
            }

            if (dtResidFiscal != null)
            {
                if (dtResidFiscal.Rows[0][0].ToString().Trim().Length != 0)
                {
                    for (int i = 0; i < dtResidFiscal.Rows.Count; i++)
                    {
                        if (dtResidFiscal.Rows[i][1].ToString().Trim().Length != 0)
                        {
                            comd = new OracleCommand();
                            comd.Transaction = myTrans;
                            comd.Connection = cn;
                            comd.CommandText = "pk_solicitud_socios.p_iresid_fiscal";
                            comd.CommandType = CommandType.StoredProcedure;
                            comd.Parameters.Add(new OracleParameter("CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
                            comd.Parameters.Add(new OracleParameter("PAIS", OracleDbType.NVarchar2, 100)).Value = dtResidFiscal.Rows[i][0].ToString();
                            comd.Parameters.Add(new OracleParameter("ID_FISCAL", OracleDbType.NVarchar2, 100)).Value = dtResidFiscal.Rows[i][2].ToString();
                            paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 5000);
                            paramter1.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(comd, out sError);
                            //sPVError = Convert.ToString(paramter1.Value);
                            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                sError = "Revise los Paises Residencia Fiscal." + sError;
                                return false;
                            }
                        }
                    }
                }
            }

            if (dtConsejoAccionistas != null)
            {

                if (dtConsejoAccionistas.Rows[0][0].ToString().Trim().Length != 0)
                {
                    for (int i = 0; i < dtConsejoAccionistas.Rows.Count; i++)
                    {
                        if (dtConsejoAccionistas.Rows[i][1].ToString().Trim().Length != 0)
                        {
                            comd = new OracleCommand();
                            comd.Transaction = myTrans;
                            comd.Connection = cn;
                            comd.CommandText = "pk_solicitud_socios.p_iconsejo_accionistas";
                            comd.CommandType = CommandType.StoredProcedure;
                            comd.Parameters.Add(new OracleParameter("CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
                            comd.Parameters.Add(new OracleParameter("ID_ACCIONISTA", OracleDbType.NVarchar2, 100)).Value = dtConsejoAccionistas.Rows[i][0].ToString();
                            comd.Parameters.Add(new OracleParameter("RAZON_SOCIAL", OracleDbType.NVarchar2, 100)).Value = dtConsejoAccionistas.Rows[i][1].ToString();
                            comd.Parameters.Add(new OracleParameter("NACIONALIDAD", OracleDbType.NVarchar2, 30)).Value = dtConsejoAccionistas.Rows[i][2].ToString();
                            comd.Parameters.Add(new OracleParameter("PORCENT_ACCIONISTA", OracleDbType.NVarchar2, 5)).Value = dtConsejoAccionistas.Rows[i][3].ToString();

                            paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 5000);
                            paramter1.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(comd, out sError);
                            //sPVError = Convert.ToString(paramter1.Value);
                            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                sError = "Revise Campos Consejo de Administracion Accionistas." + sError;
                                return false;
                            }
                        }
                    }
                }
            }

            return r;
        }

        private Boolean ingresoSociosUbicacion(string sNumSol, string sCodSocio, string s_sing_tipo_id, string s_sing_tip_id, string s_sing_num_id, string s_sing_tip_res,
            string s_sing_lugdir, string s_sing_calle_prin, string s_sing_calle_secu, string s_sing_sect, string s_sing_numcasa, string s_sing_telefon, string s_sing_lugsoli,
            string s_sing_fecsoli, string s_codigo_agencia, string s_sing_estado_soli, string s_sing_observac, string s_sing_fecha_hora_sis, string s_codigo_usuario,
            string s_codigo_empresa, string s_codigo_sucursal, string s_secuencia_arch_solicitud_ing, string s_codigo_clase_persona, string s_sing_telefono_celular,
            string s_tipo_sector, string s_codantmigra, string s_marginal, string s_codigo_gruporg, string sTieneCuenOtrInsFinan, string sTieneFinalidadLucro,
            out string s_p_err, out string sError, OracleTransaction myTrans)
        {//usada internamente y reutilizada por 'ingresoSociosInformal', 'ingresoSociosJuridica' e 'ingresoSociosNatural'
            Decimal sDecimal;
            OracleCommand comd = new OracleCommand();
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "pk_solicitud_socios.p_isolingre";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_SING_NUMSOLI", OracleDbType.Decimal)).Value = sNumSol;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPOPERSONA", OracleDbType.Decimal)).Value = s_sing_tipo_id;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPO_ID", OracleDbType.NVarchar2, 200)).Value = s_sing_tip_id;
            comd.Parameters.Add(new OracleParameter("P_SING_NUMERO_ID", OracleDbType.NVarchar2, 200)).Value = s_sing_num_id;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPO_RESID", OracleDbType.NVarchar2, 200)).Value = s_sing_tip_res;
            comd.Parameters.Add(new OracleParameter("P_SING_LUGDIR", OracleDbType.NVarchar2, 200)).Value = s_sing_lugdir;
            comd.Parameters.Add(new OracleParameter("P_SING_CALLE_PRIN", OracleDbType.NVarchar2, 200)).Value = s_sing_calle_prin;
            comd.Parameters.Add(new OracleParameter("P_SING_CALLE_SECU", OracleDbType.NVarchar2, 200)).Value = s_sing_calle_secu;
            comd.Parameters.Add(new OracleParameter("P_SING_SECTOR", OracleDbType.NVarchar2, 200)).Value = s_sing_sect;
            comd.Parameters.Add(new OracleParameter("P_SING_NUMEROCASA", OracleDbType.NVarchar2, 200)).Value = s_sing_numcasa;
            comd.Parameters.Add(new OracleParameter("P_SING_TELEFONOS", OracleDbType.NVarchar2, 200)).Value = s_sing_telefon;
            comd.Parameters.Add(new OracleParameter("P_SING_LUGSOLI", OracleDbType.NVarchar2, 200)).Value = s_sing_lugsoli;
            comd.Parameters.Add(new OracleParameter("P_SING_FECSOLI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(s_sing_fecsoli).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = s_codigo_agencia;
            comd.Parameters.Add(new OracleParameter("P_SING_ESTADO_SOLI", OracleDbType.Decimal)).Value = s_sing_estado_soli;
            comd.Parameters.Add(new OracleParameter("P_SING_OBSERVAC", OracleDbType.NVarchar2, 200)).Value = s_sing_observac;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_USUARIO", OracleDbType.Decimal)).Value = s_codigo_usuario;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = s_codigo_empresa;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = s_codigo_sucursal;
            comd.Parameters.Add(new OracleParameter("P_SECUENCIA_ARCH_SOLICITUD_ING", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(s_secuencia_arch_solicitud_ing, out sDecimal) ? sDecimal : 0);
            comd.Parameters.Add(new OracleParameter("P_CODIGO_CLASE_PERSONA", OracleDbType.Decimal)).Value = s_codigo_clase_persona;
            comd.Parameters.Add(new OracleParameter("P_SING_TELEFONO_CELULAR", OracleDbType.NVarchar2, 200)).Value = s_sing_telefono_celular;
            comd.Parameters.Add(new OracleParameter("P_TIPO_SECTOR", OracleDbType.NVarchar2, 200)).Value = s_tipo_sector;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_ANTERIOR_MIGRA", OracleDbType.NVarchar2, 200)).Value = s_codantmigra;
            comd.Parameters.Add(new OracleParameter("P_MARGINAL", OracleDbType.NVarchar2, 200)).Value = s_marginal;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_GRUPORG", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(s_codigo_gruporg, out sDecimal) ? sDecimal : 0);

            comd.Parameters.Add(new OracleParameter("PV_TIENE_CUEN_OTR_INS_FINAN", OracleDbType.NVarchar2, 200)).Value = sTieneCuenOtrInsFinan;
            comd.Parameters.Add(new OracleParameter("PV_TIENE_FINALIDAD_LUCRO", OracleDbType.NVarchar2, 200)).Value = sTieneFinalidadLucro;

            OracleParameter paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            //comd.Parameters.Add(new OracleParameter("PN_CODIGO_TIP_SEG", OracleDbType.Decimal)).Value = 1;

            bool r = GrabarActualizarEliminarTransaccion(comd, out sError);

            s_p_err = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || s_p_err.Trim().Length != 0)
            {
                return false;
            }

            return r;

        }


        //EDICIÓN DE SOCIOS PARA MANTENIMIENTO



        public Boolean editaSociosUbicacion(string sNumSol, string sCodSocio, string s_sing_tipo_id, string s_sing_tip_id, string s_sing_num_id, string s_sing_tip_res,
          string s_sing_lugdir, string s_sing_calle_prin, string s_sing_calle_secu, string s_sing_sect, string s_sing_numcasa, string s_sing_telefon, string s_sing_lugsoli,
          string s_sing_fecsoli, string s_codigo_agencia, string s_sing_estado_soli, string s_sing_observac, string s_sing_fecha_hora_sis, string s_codigo_usuario,
          string s_codigo_empresa, string s_codigo_sucursal, string s_secuencia_arch_solicitud_ing, string s_codigo_clase_persona, string s_sing_telefono_celular,
          string s_tipo_sector, string s_codantmigra, string s_marginal, string s_codigo_gruporg,
          string sTieneCuenOtrInsFinan, string sTieneFinalidadLucro,
          out string s_p_err, out string sError, OracleTransaction myTrans)
        {//usada internamente y reutilizada por 'ingresoSociosInformal', 'ingresoSociosJuridica' e 'ingresoSociosNatural'

            OracleCommand comd = new OracleCommand();
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "pk_solicitud_socios.p_isol_modifica";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_SING_NUMSOLI", OracleDbType.Decimal)).Value = sNumSol;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPOPERSONA", OracleDbType.Decimal)).Value = s_sing_tipo_id;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPO_ID", OracleDbType.NVarchar2, 200)).Value = s_sing_tip_id;
            comd.Parameters.Add(new OracleParameter("P_SING_NUMERO_ID", OracleDbType.NVarchar2, 200)).Value = s_sing_num_id;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPO_RESID", OracleDbType.NVarchar2, 200)).Value = s_sing_tip_res;
            comd.Parameters.Add(new OracleParameter("P_SING_LUGDIR", OracleDbType.NVarchar2, 200)).Value = s_sing_lugdir;
            comd.Parameters.Add(new OracleParameter("P_SING_CALLE_PRIN", OracleDbType.NVarchar2, 200)).Value = s_sing_calle_prin;
            comd.Parameters.Add(new OracleParameter("P_SING_CALLE_SECU", OracleDbType.NVarchar2, 200)).Value = s_sing_calle_secu;
            comd.Parameters.Add(new OracleParameter("P_SING_SECTOR", OracleDbType.NVarchar2, 200)).Value = s_sing_sect;
            comd.Parameters.Add(new OracleParameter("P_SING_NUMEROCASA", OracleDbType.NVarchar2, 200)).Value = s_sing_numcasa;
            comd.Parameters.Add(new OracleParameter("P_SING_TELEFONOS", OracleDbType.NVarchar2, 200)).Value = s_sing_telefon;
            comd.Parameters.Add(new OracleParameter("P_SING_LUGSOLI", OracleDbType.NVarchar2, 200)).Value = s_sing_lugsoli;
            comd.Parameters.Add(new OracleParameter("P_SING_FECSOLI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(s_sing_fecsoli).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = s_codigo_agencia;
            comd.Parameters.Add(new OracleParameter("P_SING_ESTADO_SOLI", OracleDbType.Decimal)).Value = s_sing_estado_soli;
            comd.Parameters.Add(new OracleParameter("P_SING_OBSERVAC", OracleDbType.NVarchar2, 200)).Value = s_sing_observac;
            comd.Parameters.Add(new OracleParameter("P_SING_FECHA_HORA_SIS", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(s_sing_fecha_hora_sis));
            comd.Parameters.Add(new OracleParameter("P_CODIGO_USUARIO", OracleDbType.Decimal)).Value = s_codigo_usuario;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = s_codigo_empresa;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = s_codigo_sucursal;
            comd.Parameters.Add(new OracleParameter("P_SECUENCIA_ARCH_SOLICITUD_ING", OracleDbType.Decimal)).Value = s_secuencia_arch_solicitud_ing;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_CLASE_PERSONA", OracleDbType.Decimal)).Value = s_codigo_clase_persona;
            comd.Parameters.Add(new OracleParameter("P_SING_TELEFONO_CELULAR", OracleDbType.NVarchar2, 200)).Value = s_sing_telefono_celular;
            comd.Parameters.Add(new OracleParameter("P_TIPO_SECTOR", OracleDbType.NVarchar2, 200)).Value = s_tipo_sector;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_ANTERIOR_MIGRA", OracleDbType.NVarchar2, 200)).Value = s_codantmigra;
            comd.Parameters.Add(new OracleParameter("P_MARGINAL", OracleDbType.NVarchar2, 200)).Value = s_marginal;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_GRUPORG", OracleDbType.Decimal)).Value = s_codigo_gruporg;

            comd.Parameters.Add(new OracleParameter("PV_TIENE_CUEN_OTR_INS_FINAN", OracleDbType.NVarchar2, 200)).Value = sTieneCuenOtrInsFinan;
            comd.Parameters.Add(new OracleParameter("PV_TIENE_FINALIDAD_LUCRO", OracleDbType.NVarchar2, 200)).Value = sTieneFinalidadLucro;
            /*
             *     IN VARCHAR2,
                               IN VARCHAR2,
             */
            OracleParameter paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(comd, out sError);

            s_p_err = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || s_p_err.Trim().Length != 0)
            {
                return false;
            }

            return r;

        }

        //MODIFICA SOCIOS NATURALES

        public Boolean EditaSociosNatural(string sNumSol, string sCodSocio, string s_sing_tipo_id, string s_sing_tip_id, string s_sing_num_id, string s_sing_tip_res,
          string s_sing_lugdir, string s_sing_calle_prin, string s_sing_calle_secu, string s_sing_sect, string s_sing_numcasa, string s_sing_telefon, string s_sing_lugsoli,
          string s_sing_fecsoli, string s_codigo_agencia, string s_sing_estado_soli, string s_sing_observac, string s_sing_fecha_hora_sis, string s_codigo_usuario,
          string s_codigo_empresa, string s_codigo_sucursal, string s_secuencia_arch_solicitud_ing, string s_codigo_clase_persona, string s_sing_telefono_celular,
          string s_tipo_sector, string s_codantmigra, string s_marginal, string s_codigo_gruporg,

          string sSiApePat, string sSiApeMat, string sNoms, string sEsCivil, string sLugNaci, string sFecNac, string sCodInstr, string sCodOcup, string sSSex, string sEtnia, string sSEstado,
          string sSDirComer, string sSFueIngr, string sSCedRep, string sSNomRep, string sSApePatRep, string sSApeMatRep, string sSCedConyug, string sSNomConyug,
          string sSApePatConyug, string sSApeMatConyug, string sSTipEdadSoc, string sCodProfes, string sCodEmp, string sCodOcupPrinc, string sSObsProfes,
          string sCodDestD, string sFecNacRep_O_Conyug, string sIdRepresentante, string sGeneroRepresentante,
          string sTieneCuenOtrInsFinan, string sTieneFinalidadLucro,
          string sPreg1, string sResp1, string sPreg2, string sPreg3, string sPreg4, string sPreg5, string resp5, string sPreg6, string sEsFinanciera,
          DataTable dtRef1, DataTable dtRef2, DataTable dtRef3, DataSet dtDetalle, DataTable dtResidFiscal,


          out string sP_ERR, out string sError)
        { //ingresosocios.aspx

            bool r = false;

            cn.Open();
            OracleCommand comd = new OracleCommand();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;

            bool b = editaSociosUbicacion(sNumSol, sCodSocio, s_sing_tipo_id, s_sing_tip_id, s_sing_num_id, s_sing_tip_res,
            s_sing_lugdir, s_sing_calle_prin, s_sing_calle_secu, s_sing_sect, s_sing_numcasa, s_sing_telefon, s_sing_lugsoli,
            s_sing_fecsoli, s_codigo_agencia, s_sing_estado_soli, s_sing_observac, s_sing_fecha_hora_sis, s_codigo_usuario,
            s_codigo_empresa, s_codigo_sucursal, s_secuencia_arch_solicitud_ing, s_codigo_clase_persona, s_sing_telefono_celular,
            s_tipo_sector, s_codantmigra, s_marginal, s_codigo_gruporg, sTieneCuenOtrInsFinan, sTieneFinalidadLucro,
            out sP_ERR, out sError, myTrans);

            if (!b || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los campos de Ubicación:" + sError;
                myTrans.Rollback();
                cn.Close();
                return false;
            }

            comd.CommandText = "pk_solicitud_socios.p_isolmodifi_natural";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_PAT", OracleDbType.NVarchar2, 200)).Value = sSiApePat;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_MAT", OracleDbType.NVarchar2, 200)).Value = sSiApeMat;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRES", OracleDbType.NVarchar2, 200)).Value = sNoms;
            comd.Parameters.Add(new OracleParameter("P_SING_ESTADO_CIVIL", OracleDbType.Decimal)).Value = sEsCivil;
            comd.Parameters.Add(new OracleParameter("P_SING_LUGNACI", OracleDbType.NVarchar2, 200)).Value = sLugNaci;
            comd.Parameters.Add(new OracleParameter("P_SING_FECNACI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNac).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_CODIGO_INSTRUCCION", OracleDbType.Decimal)).Value = sCodInstr;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION", OracleDbType.NVarchar2, 200)).Value = sCodOcup;
            comd.Parameters.Add(new OracleParameter("P_SING_SEXO", OracleDbType.NVarchar2, 200)).Value = sSSex;
            comd.Parameters.Add(new OracleParameter("P_SING_ETNIA", OracleDbType.Decimal)).Value = sEtnia;
            comd.Parameters.Add(new OracleParameter("P_SING_ESTADO", OracleDbType.Decimal)).Value = sSEstado;
            comd.Parameters.Add(new OracleParameter("P_SING_DIRECCION_COMERCIAL", OracleDbType.NVarchar2, 200)).Value = sSDirComer;
            comd.Parameters.Add(new OracleParameter("P_SING_FUENTE_INGRESOS", OracleDbType.NVarchar2, 200)).Value = sSFueIngr;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_REPRESENTANTE", OracleDbType.NVarchar2, 200)).Value = sSCedRep;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRES_REPRESENTANTE", OracleDbType.NVarchar2, 200)).Value = sSNomRep;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_PATERNO_REPRES", OracleDbType.NVarchar2, 200)).Value = sSApePatRep;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_MATERNO_REPRES", OracleDbType.NVarchar2, 200)).Value = sSApeMatRep;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_CONYUGE", OracleDbType.NVarchar2, 200)).Value = sSCedConyug;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRES_CONYUGE", OracleDbType.NVarchar2, 200)).Value = sSNomConyug;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_PATERNO_CONYU", OracleDbType.NVarchar2, 200)).Value = sSApePatConyug;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_MATERNO_CONYU", OracleDbType.NVarchar2, 200)).Value = sSApeMatConyug;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPO_EDAD_SOCIO", OracleDbType.Decimal)).Value = sSTipEdadSoc;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_PROFESION", OracleDbType.Decimal)).Value = sCodProfes;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION_PRINCIPAL", OracleDbType.NVarchar2, 200)).Value = sCodOcupPrinc;
            comd.Parameters.Add(new OracleParameter("P_SING_OBSERVACION_PROFESION", OracleDbType.NVarchar2, 200)).Value = sSObsProfes;
            OracleParameter paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            comd.Parameters.Add(new OracleParameter("pn_CODIGO_DESTINO_DET", OracleDbType.NVarchar2, 200)).Value = sCodDestD;
            comd.Parameters.Add(new OracleParameter("P_FECNACI_REPRES_O_CONY", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNacRep_O_Conyug).ToString("dd/MM/yyyy")));

            comd.Parameters.Add(new OracleParameter("P_IDENF_REPRES", OracleDbType.NVarchar2, 200)).Value = sIdRepresentante;
            comd.Parameters.Add(new OracleParameter("P_GENERO_REPRES", OracleDbType.NVarchar2, 200)).Value = sGeneroRepresentante;

            r = GrabarActualizarEliminarTransaccion(comd, out sError);

            sP_ERR = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los datos de persona natural. " + sError + sP_ERR;
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            comd.CommandText = "pk_solicitud_socios.p_modifi_residencia_fiscal";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.NVarchar2, 1)).Value = "1";
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA1", OracleDbType.NVarchar2, 1)).Value = sPreg1;
            comd.Parameters.Add(new OracleParameter("P_RESPUESTA1", OracleDbType.NVarchar2, 200)).Value = sResp1;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA2", OracleDbType.NVarchar2, 1)).Value = sPreg2;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA3", OracleDbType.NVarchar2, 1)).Value = sPreg3;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA4", OracleDbType.NVarchar2, 1)).Value = sPreg4;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA5", OracleDbType.NVarchar2, 1)).Value = sPreg5;
            comd.Parameters.Add(new OracleParameter("P_RESPUESTA5", OracleDbType.NVarchar2, 200)).Value = sResp1;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA6", OracleDbType.NVarchar2, 1)).Value = sPreg6;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPO_PERSONA", OracleDbType.NVarchar2, 1)).Value = s_sing_tipo_id;
            comd.Parameters.Add(new OracleParameter("P_ES_FINANCIERA", OracleDbType.NVarchar2, 1)).Value = sEsFinanciera;

            OracleParameter paramter2 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            //sP_ERR = Convert.ToString(paramter1.Value);

            r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sP_ERR = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (!r || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los datos de RESIDENCIA FISCAL. " + sError;
                myTrans.Rollback();
                cn.Close();
                return r;
            }


            bool bb = ingresoReferencias(sCodSocio, sCodEmp, sNumSol, dtRef1, dtRef2, dtRef3, dtResidFiscal, null, out sP_ERR, out sError, myTrans);
            if (!bb || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return false;
            }
            else
            {
                myTrans.Commit();
                return true;
            }

        }

        public Boolean EditaSociosJuridica(string sNumSol, string sCodSocio, string s_sing_tipo_id, string s_sing_tip_id, string s_sing_num_id, string s_sing_tip_res,
          string s_sing_lugdir, string s_sing_calle_prin, string s_sing_calle_secu, string s_sing_sect, string s_sing_numcasa, string s_sing_telefon, string s_sing_lugsoli,
          string s_sing_fecsoli, string s_codigo_agencia, string s_sing_estado_soli, string s_sing_observac, string s_sing_fecha_hora_sis, string s_codigo_usuario,
          string s_codigo_empresa, string s_codigo_sucursal, string s_secuencia_arch_solicitud_ing, string s_codigo_clase_persona, string s_sing_telefono_celular,
          string s_tipo_sector, string s_codantmigra, string s_marginal, string s_codigo_gruporg,

          string sRazSoci, string sApeRep1, string sNomRep1, string sCedRep1, string sFecNacRep1, string sApeRep2, string sNomRep2, string sCedRep2, string sFecNacRep2,
          string sEstado, string sSDirComer, string sSFueIngr, string sCodEmpresa, string sCodSoci, string sCodOcupaPrin, string sCodDestD, string sCodOcupa,
          string sGeneroRepres1, string sGeneroRepres2, string sCodigoIDRepre1, string sCodigoIDRepre2, string sEmailJuridico, string sFechaConstitucion, string sObjetoSocio,

          string sTieneCuenOtrInsFinan, string sTieneFinalidadLucro,

          string sPreg1, string sResp1, string sPreg2, string sPreg3, string sPreg4, string sPreg5, string resp5, string sPreg6, string sEsFinanciera,
          DataTable dtRef1, DataTable dtRef2, DataTable dtRef3, DataSet dtDetalle, DataTable dtResidFiscal, DataTable dtConsejoAccionistas,

          out string sP_ERR, out string sError)
        { //ingresosocios.aspx

            bool r = false;

            cn.Open();
            OracleCommand comd = new OracleCommand();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;

            bool b = editaSociosUbicacion(sNumSol, sCodSocio, s_sing_tipo_id, s_sing_tip_id, s_sing_num_id, s_sing_tip_res,
            s_sing_lugdir, s_sing_calle_prin, s_sing_calle_secu, s_sing_sect, s_sing_numcasa, s_sing_telefon, s_sing_lugsoli,
            s_sing_fecsoli, s_codigo_agencia, s_sing_estado_soli, s_sing_observac, s_sing_fecha_hora_sis, s_codigo_usuario,
            s_codigo_empresa, s_codigo_sucursal, s_secuencia_arch_solicitud_ing, s_codigo_clase_persona, s_sing_telefono_celular,
            s_tipo_sector, s_codantmigra, s_marginal, s_codigo_gruporg, sTieneCuenOtrInsFinan, sTieneFinalidadLucro,
            out sP_ERR, out sError, myTrans);

            if (!b || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los campos de Ubicación:" + sError;
                myTrans.Rollback();
                cn.Close();
                return false;
            }

            comd.CommandText = "pk_solicitud_socios.p_isolmodifi_juridica";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_SING_RAZON_SOCIAL", OracleDbType.NVarchar2, 200)).Value = sRazSoci;
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_REPRES1", OracleDbType.NVarchar2, 200)).Value = sApeRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRE_REPRES1", OracleDbType.NVarchar2, 200)).Value = sNomRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_REP1", OracleDbType.NVarchar2, 200)).Value = sCedRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_FECNACI_REP1", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNacRep1).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_REPRES2", OracleDbType.NVarchar2, 200)).Value = sApeRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRE_REPRES2", OracleDbType.NVarchar2, 200)).Value = sNomRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_REP2", OracleDbType.NVarchar2, 200)).Value = sCedRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_FECNACI_REP2", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNacRep2).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_SING_ESTADO", OracleDbType.NVarchar2, 200)).Value = sEstado;

            comd.Parameters.Add(new OracleParameter("P_SING_DIRECCION_COMERCIAL", OracleDbType.NVarchar2, 200)).Value = sSDirComer;
            comd.Parameters.Add(new OracleParameter("P_SING_FUENTE_INGRESOS", OracleDbType.NVarchar2, 200)).Value = sSFueIngr;


            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSoci;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION_PRINCIPAL", OracleDbType.NVarchar2, 200)).Value = sCodOcupaPrin;
            comd.Parameters.Add(new OracleParameter("pn_CODIGO_DESTINO_DET", OracleDbType.NVarchar2, 200)).Value = sCodDestD;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION", OracleDbType.NVarchar2, 200)).Value = sCodOcupa;

            comd.Parameters.Add(new OracleParameter("PV_GENERO_REPRES1", OracleDbType.NVarchar2, 200)).Value = sGeneroRepres1;
            comd.Parameters.Add(new OracleParameter("PV_GENERO_REPRES2", OracleDbType.NVarchar2, 200)).Value = sGeneroRepres2;
            comd.Parameters.Add(new OracleParameter("PV_IDENF_REP1", OracleDbType.NVarchar2, 200)).Value = sCodigoIDRepre1;
            comd.Parameters.Add(new OracleParameter("PV_IDENF_REP2", OracleDbType.NVarchar2, 200)).Value = sCodigoIDRepre2;
            comd.Parameters.Add(new OracleParameter("PV_EMAIL", OracleDbType.NVarchar2, 200)).Value = sEmailJuridico;
            comd.Parameters.Add(new OracleParameter("PD_FECHA_CONSTITUCION", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaConstitucion).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("PV_OBJETO_SOCIAL_EMPRESA", OracleDbType.NVarchar2, 1000)).Value = sObjetoSocio;

            OracleParameter paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sP_ERR = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (!r || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los datos de persona jurídica. " + sError;
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            comd.CommandText = "pk_solicitud_socios.p_modifi_residencia_fiscal";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.NVarchar2, 1)).Value = "1";
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA1", OracleDbType.NVarchar2, 1)).Value = sPreg1;
            comd.Parameters.Add(new OracleParameter("P_RESPUESTA1", OracleDbType.NVarchar2, 200)).Value = sResp1;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA2", OracleDbType.NVarchar2, 1)).Value = sPreg2;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA3", OracleDbType.NVarchar2, 1)).Value = sPreg3;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA4", OracleDbType.NVarchar2, 1)).Value = sPreg4;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA5", OracleDbType.NVarchar2, 1)).Value = sPreg5;
            comd.Parameters.Add(new OracleParameter("P_RESPUESTA5", OracleDbType.NVarchar2, 200)).Value = sResp1;
            comd.Parameters.Add(new OracleParameter("P_PREGUNTA6", OracleDbType.NVarchar2, 1)).Value = sPreg6;
            comd.Parameters.Add(new OracleParameter("P_SING_TIPO_PERSONA", OracleDbType.NVarchar2, 1)).Value = s_sing_tipo_id;
            comd.Parameters.Add(new OracleParameter("P_ES_FINANCIERA", OracleDbType.NVarchar2, 1)).Value = sEsFinanciera;

            OracleParameter paramter2 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            //sP_ERR = Convert.ToString(paramter1.Value);

            r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sP_ERR = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (!r || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los datos de RESIDENCIA FISCAL. " + sError;
                myTrans.Rollback();
                cn.Close();
                return r;
            }


            bool bb = ingresoReferencias(sCodSocio, sCodEmpresa, sNumSol, dtRef1, dtRef2, dtRef3, dtResidFiscal, dtConsejoAccionistas, out sP_ERR, out sError, myTrans);
            if (!bb || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return false;
            }
            else
            {
                myTrans.Commit();
                return true;
            }

        }


        /*////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////CODIGO MODIFICADO//////////////////////////////////////////////////////////////////////*/
        public Boolean EditaSociosInformal(string sNumSol, string sCodSocio, string s_sing_tipo_id, string s_sing_tip_id, string s_sing_num_id, string s_sing_tip_res,
           string s_sing_lugdir, string s_sing_calle_prin, string s_sing_calle_secu, string s_sing_sect, string s_sing_numcasa, string s_sing_telefon, string s_sing_lugsoli,
           string s_sing_fecsoli, string s_codigo_agencia, string s_sing_estado_soli, string s_sing_observac, string s_sing_fecha_hora_sis, string s_codigo_usuario,
           string s_codigo_empresa, string s_codigo_sucursal, string s_secuencia_arch_solicitud_ing, string s_codigo_clase_persona, string s_sing_telefono_celular,
           string s_tipo_sector, string s_codantmigra, string s_marginal, string s_codigo_gruporg,

           string sRazSoci, string sFinaOrg, string sApeRep1, string sNomRep1, string sCedRep1, string sFecNacRep1, string sApeRep2, string sNomRep2, string sCedRep2, string sFecNacRep2,
           string sEstado, string sSDirComer, string sSFueIngr, string sCodEmpresa, string sCodSoci, string sObserva, string sCodOcupaPrin, string sCodDestD, string sCodOcupa,
           string sTieneCuenOtrInsFinan, string sTieneFinalidadLucro,
           DataTable dtRef1, DataTable dtRef2, DataTable dtRef3, DataSet dtDetalle,

           out string sP_ERR, out string sError)
        { //ingresosocios.aspx -->ORGANIZACION DE HECHO(?)
            bool r = false;

            cn.Open();
            OracleCommand comd = new OracleCommand();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;

            bool b = editaSociosUbicacion(sNumSol, sCodSocio, s_sing_tipo_id, s_sing_tip_id, s_sing_num_id, s_sing_tip_res,
           s_sing_lugdir, s_sing_calle_prin, s_sing_calle_secu, s_sing_sect, s_sing_numcasa, s_sing_telefon, s_sing_lugsoli,
           s_sing_fecsoli, s_codigo_agencia, s_sing_estado_soli, s_sing_observac, s_sing_fecha_hora_sis, s_codigo_usuario,
           s_codigo_empresa, s_codigo_sucursal, s_secuencia_arch_solicitud_ing, s_codigo_clase_persona, s_sing_telefono_celular,
           s_tipo_sector, s_codantmigra, s_marginal, s_codigo_gruporg, sTieneCuenOtrInsFinan, sTieneFinalidadLucro, out sP_ERR, out sError, myTrans);

            if (!b || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los campos de Ubicación:" + sError;
                myTrans.Rollback();
                cn.Close();
                return false;
            }

            comd.CommandText = "pk_solicitud_socios.p_isolmodifi_informales";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("P_SING_RAZON_SOCIAL", OracleDbType.NVarchar2, 200)).Value = sRazSoci;

            comd.Parameters.Add(new OracleParameter("P_SING_FINALIDAD_ORGANIZACION", OracleDbType.NVarchar2, 200)).Value = sFinaOrg;//CODIGO AGREGADO

            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_REPRES1", OracleDbType.NVarchar2, 200)).Value = sApeRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRE_REPRES1", OracleDbType.NVarchar2, 200)).Value = sNomRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_REP1", OracleDbType.NVarchar2, 200)).Value = sCedRep1;
            comd.Parameters.Add(new OracleParameter("P_SING_FECNACI_REP1", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNacRep1).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_SING_APELLIDO_REPRES2", OracleDbType.NVarchar2, 200)).Value = sApeRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_NOMBRE_REPRES2", OracleDbType.NVarchar2, 200)).Value = sNomRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_CEDULA_REP2", OracleDbType.NVarchar2, 200)).Value = sCedRep2;
            comd.Parameters.Add(new OracleParameter("P_SING_FECNACI_REP2", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecNacRep2).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("P_SING_ESTADO", OracleDbType.NVarchar2, 200)).Value = sEstado;

            comd.Parameters.Add(new OracleParameter("P_SING_DIRECCION_COMERCIAL", OracleDbType.NVarchar2, 200)).Value = sSDirComer;//CODIGO AGREGADO
            comd.Parameters.Add(new OracleParameter("P_SING_FUENTE_INGRESOS", OracleDbType.NVarchar2, 200)).Value = sSFueIngr;//CODIGO AGREGADO

            comd.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSoci;
            comd.Parameters.Add(new OracleParameter("P_SING_OBSERVACIONES", OracleDbType.NVarchar2, 200)).Value = sObserva;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION_PRINCIPAL", OracleDbType.NVarchar2, 200)).Value = sCodOcupaPrin;
            comd.Parameters.Add(new OracleParameter("pn_CODIGO_DESTINO_DET", OracleDbType.NVarchar2, 200)).Value = sCodDestD;
            comd.Parameters.Add(new OracleParameter("P_CODIGO_OCUPACION", OracleDbType.NVarchar2, 200)).Value = sCodOcupa;
            OracleParameter paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            //sP_ERR = Convert.ToString(paramter1.Value);

            r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sP_ERR = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (!r || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los datos de socio informal. " + sError;
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            bool bb = ingresoReferencias(sCodSocio, sCodEmpresa, sNumSol, dtRef1, dtRef2, dtRef3, null, null, out sP_ERR, out sError, myTrans);
            if (!bb || sP_ERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return false;
            }
            else
            {
                myTrans.Commit();
                return true;
            }
        }

        public Boolean ActualizaSociosA(string sSING_NUMSOLI, string sCODIGO_SOCIO, string sSING_TIPOPERSONA, string sSING_TIPO_ID, string sSING_NUMERO_ID, string sSING_TIPO_RESID,
            string sSING_LUGDIR, string sSING_CALLE_PR, string sSING_CALLE_SECU, string sSING_SECTOR, string sSING_NUMEROCASA, string sSING_TELEFONOS, string sSING_LUGSOLI,
            string sSING_FECSOLI, string sCODIGO_AGENCIA, string sSING_ESTADO_SOLI, string sSING_OBSERVAC, string sSING_FECHA_HORA_SIS, string sCODIGO_USUARIO, string sCODIGO_EMPRESA,
            string sCODIGO_SUCURSAL, string sSECUENCIA_ARCH_SOLICITUD_G, string sCODIGO_CLASE_PERSONA, string sSING_TELEFONO_CELULAR, string sTIPO_SECTOR, string sMARGAL,
            string sCODIGO_GRUPORG, out string sERR, out string sError)
        { //ingresosocios.aspx
            bool r = false;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comd = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "pk_solicitud_socios.p_asolingre";
            comd.CommandType = CommandType.StoredProcedure;

            comd.Parameters.Add(new OracleParameter("p_sing_numsoli", OracleDbType.Decimal)).Value = sSING_NUMSOLI;
            comd.Parameters.Add(new OracleParameter("p_codigo_socio", OracleDbType.Decimal)).Value = sCODIGO_SOCIO;
            comd.Parameters.Add(new OracleParameter("p_sing_tipopersona", OracleDbType.Decimal)).Value = sSING_TIPOPERSONA;
            comd.Parameters.Add(new OracleParameter("p_sing_tipo_id", OracleDbType.NVarchar2, 200)).Value = sSING_TIPO_ID;
            comd.Parameters.Add(new OracleParameter("p_sing_numero_id", OracleDbType.NVarchar2, 200)).Value = sSING_NUMERO_ID;
            comd.Parameters.Add(new OracleParameter("p_sing_tipo_resid", OracleDbType.NVarchar2, 200)).Value = sSING_TIPO_RESID;
            comd.Parameters.Add(new OracleParameter("p_sing_lugdir", OracleDbType.NVarchar2, 200)).Value = sSING_LUGDIR;
            comd.Parameters.Add(new OracleParameter("p_sing_calle_prin", OracleDbType.NVarchar2, 200)).Value = sSING_CALLE_PR;
            comd.Parameters.Add(new OracleParameter("p_sing_calle_secu", OracleDbType.NVarchar2, 200)).Value = sSING_CALLE_SECU;
            comd.Parameters.Add(new OracleParameter("p_sing_sector", OracleDbType.NVarchar2, 200)).Value = sSING_SECTOR;
            comd.Parameters.Add(new OracleParameter("p_sing_numerocasa", OracleDbType.NVarchar2, 200)).Value = sSING_NUMEROCASA;
            comd.Parameters.Add(new OracleParameter("p_sing_telefonos", OracleDbType.NVarchar2, 200)).Value = sSING_TELEFONOS;
            comd.Parameters.Add(new OracleParameter("p_sing_lugsoli", OracleDbType.NVarchar2, 200)).Value = sSING_LUGSOLI;
            comd.Parameters.Add(new OracleParameter("p_sing_fecsoli", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sSING_FECSOLI).ToString("dd/MM/yyyy")));
            comd.Parameters.Add(new OracleParameter("p_codigo_agencia", OracleDbType.Decimal)).Value = sCODIGO_AGENCIA;
            comd.Parameters.Add(new OracleParameter("p_sing_estado_soli", OracleDbType.Decimal)).Value = sSING_ESTADO_SOLI;
            comd.Parameters.Add(new OracleParameter("p_sing_observac", OracleDbType.NVarchar2, 200)).Value = sSING_OBSERVAC;
            comd.Parameters.Add(new OracleParameter("p_sing_fecha_hora_sis", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sSING_FECHA_HORA_SIS));
            comd.Parameters.Add(new OracleParameter("p_codigo_usuario", OracleDbType.Decimal)).Value = sCODIGO_USUARIO;
            comd.Parameters.Add(new OracleParameter("p_codigo_empresa", OracleDbType.Decimal)).Value = sCODIGO_EMPRESA;
            comd.Parameters.Add(new OracleParameter("p_codigo_sucursal", OracleDbType.Decimal)).Value = sCODIGO_SUCURSAL;
            comd.Parameters.Add(new OracleParameter("p_secuencia_arch_solicitud_ing", OracleDbType.Decimal)).Value = sSECUENCIA_ARCH_SOLICITUD_G;
            comd.Parameters.Add(new OracleParameter("p_codigo_clase_persona", OracleDbType.Decimal)).Value = sCODIGO_CLASE_PERSONA;
            comd.Parameters.Add(new OracleParameter("p_sing_telefono_celular", OracleDbType.NVarchar2, 200)).Value = sSING_TELEFONO_CELULAR;
            comd.Parameters.Add(new OracleParameter("p_tipo_sector", OracleDbType.NVarchar2, 200)).Value = sTIPO_SECTOR;
            comd.Parameters.Add(new OracleParameter("p_marginal", OracleDbType.NVarchar2, 200)).Value = sMARGAL;
            comd.Parameters.Add(new OracleParameter("p_codigo_gruporg", OracleDbType.Decimal)).Value = sCODIGO_GRUPORG;

            OracleParameter paramter1 = comd.Parameters.Add("P_ERR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            //sERR = Convert.ToString(paramter1.Value);

            r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sERR = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (!r || sERR.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                sError = "Revise los datos de socio informal. " + sError;
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                return true;
            }
        }

        public Boolean AdiosReferencias(string sCodSocio, out string sPvError, out string sError)
        {//
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comd = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;
            comd.CommandText = "pk_solicitud_socios.p_elimina_referencias";
            comd.CommandType = CommandType.StoredProcedure;
            comd.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            OracleParameter paramter1 = comd.Parameters.Add("p_err", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            bool r = GrabarActualizarEliminarTransaccion(comd, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            //sPvError = Convert.ToString(paramter1.Value);
            myTrans.Commit();//terminar

            return r;
        }

        //********************************************************************************************************************************************
        //********************************************************************************************************************************************
        //********************************************************************************************************************************************
        //********************************************************************************************************************************************
        //********************************************************************************************************************************************

        public DataSet CargarP_TIPO_PAGOS_CRED(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_credito.P_TIPO_PAGOS_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPO_PAGOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public Boolean GrabarPagosCredito(string sCodigoEmpresa, string sCodigoMoneda, string sValorPago, string sCodSocio, string sNumCredit, string sNumCuenta,
                                          string sNumCuotasPaga, string sCodSuc, string sUsuario, string sCodigoTipoPago, string sObservaciones, string sCodConceptoPrecancelacion,
                                          out string sSecuencia, out string sPVError, out string sError)
        {//pagoscredito.aspx
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "pk_pagos_credito.p_graba_pago";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_valorpago", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorPago, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCredit;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumCuenta, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_numcuotaspaga", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumCuotasPaga, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_pago", OracleDbType.Decimal)).Value = sCodigoTipoPago;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 5000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concep_precancela", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodConceptoPrecancelacion, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_secuenciapago", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter7 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter7.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sSecuencia = Convert.ToString(paramter1.Value);

            sPVError = paramter7.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter7.Value.ToString();

            bool contiene = sPVError.Contains("CHK_PAGOS");

            string resultado = "";
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
            {
                resultado = sPVError;
                //'if (resultado.ToString().Equals("CHK_PAGOS"))
                if (sPVError.Contains("CHK_PAGOS").Equals("true"))
                {
                    sPVError = "No existe saldo suficiente para realizar el pago en tabla capta_saldos_pagos";
                }
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public Boolean GrabarPagosTotalCredito(string sCodigoEmpresa, string sCodigoMoneda, string sValorPagoTot, string sCodSocio, string sNumCredit,
            string sNumCuenta, string sCodSuc, string sUsuario, string sCodigoTipoPago, string sObservaciones, string sCodConceptoPrecancelacion,
            out string sSecuencia, out string sPVError, out string sError)
        {//pagoscredito.aspx
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_pagos_credito.p_graba_pago_total";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_valorpagototal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorPagoTot, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCredit;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_PAGO", OracleDbType.Decimal)).Value = sCodigoTipoPago;

            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 5000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concep_precancela", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodConceptoPrecancelacion, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_secuenciapago", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sSecuencia = Convert.ToString(paramter1.Value);
            //sPVError = Convert.ToString(paramter2.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        public DataSet DevuelveReimpresion(string sCodEmp, string sCodigoMoneda, string sCodCli, string sCodProd, string sNumCuen, string sCodUsuario, string sNumLibCab,
            string sNumLibDet, string sComodinIn, string sNumLineaIn, string sComodinFi, string sNumLineaFi, out string sMensaje, out string sPV_Error, out string sError)
        {//reimpresionLibreta.aspx
            OracleCommand myCMD = new OracleCommand("pk_reimp_libreta.p_imp_rep_libreta", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_cliente", OracleDbType.Decimal)).Value = sCodCli;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuen;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nro_libreta_cab", OracleDbType.NVarchar2, 200)).Value = sNumLibCab;
            myCMD.Parameters.Add(new OracleParameter("pv_nro_libreta_det", OracleDbType.NVarchar2, 200)).Value = sNumLibDet;
            myCMD.Parameters.Add(new OracleParameter("pv_comodin_ini", OracleDbType.NVarchar2, 200)).Value = sComodinIn;
            myCMD.Parameters.Add(new OracleParameter("pn_num_linea_ini", OracleDbType.Decimal)).Value = sNumLineaIn;
            myCMD.Parameters.Add(new OracleParameter("pv_comodin_fin", OracleDbType.NVarchar2, 200)).Value = sComodinFi;
            myCMD.Parameters.Add(new OracleParameter("pn_num_linea_fin", OracleDbType.Decimal)).Value = sNumLineaFi;

            myCMD.Parameters.Add("cabeceralibreta_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("detallecara1_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("detallecara2_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return ds;
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

        public Boolean entregaChequesCabDet(string sCodigoEmpresa, string sRdesde, string sRhasta, string sCodBanc, string sCuentBanc, string sSucursal, string sAgencia,
           string sSucursalDesti, string sAgenciaDesti, string sUsuario, string sFechaIngreso, DataTable dt, out string sSecuencia, out string sPVError, out string sError)
        {//José (certificadosDeposito.aspx)

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comd = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comd.Transaction = myTrans;
            comd.Connection = cn;

            comd.CommandText = "pk_modulo_retiro_cheques.p_cabecera_control_cheques";

            comd.CommandType = CommandType.StoredProcedure;
            //CABECERA
            comd.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comd.Parameters.Add(new OracleParameter("pn_rango_desde_ch", OracleDbType.Decimal)).Value = sRdesde;
            comd.Parameters.Add(new OracleParameter("pn_rango_hasta_ch", OracleDbType.Decimal)).Value = sRhasta;
            comd.Parameters.Add(new OracleParameter("pn_codigo_banco", OracleDbType.Decimal)).Value = sCodBanc;
            comd.Parameters.Add(new OracleParameter("pv_cuenta_banco", OracleDbType.NVarchar2, 200)).Value = sCuentBanc;
            comd.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sSucursal;
            comd.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sAgencia;
            comd.Parameters.Add(new OracleParameter("pn_codigo_sucursal_dest", OracleDbType.Decimal)).Value = sSucursalDesti;
            comd.Parameters.Add(new OracleParameter("pn_codigo_agencia_dest", OracleDbType.Decimal)).Value = sAgenciaDesti;
            comd.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;
            comd.Parameters.Add(new OracleParameter("pd_fecha_ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIngreso).ToString("dd/MM/yyyy")));

            OracleParameter paramter1 = comd.Parameters.Add("pn_secuencia_id", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = comd.Parameters.Add("pv_codigoerror", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(comd, out sError);

            sSecuencia = Convert.ToString(paramter1.Value);
            //sPVError = Convert.ToString(paramter2.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public Boolean registroPagoTotalChequesTransa(string spEstado, string sNumCheq, string sCuentBanc, string sCodBanc, string sCodigoEmpresa, string sCodSucDest,
            string sCodAgenDest, string sCodSocio, string sNumCuenta, string sValor, string sNomDueno, string sNomBenef, string sCeduRuc, string sCodUsuarioReg, string sCodProd,
            string sCodigoMoneda, string sNumComp, out string sPVError, out string sError)
        {//retirochequestransa.aspx
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_modulo_retiro_cheques.p_transacciones";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = spEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheq;
            //myCMD.Parameters.Add(new OracleParameter("pv_cuenta_banco", OracleDbType.NVarchar2, 200)).Value = sCuentBanc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_banco", OracleDbType.Decimal)).Value = sCodBanc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            //myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia_dest", OracleDbType.Decimal)).Value = sCodAgenDest;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValor));
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_dueno", OracleDbType.NVarchar2, 200)).Value = sNomDueno;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_beneficiario_ch", OracleDbType.NVarchar2, 200)).Value = sNomBenef;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula_ruc", OracleDbType.NVarchar2, 200)).Value = sCeduRuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_registra", OracleDbType.Decimal)).Value = sCodUsuarioReg;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pv_numcomprobante", OracleDbType.NVarchar2, 200)).Value = sNumComp;           

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        public Boolean anulacionChequesEntrega(string spEstado, string sNumCheq, string sCuentBanc, string sCodBanc, string sCodigoEmpresa, string sCodSucDest,
            string sCodAgenDest, string sCodSocio, string sNumCuenta, string sCeduRuc, string sCodUsuarioReg, string sNumCompr, string sValorCheq,
            out string spNumTrax, out string sPVError, out string sError)
        {//AnulacionCheques.aspx
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_modulo_retiro_cheques.p_anula_cheques";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = spEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheq;
            myCMD.Parameters.Add(new OracleParameter("pv_cuenta_banco", OracleDbType.NVarchar2, 200)).Value = sCuentBanc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_banco", OracleDbType.Decimal)).Value = sCodBanc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia_dest", OracleDbType.Decimal)).Value = sCodAgenDest;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("pv_cedularuc", OracleDbType.NVarchar2, 200)).Value = sCeduRuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigousuario", OracleDbType.Decimal)).Value = sCodUsuarioReg;
            myCMD.Parameters.Add(new OracleParameter("pv_numcomprobante", OracleDbType.NVarchar2, 200)).Value = sNumCompr;
            myCMD.Parameters.Add(new OracleParameter("pn_valorcheque", OracleDbType.NVarchar2, 200)).Value = sValorCheq;

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_numerotrx", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            spNumTrax = Convert.ToString(paramter1.Value);
            //sPVError = Convert.ToString(paramter2.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }



        public Boolean entregaChequesGraba(string spEstado, string sNumCheq, string sCodBanc, string sCodigoEmpresa, string sCodSoci, string sNumCuent,
           string sActiFinan, string sTipoCli, string sProd, string sCodMone, string sCedula, string sNumCmpte, string sVEfectivo, string sVCheque,
            string sObserva, string sCodSuc, string sCodAge, string sCodMaq, string sCoduser,
           out string spNumTrax, out string sLicitudOUT, out string sPVError, out string sError)
        {//EntregaCheques.aspx
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_modulo_retiro_cheques.p_grabar";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = spEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheq;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_banco", OracleDbType.Decimal)).Value = sCodBanc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSoci;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuent;
            myCMD.Parameters.Add(new OracleParameter("pn_actividadfinanciera", OracleDbType.Decimal)).Value = sActiFinan;//1
            myCMD.Parameters.Add(new OracleParameter("pn_tipocliente", OracleDbType.Decimal)).Value = sTipoCli;//1
            myCMD.Parameters.Add(new OracleParameter("pn_producto", OracleDbType.Decimal)).Value = sProd;
            myCMD.Parameters.Add(new OracleParameter("pn_moneda", OracleDbType.Decimal)).Value = sCodMone;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.NVarchar2, 200)).Value = sCedula;
            myCMD.Parameters.Add(new OracleParameter("pv_numerocmpte", OracleDbType.NVarchar2, 200)).Value = sNumCmpte;
            myCMD.Parameters.Add(new OracleParameter("pn_valorefectivo", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sVCheque));
            myCMD.Parameters.Add(new OracleParameter("pn_valorcheque", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sVEfectivo));//0
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObserva;//"RETIRO EN CHEQUE"
            myCMD.Parameters.Add(new OracleParameter("pn_codigosucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoagencia", OracleDbType.Decimal)).Value = sCodAge;
            myCMD.Parameters.Add(new OracleParameter("pv_maquina", OracleDbType.NVarchar2, 200)).Value = sCodMaq;
            myCMD.Parameters.Add(new OracleParameter("pn_codigousuario", OracleDbType.Decimal)).Value = sCoduser;

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_numerotrx", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramterLicitud = myCMD.Parameters.Add("Pv_licitud", OracleDbType.NVarchar2, 200);
            paramterLicitud.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            spNumTrax = Convert.ToString(paramter1.Value);
            //sPVError = Convert.ToString(paramter2.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            sLicitudOUT = paramterLicitud.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterLicitud.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        //21/12/2015
        //******ingresosocios.aspx
        public DataSet CargarRubrosSocio(string sCodSocio, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_CONSULTA_SOCIOS_RUB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            //
            myCMD.Parameters.Add("C_SOCIOS_RUB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //18/12/2015
        //******ingresosocios.aspx
        public DataSet CargarSociosTipRub(out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_SOLICITUD_SOCIOS.P_SOCIOS_TIPO_RUBROS", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("C_TIPOSSEGSOC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public Boolean Licitud(string sCodSocio, string sCodigoProducto, string scodigoMoneda, string sNumCuenta, string sCodEmpresa, string sCodUsuario, string sCodSucursal, string sCodAgencia, out string sLicitud, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "P_LICITUD_FONDOS_ACUMULADA";

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = scodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgencia;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sLicitud = Convert.ToString(paramter1.Value);


            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        //16/11/2016
        //*******************ReimpresionLicitud.aspx
        public DataSet ListaLicitud(string sCodSocio, string sFechaIni, string sFechaFin, string sOpcion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_REIMPRIME_LICITUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_opcion", OracleDbType.NVarchar2, 200)).Value = sOpcion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //16/11/2016
        //*******************ReimpresionLicitud.aspx
        public DataSet DatosLicitudReimprime(string sNumCuenta, string sCodigoProducto, string scodigoMoneda, string sCodigoEmpresa, string sSecuencia, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_DAT_REIM_LICITUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = scodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_secuencia", OracleDbType.Decimal)).Value = sSecuencia;
            myCMD.Parameters.Add("C_LICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        ///17/11/2016
        ///Graba Actividad Economica de Socios dentro de formulario de Licitud,
        public Boolean ActualizaActividadEco(string sCodigoSocio, string sCodOcup, string sCodOcupPrinc,
                                             string sCodDestD, out string sPVError, out string sError)

        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SOLICITUD_SOCIOS.P_ACTUALIZA_ACT_ECO";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Ocupacion", OracleDbType.NVarchar2, 200)).Value = sCodOcup;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Ocupacion_pricipal", OracleDbType.NVarchar2, 200)).Value = sCodOcupPrinc;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Destino_det", OracleDbType.NVarchar2, 200)).Value = sCodDestD;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        ///21/11/2016
        ///Graba Licitudes para reimpresiones.
        public Boolean GrabarLicitudes(string sCuenNumeroCuenta, string sSaldoTransa, string sMoviFechaTrans, string sCodMoneda,
                                       string sCodEmpresa, string sCodSocio, string sCodUsuario, string sCodSucursal, string sCodAgencia,
                                       string sNomReaTransa, string sDirReaTransa, string sCiRucReaTransa, string sCiudadReaTransa,
                                       string sTelfReaTransa, string sCodOcupReaTransa, string sCodDesDetReaTransa, string sCodOcupaPrinReaTransa,
                                       string sCodProfReaTransa, string sCodLugTrabReaTransa, string sCodDirecTrabReaTransa, string sOrigFondos,
                                       string sUtilizacionFondos, string sCodigoFondosDestino, string sCodigoFondosProviene, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SOLICITUD_SOCIOS.P_LICITUD";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CUEN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_SALDO_TRANSA", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sSaldoTransa));
            myCMD.Parameters.Add(new OracleParameter("Pd_MOVI_FECHA_IMPRESION", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sMoviFechaTrans).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pv_NOMBRE_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sNomReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_DIRECC_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sDirReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CI_RUC_REALTRANSAC", OracleDbType.Decimal)).Value = sCiRucReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_CIUDAD_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sCiudadReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_TELEF_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sTelfReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_COD_OCUP_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sCodOcupReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_COD_OCUP_PRIN_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sCodDesDetReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_COD_DEST_DET_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sCodOcupaPrinReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_COD_PROF_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sCodProfReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_LUG_TRAB_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sCodLugTrabReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_DIREC_TRAB_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sCodDirecTrabReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_ORIGEN_FONDOS", OracleDbType.NVarchar2, 200)).Value = sOrigFondos;
            myCMD.Parameters.Add(new OracleParameter("Pv_UTLIZACION_FONDOS", OracleDbType.NVarchar2, 200)).Value = sUtilizacionFondos;

            myCMD.Parameters.Add(new OracleParameter("PN_COD_FONDOS_DESTINO", OracleDbType.Decimal)).Value = sCodigoFondosDestino;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_FONDS_PROVE", OracleDbType.Decimal)).Value = sCodigoFondosProviene;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        //23/02/2024
        //*******************TRANSACCIONES.aspx
        public DataSet listaDestinoFondos(string codigoTabla, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_LISTA_DESTINO_FONDOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tabla", OracleDbType.Decimal)).Value = codigoTabla;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //23/02/2024
        //*******************TRANSACCIONES.aspx
        public Boolean guardaControlBilletesAD(string accion, string codigoSocio, string codigoMovimiento, string origenDenominacion, string codigoDestinoFondos, string DestinoFondosDescripcion, 
                                               string codigoEmpresa, string codigoAgencia, string codigoSucursal,string codigoUsuario, string nombreMaquina, 
                                               string sInputCodigo, DataTable dt,out string sOutPutCodigo, out string sPvError, out string sError)
        {
            int aux = 1;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSACCIONES.P_GUARDA_CONTROL_BILLETES_AD";
            myCMD.CommandType = CommandType.StoredProcedure;
            
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_persona_tit", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = codigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("pv_origen_denominacion", OracleDbType.NVarchar2, 500)).Value = origenDenominacion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_destino_fondos", OracleDbType.Decimal)).Value = codigoDestinoFondos;
            myCMD.Parameters.Add(new OracleParameter("pv_destino_fondos_descripcion", OracleDbType.NVarchar2, 200)).Value = DestinoFondosDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;

            OracleParameter paramtersCodigo = myCMD.Parameters.Add("pn_codigo_reg_bill_ad", OracleDbType.Decimal);
            paramtersCodigo.Direction = ParameterDirection.InputOutput;
            paramtersCodigo.Value = sInputCodigo.Length == 0 ? "-1" : sInputCodigo;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sOutPutCodigo = paramtersCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigo.Value.ToString();
            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            if (r && sError.Trim().Length == 0 && sPvError.Trim().Length == 0)
            {
                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_GUARDA_CONTROL_BILL_AD_APO";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_reg_bill_ad", OracleDbType.Decimal)).Value = sOutPutCodigo;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_persona_repres", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_PERSONA_REPRES"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPvError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }
            }
            else
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;

        }

        //23/02/2024
        //*******************TRANSACCIONES.aspx
        public DataSet datosBilletesAD(string codigoMovimiento, string codigoPersona,string codigoRegBillAd, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_DATOS_BILLETES_AD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = codigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_persona", OracleDbType.Decimal)).Value = codigoPersona;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_reg_bill_ad", OracleDbType.Decimal)).Value = codigoRegBillAd;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS_TIT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_ADI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_REP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_SER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //26/02/2024
        //****TRANSACCIONES.aspx
        public DataSet buscaRegistroBilletes(string tipoBusqueda, string fechaInicial, string fechaFinal,string codigoPersona, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_BUSCA_REG_BILL_AD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_persona", OracleDbType.Decimal)).Value = codigoPersona;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        public Boolean insertDetalleCoactivo(DataTable dt, string usrBloqueo, string nroCuenta, out string sPVError, out string sError)
        {
            Boolean r = true;
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {   
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    OracleCommand insertCMD = new OracleCommand();
                    insertCMD.Transaction = myTrans;
                    insertCMD.Connection = cn;


                    // Comando INSERT
                    insertCMD.CommandText = @"
                    insert into coopcrea.capta_cuenta_bloqueada_detalle(SECUENCIAL,
                    usuario_ejecutor, valor_bloqueado, fecha_bloqueo, entidad_solicitante, numero_juicio,
                    numero_oficio, valor_desbloquear, estado_bloqueo, permiso_bloqueo, codigo_bloqueo, cuen_numero_cuenta, valor_ordenado_bloqueo )
                    values((select nvl(count(*),0)+1 from coopcrea.capta_cuenta_bloqueada_detalle), 
                    :usrejecutor, :valor_bloqueado, sysdate, :entSolicitante, :numeroJuicio,
                    :numeroOficio, :valorDesbloquea, :estadoBloqueo, :permisoBloqueo, :codigoBloqueo, :nroCuenta, :valorOrdenadoBloqueo) ";
                    insertCMD.CommandType = CommandType.Text;
                    insertCMD.Parameters.Add(new OracleParameter("usrejecutor", OracleDbType.Decimal)).Value = decimal.Parse(usrBloqueo.ToString());
                    insertCMD.Parameters.Add(new OracleParameter("valor_bloqueado", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["valor"].ToString());
                    //insertCMD.Parameters.Add(new OracleParameter("fechaBloqueo", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy HH24:MI:SS"))); 
                    insertCMD.Parameters.Add(new OracleParameter("entSolicitante", OracleDbType.Varchar2, 200)).Value = dt.Rows[i]["EntidadSolicitante"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("numeroJuicio", OracleDbType.Varchar2, 50)).Value = dt.Rows[i]["NumeroJuicio"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("numeroOficio", OracleDbType.Varchar2, 50)).Value =dt.Rows[i]["NumeroOficio"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("valorDesbloquea", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["valor"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("estadoBloqueo", OracleDbType.Varchar2,3)).Value = "BLO";
                    insertCMD.Parameters.Add(new OracleParameter("permisoBloqueo", OracleDbType.Varchar2,100)).Value = decimal.Parse("16");
                    insertCMD.Parameters.Add(new OracleParameter("codigoBloqueo", OracleDbType.Decimal)).Value = decimal.Parse("11");
                    insertCMD.Parameters.Add(new OracleParameter("nroCuenta", OracleDbType.Decimal)).Value = decimal.Parse(nroCuenta.ToString());
                    insertCMD.Parameters.Add(new OracleParameter("valorOrdenadoBloqueo", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["ValorOrdenante"].ToString());
                    
                    // Ejecutar INSERT
                    insertCMD.ExecuteNonQuery();
                }

                // Commit de la transacción si todo va bien
                myTrans.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Rollback en caso de error
                myTrans.Rollback();
                sError = ex.Message;
                return false;
            }
            finally
            {
                cn.Close();
            }
        }

        public Boolean updateDetalleCoactivo(DataTable dt, string usrBloqueo, string nroCuenta, out string sPVError, out string sError)
        {
            Boolean r = true;
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    OracleCommand insertCMD = new OracleCommand();
                    insertCMD.Transaction = myTrans;
                    insertCMD.Connection = cn;


                    // Comando INSERT
                    insertCMD.CommandText = @"
                    update coopcrea.capta_cuenta_bloqueada_detalle set USUARIO_MODIFICA=:usrejecutor, FECHA_MODIFICA = :fechaBloqueo, ESTADO_BLOQUEO=:estadoBloqueo,  
                    OBSERVACION_DESBLOQUEO=:observacion where secuencial =:secuencial ";
                    insertCMD.CommandType = CommandType.Text;
                    insertCMD.Parameters.Add(new OracleParameter("usrejecutor", OracleDbType.Decimal)).Value = decimal.Parse(usrBloqueo.ToString());
                    //insertCMD.Parameters.Add(new OracleParameter("valor_bloqueado", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["valor"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("fechaBloqueo", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(DateTime.Now)));
                    /*insertCMD.Parameters.Add(new OracleParameter("entSolicitante", OracleDbType.Varchar2, 200)).Value = dt.Rows[i]["EntidadSolicitante"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("numeroJuicio", OracleDbType.Varchar2, 50)).Value = dt.Rows[i]["NumeroJuicio"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("numeroOficio", OracleDbType.Varchar2, 50)).Value = dt.Rows[i]["NumeroOficio"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("valorDesbloquea", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["valor"].ToString());*/
                    insertCMD.Parameters.Add(new OracleParameter("estadoBloqueo", OracleDbType.Varchar2, 3)).Value = "LEV";
                    insertCMD.Parameters.Add(new OracleParameter("observacion", OracleDbType.Varchar2, 1000)).Value = dt.Rows[i]["observacion"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("secuencial", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["secuencial"].ToString());
                    

                    // Ejecutar INSERT
                    insertCMD.ExecuteNonQuery();
                }

                // Commit de la transacción si todo va bien
                myTrans.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Rollback en caso de error
                myTrans.Rollback();
                sError = ex.Message;
                return false;
            }
            finally
            {
                cn.Close();
            }
        }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }
    }
}


