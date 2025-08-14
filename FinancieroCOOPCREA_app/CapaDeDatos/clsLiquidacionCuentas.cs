using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;

namespace CapaDeDatos
{
    public class clsLiquidacionCuentas : clsConectar
    {
        public clsLiquidacionCuentas(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarP_OBTIENE_CUENTAS(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSocio,
                                                out string sNombre, out string sId, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_LIQUIDACION_CUENTAS.P_OBTIENE_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_NombresSocio", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Identificacion", OracleDbType.NVarchar2, 100);
            paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS_DISP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS_NO_LIQUIDA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dd = DevolverDataSet(myCMD, out sError);
            sNombre = Convert.ToString(paramter1.Value);
            sId = Convert.ToString(paramter2.Value);
            return dd;
        }

        public string CargarP_VALIDACIONES_GENERALES(string sCodigoEmpresa, string sCodigoSocio, string sNumeroCuenta, string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_LIQUIDACION_CUENTAS.P_VALIDACIONES_GENERALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_codigoerror", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dd = DevolverDataSet(myCMD, out sError);

            return Convert.ToString(paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString());
        }

        public DataSet CargarP_LISTA_LIQUIDACION(string sCodigoEmpresa, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_LIQUIDACION_CUENTAS.P_LISTA_LIQUIDACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add("C_LISTA_LIQUIDACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_BUSCA_LIQUIDACION(string sCodigoEmpresa, string sCodigoLiquidacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_LIQUIDACION_CUENTAS.P_BUSCA_LIQUIDACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Liquidacion", OracleDbType.Decimal)).Value = sCodigoLiquidacion;
            myCMD.Parameters.Add("C_BUSCA_LIQUIDACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CUENTA_LIQ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarLiquidacion(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda, string sCodigoSocio,
                                        string sMotivoDevolucion, string sTotalCuentas, string sTotalDeduccion, string sTotalEfectivo, string sTotalLiquidacion,
                                        string sObservacion, DataTable dtCuentasLiquidadas, DataTable dtDinero, string sCodigoTipoCliente, string sCodigoActividadFinaciera,
                                        string sCodigoProducto, string sCodigoUsuario, string sHost, out string sLicitudOUT, out string sNumeroLicitudOUT,
                                        out string sCuentaOUT, out string sCodProductoOUT, out string sValorOUT,
                                        out string sDevCodigoLiquidacion, string sMotivoLiquidacion, string sLiquidaCuentas,
                                        out string sPVError, out string sError)
        {
            string sTieneLicitud = "N";
            sLicitudOUT = "";
            sNumeroLicitudOUT = "";

            sCuentaOUT = "";
            sCodProductoOUT = "";
            sValorOUT = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_GRABAR_CABECERA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Motivo_Deduccion", OracleDbType.NVarchar2, 200)).Value = sMotivoDevolucion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Total_Cuentas", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sTotalCuentas));
            myCMD.Parameters.Add(new OracleParameter("Pn_Total_Deduccion", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sTotalDeduccion));
            myCMD.Parameters.Add(new OracleParameter("Pn_Total_Efectivo", OracleDbType.NVarchar2)).Value = new OracleDecimal(Convert.ToDecimal(sTotalEfectivo));
            myCMD.Parameters.Add(new OracleParameter("Pn_Total_Liquidacion", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sTotalLiquidacion));
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = sObservacion;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Codigo_Liquidacion", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("Pv_Motivo_salida", OracleDbType.NVarchar2, 200)).Value = sMotivoLiquidacion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sDevCodigoLiquidacion = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            //sPVError = Convert.ToString(paramter2.Value);
            if (r && sPVError.Trim().Length == 0)
            {
                string sNumTrx = "";
                if (dtCuentasLiquidadas != null)
                {
                    #region CIERRE CUENTAS
                    for (int i = 0; i < dtCuentasLiquidadas.Rows.Count; i++)
                    {
                        if (dtCuentasLiquidadas.Rows[i]["Estado"].ToString() == "3")
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "P_CAMBIA_ESTADO_CTA";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Act_Financiera", OracleDbType.Decimal)).Value = sCodigoActividadFinaciera;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = dtCuentasLiquidadas.Rows[i]["CodProducto"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = dtCuentasLiquidadas.Rows[i]["NumCuenta"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_estado_ant", OracleDbType.Decimal)).Value = 3;
                            myCMD.Parameters.Add(new OracleParameter("Pn_estado_cambia", OracleDbType.Decimal)).Value = 1;
                            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sHost;

                            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                            paramterError.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                    #endregion

                    string sEstado_Deb_Ded = "";
                    for (int i = 0; i < dtCuentasLiquidadas.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_GRABAR_DETALLE";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Act_financiera", OracleDbType.Decimal)).Value = sCodigoActividadFinaciera;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = dtCuentasLiquidadas.Rows[i]["CodProducto"].ToString(); //sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_cuenta", OracleDbType.Decimal)).Value = dtCuentasLiquidadas.Rows[i]["NumCuenta"].ToString();
                        //myCMD.Parameters.Add(new OracleParameter("Pv_Motivo_Deduccion", OracleDbType.NVarchar2, 200)).Value = sMotivoDevolucion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_saldo_Total", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dtCuentasLiquidadas.Rows[i]["SaldoTotalCuenta"].ToString()));
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_saldo_Disp", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dtCuentasLiquidadas.Rows[i]["SaldoDispoCuenta"].ToString()));
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Provision", OracleDbType.Decimal)).Value = dtCuentasLiquidadas.Rows[i]["ProvisionCuenta"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Cuen_Nombre", OracleDbType.NVarchar2, 200)).Value = dtCuentasLiquidadas.Rows[i]["NombreCuenta"].ToString();
                        //myCMD.Parameters.Add(new OracleParameter("Pn_Total_Cuentas", OracleDbType.Decimal)).Value = sTotalCuentas;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Total_Deduccion", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sTotalDeduccion));
                        //myCMD.Parameters.Add(new OracleParameter("Pn_Total_Efectivo", OracleDbType.Decimal)).Value = sTotalEfectivo;
                        //myCMD.Parameters.Add(new OracleParameter("Pn_Total_Liquidacion", OracleDbType.Decimal)).Value = sTotalLiquidacion;
                        myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = sObservacion;
                        myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sHost;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Liquidacion", OracleDbType.Decimal)).Value = sDevCodigoLiquidacion;

                        OracleParameter paramter0 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
                        paramter0.Direction = ParameterDirection.Output;

                        OracleParameter paramterLicitud = myCMD.Parameters.Add("PV_LICITUD", OracleDbType.NVarchar2, 200);
                        paramterLicitud.Direction = ParameterDirection.Output;

                        OracleParameter paramter00 = myCMD.Parameters.Add("Pv_Estado_Deb_Ded", OracleDbType.NVarchar2, 200);
                        paramter00.Direction = ParameterDirection.InputOutput;
                        paramter00.Value = sEstado_Deb_Ded;
                        paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        sNumTrx = Convert.ToString(paramter0.Value);
                        sEstado_Deb_Ded = paramter0.Value.ToString();
                        //sPVError = Convert.ToString(paramter1.Value);

                        sLicitudOUT = paramterLicitud.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterLicitud.Value.ToString();
                        sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                        sTieneLicitud = sLicitudOUT.ToString().Substring(0, 1);

                        if (sTieneLicitud == "S")
                        {
                            if (sNumeroLicitudOUT.Length == 0)
                            {
                                sCodProductoOUT = dtCuentasLiquidadas.Rows[i]["CodProducto"].ToString();
                                sCuentaOUT = dtCuentasLiquidadas.Rows[i]["NumCuenta"].ToString();
                                sValorOUT = dtCuentasLiquidadas.Rows[i]["SaldoTotalCuenta"].ToString();
                                sNumeroLicitudOUT = sLicitudOUT.ToString().Substring(1, sLicitudOUT.Length - 1);
                                sLicitudOUT = sTieneLicitud;
                            }
                        }
                    }
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_ACT_ESTADO_SOCIO";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pv_liquida_cuenta", OracleDbType.NVarchar2, 100)).Value = sLiquidaCuentas;

                paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }


                //if (dtDinero != null)
                //    for (int i = 0; i < dtDinero.Rows.Count; i++)
                //    {
                //        myCMD = new OracleCommand();
                //        myCMD.Transaction = myTrans;
                //        myCMD.Connection = cn;
                //        myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECT_OT";
                //        myCMD.CommandType = CommandType.StoredProcedure;
                //        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                //        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                //        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                //        myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                //        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                //        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                //        paramter2.Direction = ParameterDirection.Output;
                //        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                //        sPVError = Convert.ToString(paramter2.Value);
                //        if (!r || sPVError.Trim().Length != 0)
                //        {
                //            myTrans.Rollback();
                //            cn.Close();
                //            return r;
                //        }
                //    }
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }


        //19/04/2016
        //*******************Raiz..LiquidacionCuentas.aspx
        public DataSet ListarMotivoSalida(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_LIQUIDACION_CUENTAS.P_MOTIVOS_SALIDA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        public Boolean p_GrabarSolicitudLiqCtas(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda, string sIdentificacion,
                                                string sCodigoSocio, string sEstado, string sMotivoSalida, string sOtroMotivoSalida, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_GRABAR_SOLI_LIQ_CUENTA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_id", OracleDbType.Decimal)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Estado", OracleDbType.NVarchar2, 8)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("Pv_Motivo_salida", OracleDbType.NVarchar2, 150)).Value = sMotivoSalida;
            myCMD.Parameters.Add(new OracleParameter("Pv_Otro_Motivo_salida", OracleDbType.NVarchar2, 150)).Value = sOtroMotivoSalida;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public DataSet ListarSolicitudesPendientes(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_LIQUIDACION_CUENTAS.P_SOLICITUDES_LIQ_CTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        public Boolean p_ActualizaSolicitudLiqCtas(DataTable dt, string sCodigoUsuario, out string sPVError, out string sError)
        {
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_ACT_SOLICITUD_LIQ_CTAS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SOLICITUD", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SOL_LIQUIDACION"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SOCIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_observacion", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["OBSERVACION"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Estado", OracleDbType.NVarchar2, 10)).Value = dt.Rows[i]["ESTADO"].ToString();

                OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r && sPVError.Trim().Length != 0)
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

        //--16/05/2024
        //--LIQUIDACIONDECUENTAS.aspx
        public DataSet verificaUsuarioWeb(string codigoSocio, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_LIQUIDACION_CUENTAS.P_VERIFICA_USUARIO_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;



            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }
    }
}
