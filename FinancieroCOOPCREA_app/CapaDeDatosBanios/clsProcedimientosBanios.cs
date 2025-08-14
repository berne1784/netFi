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

namespace CapaDeDatosBanios
{
    //--Autor: Walter Acevedo
    //--Fecha: 15/12/2020 
    public class clsProcedimientosBanios : clsConectar
    {
        public clsProcedimientosBanios(objGeneral obj)
            : base(obj)
        { }

        //--AguaPotableBanios.aspx
        //--15/12/2020
        public DataSet CargarCredenciales(string sAmbiente, string sPlataforma, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_BANIOS.P_OBTENER_CREDENCIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--AguaPotableBanios.aspx
        //--18/12/2020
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

        //--AguaPotableBanios.aspx
        //--15/12/2020
        public DataSet SecuenciaConsulta(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_BANIOS.P_SEQ_INFO_CONSULTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--AguaPotableBanios.aspx
        //--15/12/2020
        public Boolean GuardarConsultaRecaudacion(string sSecuencialConsulta, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,
                                                  string sCodigoUsuario, string sCodigoMaquina, DataTable dt, out string sPVError, out string sError)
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
                    myCMD.CommandText = "PK_RECAUDACION_BANIOS.P_GRABAR_DATOS_CONSULTA";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuencialConsulta;
                    myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = dt.Rows[i]["Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_codprovcli", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Referencia"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_nombre", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Rubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_direccion_comercial", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_trans", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Concepto"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_saldo1", OracleDbType.Decimal)).Value = dt.Rows[i]["ValorTotal"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_codcentro", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Emision"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_email", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Exoneracion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
                    myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;
                    myCMD.Parameters.Add(new OracleParameter("pv_telefono_comercial", OracleDbType.NVarchar2)).Value = dt.Rows[i]["NombreServicio"].ToString();

                    OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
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

                sPVError = "Exception : " + ex.Message + sPVError + sError + " linea: " + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--AguaPotableBanios.aspx
        //--16/12/2020
        public DataSet DatosConsulta(string sSecuencialConsulta, string sNumeroId, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_BANIOS.P_DATOS_CONSULTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuencialConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_mcli_numero_id", OracleDbType.NVarchar2)).Value = sNumeroId;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INFO_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***23/11/2020
        //****EMOV/EMOV_Recaudacion.aspx
        public Boolean GuardarPagoBanios(string sAccion, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal, string sCodigoAgencia,
                                      string sCodigoProductoTN, string sCodigoTransaccionTN, string sCodigoConceptoTN, string sCuentaBancos, string sNumeroCuenta,
                                      string sIdentificacion, string sNumeroComprobante, string sValorEfectivo, string sValorCheque, string sObservaciones, string sNombreMaquina,
                                      string sCodigoUsuario, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa, DataTable dtDinero, DataTable dtSeries,
                                      string sValorTransaCodDesglose, out string sDevFechaTN, out string sDevConcepTN, out string sDevNumeTransaccionTN,

                                      //----TRANSACCION COMISION--
                                      string sCodigoOTTransaccionesOT, string sCodigoConceptoOT, string sCuentaBancosOT, string sNumeroComprobanteOT, string sValorEfectivoOT,
                                      string sValorChequeOT, string sObservacionesOT, string sCodigoSucursalDestinoOT, string sCodTransaOTElimina,
                                      DataTable dtDineroOT, out string sDevFechaOT, out string sDevNumeTransaccionOT,

                                      //----DATOS WEB SERVICES PAGO
                                      string sUrl, string sToken, string sParametrosJSON, out string sOutStatus, out string sResponseJSON, out string sMensajeError,

                                      //----DATOS TRANSACCIONES
                                      string sSecuenciaPago, string sSecuenciaConsulta, string sCodCentro, string sTipoIdentificacion, string sIDBeneficiario,
                                      string sEsSocio, string sCodigoSocio, string sNombresBeneficiario, string sDireccion, string sEmail, string sTelefono, string sTotalRubros,
                                      string sComision, string sTotalPagar, string sPlataforma, DataTable dsRubros,

                                      out string sPVError, out string sError)
        {
            Boolean r = false;
            Decimal sDecimal;
            sDevFechaTN = "";
            sDevConcepTN = "";
            sDevNumeTransaccionTN = "";
            sDevFechaOT = "";
            sDevNumeTransaccionOT = "";
            string sCuentaContable = "";
            sOutStatus = "";
            sResponseJSON = "";

            sMensajeError = "";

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
                if (r && sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
                {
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

                    //*****************************************************************************
                    //***************GUARDAR TRANSACCIONES OT PARA LA COMISION*******************
                    //--Se comenta para no realizar el cobro de la comision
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
                    }
                    //**************************FIN INGRESO TRANSACCIONES OT*****************************
                    //***************************************************************************************


                    //************GUARDAR DATOS TRANSACCIONES******
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_RECAUDACION_BANIOS.P_GRABAR_TRANSA_RECAUDACION";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
                    myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuenciaConsulta;
                    myCMD.Parameters.Add(new OracleParameter("pv_codcentro", OracleDbType.NVarchar2)).Value = sCodCentro;
                    myCMD.Parameters.Add(new OracleParameter("pv_tipo_id_beneficiario", OracleDbType.NVarchar2)).Value = sTipoIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("pv_id_beneficiario", OracleDbType.NVarchar2)).Value = sIDBeneficiario;
                    myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2)).Value = sEsSocio;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("pv_nombre_beneficiario", OracleDbType.NVarchar2)).Value = sNombresBeneficiario;
                    myCMD.Parameters.Add(new OracleParameter("pv_direccion_beneficiario", OracleDbType.NVarchar2)).Value = sDireccion;
                    myCMD.Parameters.Add(new OracleParameter("pv_e_mail", OracleDbType.NVarchar2)).Value = sEmail;
                    myCMD.Parameters.Add(new OracleParameter("pv_telefono", OracleDbType.NVarchar2)).Value = sTelefono;
                    myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = Decimal.TryParse(sTotalRubros, out sDecimal) ? sDecimal : 0; ;
                    myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = Decimal.TryParse(sComision, out sDecimal) ? sDecimal : 0; ;
                    myCMD.Parameters.Add(new OracleParameter("pn_total_pagado", OracleDbType.Decimal)).Value = Decimal.TryParse(sTotalPagar, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sDevNumeTransaccionOT.Trim().Length == 0 ? "0" : sDevNumeTransaccionOT;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                    myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_nc", OracleDbType.Decimal)).Value = "-1";

                    OracleParameter paramterErrorTransa = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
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

                    //****GUARDAR RUBROS***
                    if (dsRubros != null)
                    {
                        int aux = 1;
                        for (int i = 0; i < dsRubros.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_RECAUDACION_BANIOS.P_GRABAR_TRANSA_DETALLE";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_secuencia_pago"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_codigo_contrato", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_codigo_contrato"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_id"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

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

                            aux++;
                        }
                    }
                    //****FIN GUARDAR RUBROS
                    /*sOutStatus = "CREATED";
                    myTrans.Commit();
                    cn.Close();
                    return r;*/
                    //*****CONSUMO DEL WEB SERVICES
                    (new clsWSBANIOS()).sPago(sUrl, sToken, sParametrosJSON, out sOutStatus, out sResponseJSON, out sMensajeError);
                    if (sOutStatus == "CREATED")
                    {
                        if (sMensajeError.Length == 0)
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
                else
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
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

                sPVError = "Exception CAPA : " + ex.Message + " linea: " + sError + sPVError + " s1 " + sSecuenciaPago + " cs " + sCodigoSocio + " tn " + sDevNumeTransaccionTN + " ot " + sDevNumeTransaccionOT + " sc " + sSecuenciaConsulta + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }


        //--AguaPotableBanios.aspx
        //--18/12/2020
        public DataSet DatosTrasancciones(string sSecuencialPago, string sTIpoBusqueda, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_BANIOS.P_CONSULTA_TRANSACCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuencialPago;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTIpoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("C_DATOS_CAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--AguaPotableBanios.aspx
        //--18/12/2020
        public DataSet DatosBeneficiario(string sIDBeneficiario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_BANIOS.P_DATOS_BENEFICIARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_mcli_numero_id", OracleDbType.NVarchar2)).Value = sIDBeneficiario;

            myCMD.Parameters.Add("C_INFO_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--AguaPotableBanios.aspx
        //--23/12/2020
        public Boolean GuardarTramasPagos(string sSecuenciaConsulta, string sSecuenciaPago, string sCodCentro, string sJson, string sCodigoEmpresa, string sCodigoSucursal,
                                          string sCodigoAgencia, string sCodigoUsuario, string sNombreMaquina, string sTipoTrama, string sCodigo,
                                          string sTipoMensaje, string sPlataforma, string sCodigoSocio, string sEstado,
                                          string sIdentificacion, string sCuenta, string sTotalRubros, string sComision, string sTotalPagar, string sInputCodigoResponse, out string sCodigoResponse, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_BANIOS.P_GRABAR_AUDI_TRAMAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_consulta", OracleDbType.Decimal)).Value = sSecuenciaConsulta;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pago", OracleDbType.Decimal)).Value = sSecuenciaPago;
            myCMD.Parameters.Add(new OracleParameter("pv_codcentro", OracleDbType.NVarchar2)).Value = sCodCentro;
            myCMD.Parameters.Add(new OracleParameter("pc_json", OracleDbType.Clob)).Value = sJson;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2, 20)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo", OracleDbType.NVarchar2, 20)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_mensaje", OracleDbType.NVarchar2, 1000)).Value = sTipoMensaje;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_estado", OracleDbType.Decimal)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("pn_cuenta", OracleDbType.Decimal)).Value = sCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = sTotalRubros;
            myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sComision;
            myCMD.Parameters.Add(new OracleParameter("pn_total_pagar", OracleDbType.Decimal)).Value = sTotalPagar;

            OracleParameter paramterCodigoResponse = myCMD.Parameters.Add("pn_codigo_response", OracleDbType.Decimal);
            paramterCodigoResponse.Direction = ParameterDirection.InputOutput;
            paramterCodigoResponse.Value = sInputCodigoResponse;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoResponse = paramterCodigoResponse.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoResponse.Value.ToString();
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
    }
}
