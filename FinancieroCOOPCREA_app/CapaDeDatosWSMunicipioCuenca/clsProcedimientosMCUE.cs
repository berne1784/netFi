using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;
using System.Security.AccessControl;
using System.Web.Script.Serialization;
using System.Diagnostics.SymbolStore;

namespace CapaDeDatosWSMunicipioCuenca
{
    public class clsProcedimientosMCUE : clsConectar
    {
        public clsProcedimientosMCUE(objGeneral obj)
            : base(obj)
        { }

        //**31/08/2020
        //*******************MunicipioCuenca/MCpagosRubrosImpuestos.aspx
        public DataSet Credenciales(string sCodigoIP, string sAmbiente,string sPlataforma, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_INFO_CREDENCIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
            myCMD.Parameters.Add(new OracleParameter("pn_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**24/08/2020
        //*******************MunicipioCuenca/MCpagosRubrosImpuestos.aspx
        public DataSet SecuenciaConsulta(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_SEQ_INFO_CONSULTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
                 
            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**16/09/2020
        //*******************MunicipioCuenca/MCpagosRubrosImpuestos.aspx
        public DataSet DatosIVA(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_DATOS_IVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**24/08/2020
        //*******************MunicipioCuenca/MCpagosRubrosImpuestos.aspx
        public Boolean GuardarInformacionConsulta(string sIdConsulta, string sIDClaveCatastral, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sNobreMaquina, DataTable dt, out string sPVError, out string sError)
        {
            int aux = 1;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_MUNICIPO_CUENCA.P_GRABAR_INFO_CONSULTA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_id_consulta", OracleDbType.Decimal)).Value = sIdConsulta;
                myCMD.Parameters.Add(new OracleParameter("pv_id_contribuyente", OracleDbType.NVarchar2)).Value = dt.Rows[i]["indentificacion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_abonos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["abonos"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_anio", OracleDbType.Decimal)).Value = dt.Rows[i]["anio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_clavecatastral", OracleDbType.NVarchar2)).Value = dt.Rows[i]["clavecatastral"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_codgrupo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["codgrupo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_codigorubro", OracleDbType.NVarchar2)).Value = dt.Rows[i]["codigorubro"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_descuento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["descuento"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["direccion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_exoneracion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["exoneracion"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pv_fechaemision", OracleDbType.NVarchar2)).Value = dt.Rows[i]["fechaemision"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_intereses", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["intereses"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pv_nombre", OracleDbType.NVarchar2)).Value = dt.Rows[i]["nombre"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_nombrerubro", OracleDbType.NVarchar2)).Value = dt.Rows[i]["nombrerubro"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_porcentajeexoneracion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["porcentajeexoneracion"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_recargo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["recargo"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pv_titulo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["titulo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_totalapagar", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["totalapagar"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_valoremision", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["valoremision"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNobreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                myCMD.Parameters.Add(new OracleParameter("pv_id_clave_catastral", OracleDbType.NVarchar2)).Value = sIDClaveCatastral;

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

                aux++;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**25/08/2020
        //*******************MunicipioCuenca/MCpagosRubrosImpuestos.aspx
        public DataSet DatosRubros(string sTipoBusqueda, string sIDConsulta, string sCodigoRubro, string sClaveCatastral,string sNumeroIDContri, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_DATOS_RUBROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_id_consulta", OracleDbType.Decimal)).Value = sIDConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_codigorubro", OracleDbType.NVarchar2)).Value = sCodigoRubro;
            myCMD.Parameters.Add(new OracleParameter("pv_clavecatastral", OracleDbType.NVarchar2)).Value = sClaveCatastral;
            myCMD.Parameters.Add(new OracleParameter("pv_mcli_numero_id", OracleDbType.NVarchar2)).Value = sNumeroIDContri;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**24/08/2020
        //*******************MunicipioCuenca/MCpagosRubrosImpuestos.aspx
        public DataSet SecuenciaPago(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_SEQ_PAGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***02/09/2018
        //****MunicipioCuenca/MCpagosRubrosImpuestos.aspx
        public Boolean GuardarTramasPagos(string sJsonPago, string sCodigoSocio, string sIdContribuyente,string sNombreContribuyente, string sTotalRubros, string sCodigoEmpresa,
                                          string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sNombreMaquina, string sTipoTrama,
                                          string sSecuenciaPago,string sAutorizacion, string sCodigoError,string sMensajeError, string sDescripcionError, 
                                          string sSecuencia, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_GRABAR_TRAMAS_PAGO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_json_pago", OracleDbType.Clob)).Value = sJsonPago;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_id_contibuyente", OracleDbType.NVarchar2, 20)).Value = sIdContribuyente;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_contribuyente", OracleDbType.NVarchar2, 200)).Value = sNombreContribuyente;
            myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = sTotalRubros;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_trama", OracleDbType.NVarchar2, 5)).Value = sTipoTrama;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_pago", OracleDbType.NVarchar2)).Value = sSecuenciaPago;
            myCMD.Parameters.Add(new OracleParameter("pv_autorizacion", OracleDbType.NVarchar2)).Value = sAutorizacion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo", OracleDbType.NVarchar2)).Value = sCodigoError;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2, 200)).Value = sMensajeError;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 500)).Value = sDescripcionError;
            myCMD.Parameters.Add(new OracleParameter("pv_secuencia", OracleDbType.NVarchar2)).Value = sSecuencia;
            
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

        //***02/09/2018
        //****MunicipioCuenca/MCpagosRubrosImpuestos.aspx
        public Boolean GuardarPagoGAD(string sAccion, string sCodigoEmpresa,string sCodigoMoneda,string sCodigoTipoCliente, string sCodigoSucursal,string sCodigoAgencia,
                                      string sCodigoProductoTN,string sCodigoTransaccionTN,string sCodigoConceptoTN,string sCuentaBancos,string sNumeroCuenta,
                                      string sIdentificacion,string sNumeroComprobante,string sValorEfectivo,string sValorCheque,string sObservaciones,string sNombreMaquina,
                                      string sCodigoUsuario, string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa, DataTable dtDinero, DataTable dtSeries,
                                      string sValorTransaCodDesglose, out string sDevFechaTN, out string sDevConcepTN, out string sDevNumeTransaccionTN,

                                      //----TRANSACCION COMISION--
                                      string sCodigoOTTransaccionesOT, string sCodigoConceptoOT, string sCuentaBancosOT, string sNumeroComprobanteOT,string sValorEfectivoOT,
                                      string sValorChequeOT, string sObservacionesOT, string sCodigoSucursalDestinoOT, string sCodTransaOTElimina,
                                      DataTable dtDineroOT, out string sDevFechaOT, out string sDevNumeTransaccionOT,

                                      //----DATOS WEB SERVICES PAGO
                                      string sUrl, string sParametrosJSON, out string sAutorizacion, out string sCodigoError,
                                      out string sMensajeError, out string sDescripcionError,

                                      //----DATOS TRANSACCIONES
                                      string sTipoID, string sIDContribuyente, string sNombreContribuyente,string sEsSocio,
                                      string sCodigoSocio,string sPorcentajeIVA, string sTotalRubros, string sTotalPagar, string sPlataforma,
                                      string sTelefonoContribuyente, string sEmailContribuyente, DataTable dsRubros,string sObservacionesAnula,
                                      string sSecuencia,string sCodigoIP,

                                      //----DATOS ANULACION
                                      string sCodigoUsuarioTransaccion, string sCodigoSucursalTransaccion, string sCodigoAgenciaTransaccion,
                                      out string sPVError, out string sError)
        {
            Boolean r = false;
            Decimal sDecimal;
            sDevFechaOT = "";
            sDevNumeTransaccionOT = "";
            string sCuentaContable = "";

            sAutorizacion = ""; sCodigoError = ""; sMensajeError = ""; sDescripcionError = "";
            string sCodigoUsuarioTRX, sCodigoSucursalTRX, sCodigoAgenciaTRX;
            sPVError = "";
            sError = "";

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
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuarioTRX;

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
                myCMD.CommandText = "PK_MUNICIPO_CUENCA.P_GRABAR_TRANSA_RECAUDACION";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_acccion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia_pago", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_id", OracleDbType.NVarchar2)).Value = sTipoID;
                myCMD.Parameters.Add(new OracleParameter("pv_id_contribuyente", OracleDbType.NVarchar2)).Value = sIDContribuyente;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_contribuyente", OracleDbType.NVarchar2)).Value = sNombreContribuyente;
                myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2)).Value = sEsSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_porcentaje_iva", OracleDbType.Decimal)).Value = sPorcentajeIVA;
                myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = Decimal.TryParse(sTotalRubros, out sDecimal) ? sDecimal : 0;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivoOT, out sDecimal) ? sDecimal : 0;
                myCMD.Parameters.Add(new OracleParameter("pn_total_pagar", OracleDbType.Decimal)).Value = Decimal.TryParse(sTotalPagar, out sDecimal) ? sDecimal : 0;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = Decimal.TryParse(sDevNumeTransaccionOT, out sDecimal) ? sDecimal : 0;
                myCMD.Parameters.Add(new OracleParameter("pv_autorizacion", OracleDbType.NVarchar2)).Value = "";
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2, 200)).Value = sPlataforma;
                myCMD.Parameters.Add(new OracleParameter("pv_telefono", OracleDbType.NVarchar2)).Value = sTelefonoContribuyente;
                myCMD.Parameters.Add(new OracleParameter("pv_e_mail", OracleDbType.NVarchar2)).Value = sEmailContribuyente;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones_anula", OracleDbType.NVarchar2,1000)).Value = sObservacionesAnula;
                myCMD.Parameters.Add(new OracleParameter("pv_secuencia", OracleDbType.NVarchar2)).Value = sSecuencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;
                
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
                    for (int i = 0; i < dsRubros.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_MUNICIPO_CUENCA.P_GRABAR_RUBROS_PAGADOS";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("pn_id_consulta", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_id_consulta"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_id_contribuyente", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_id_contribuyente"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_num_registro"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_anio", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_anio"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_clavecatastral", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_clavecatastral"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_titulo", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_titulo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigorubro", OracleDbType.NVarchar2)).Value = dsRubros.Rows[i]["pv_codigorubro"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_secuencia_pago", OracleDbType.NVarchar2, 200)).Value = sNumeroComprobante;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;
                        myCMD.Parameters.Add(new OracleParameter("pn_total_rubros", OracleDbType.Decimal)).Value = dsRubros.Rows[i]["pn_total_rubros"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = sValorEfectivoOT;


                        paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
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
                //****FIN GUARDAR RUBROS

                //*****CONSUMO DEL WEB SERVICES DEL MUNICIPIO
                (new clsConsumoWS()).PagoReversoWS(sUrl, sParametrosJSON, out sAutorizacion, out sCodigoError, out sMensajeError, out sDescripcionError);
                if (sMensajeError.Trim().Length != 0  || sDescripcionError.Trim().Length != 0)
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
                //*****
            }
            else
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //**17/09/2020
        //*******************MunicipioCuenca/MCpagosRubrosImpuestos.aspx
        public DataSet LisTransacciones(string sCodigoEmpresa, string sCodigoUsuario,string sCodigoIP, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_CONSULTA_PAGOS_REGISTRADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;

            myCMD.Parameters.Add("C_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TOTAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**23/09/2020
        //*******************MunicipioCuenca/MCpagosRubrosImpuestos.aspx
        public DataSet DatosImpresion(string sSecuenciaPago, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_CONSULTA_PAGOS_IMPRESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_pago", OracleDbType.NVarchar2)).Value = sSecuenciaPago;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //29/12/2020
        //****MunicipioCuenca/MCPagosRubrosImpuestos.aspx
        public Boolean GeneraTransacciones(string sCodEmpresa, string sCodSucursal, string sValTransa,
                                           string sHost, string sCodUsuario, string sCodigoIP, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_GENERA_TRANSA_MCUE", cn);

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


        public Boolean GenerarCierre(string sAccion, string sCodigoUsuario, string sCodigoEmpresa,
                                     string sCodigoSucursal, string sCodigoAgencia, string sCodigoMaquina, 
                                     string sTotalRecaudacion, string sCodigoIP, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_CIERRE_RECAUDACION", cn);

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


        //**05/07/2021
        //*******************EMOV/RevRecaudaciones.aspx
        public DataSet _listaTransacciones(string sCodigoRol,string sCodigoUsuario,string sCodigoEmpresa,string sCodigoSucursal, string sTipoBusqueda, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MUNICIPO_CUENCA.P_LISTA_TRANSA_USUARIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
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
