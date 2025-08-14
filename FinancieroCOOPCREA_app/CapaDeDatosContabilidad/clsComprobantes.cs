using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDeDatosContabilidad
{
    public class clsComprobantes : clsConectar
    {
        public clsComprobantes(objGeneral obj)
            : base(obj)
        { }

        public clsComprobantes(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public Boolean GrabarDatos(string sCodigoTipoDoc, string sCodigoMoneda, string sNumeroCom, string sConceptoCab, string sFuente,
                                    string sCodigoContabiliza, string sCodigoRevisado, string sBeneficiario, string sFacturado,
                                    string sCodigoBanco, string sCheque, string sNumeroCuenta, string sCliProv, string sNorTran,
                                    string sFecha, string sEstado, string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal,
                                    string sCodigoAgencia, string sTipo, string sCodigoUsuario, DataTable dt, DataTable dtDetComprobOfi,
                                    DataSet ds, string sIdentificador, string sOpcion, string sCodigoTipoDocuSucDis, string sNumeroFactura, string sCodigoProveedor,

                                    string sNumCajaChica, string sDescripcionCaja, string sValorAcredita, string sCodigoCaja, string sCodigoSucursalCC,
                                    string sCodigoAgenciaCC, string gastoNoDeducible, string nombreMaquina,

                                    out string sNum, out string sMensaje, out string snRet,
                                    out string sPV_Error, out string sError)
        {
            string sPirmeraVez = "S";
            sPV_Error = "";
            sNum = "";
            sMensaje = "";
            snRet = "";
            sError = "";
            int aux = 0;
            string sCodigoTipoDocuSucursal = "";
            cn.Open();
            Boolean r = false;
            OracleTransaction myTrans;
            OracleCommand comando = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comando.Transaction = myTrans;
            comando.Connection = cn;

            if (dtDetComprobOfi != null)
            {
                if (dtDetComprobOfi.Rows.Count != 0 && sNumeroCom == "NEW")
                {
                    for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                    {
                        //*****PARA CONTABILIZAR CON UN TIPO DE COMPROBANTE EN LA SUCURSAL EN LA QUE INGRESA DIFERENTE AL DE LAS SUCURSALES DE DISTRIBUCION. 
                        if (ds.Tables[0].Rows[j]["CODIGO_SUCURSAL"].ToString() == sCodigoSucursal)
                            sCodigoTipoDocuSucursal = sCodigoTipoDoc;
                        else
                            sCodigoTipoDocuSucursal = sCodigoTipoDocuSucDis;


                        comando = new OracleCommand();
                        comando.Transaction = myTrans;
                        comando.Connection = cn;
                        comando.CommandText = "PK_CONTABILIDAD.ingmodelicomprobantes";
                        comando.CommandType = CommandType.StoredProcedure;
                        
                        comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        comando.Parameters.Add(new OracleParameter("codigotipodoc", OracleDbType.Decimal)).Value = sCodigoTipoDocuSucursal;
                        comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        OracleParameter paramter = comando.Parameters.Add("numerocom", OracleDbType.NVarchar2, 200);
                        paramter.Value = ds.Tables[0].Rows[j]["COM_NUMERO"].ToString();// sNumeroCom;
                        paramter.Direction = ParameterDirection.InputOutput;
                        comando.Parameters.Add(new OracleParameter("conceptocom", OracleDbType.NVarchar2)).Value = sConceptoCab.Length == 0 ? " " : sConceptoCab;
                        comando.Parameters.Add(new OracleParameter("funetecom", OracleDbType.NVarchar2)).Value = sFuente.Length == 0 ? " " : sFuente;
                        comando.Parameters.Add(new OracleParameter("contabilizadocom", OracleDbType.Decimal)).Value = sCodigoContabiliza;
                        comando.Parameters.Add(new OracleParameter("revisadocom", OracleDbType.Decimal)).Value = sCodigoRevisado;
                        comando.Parameters.Add(new OracleParameter("benificiariocom", OracleDbType.NVarchar2)).Value = sBeneficiario.Length == 0 ? " " : sBeneficiario;
                        comando.Parameters.Add(new OracleParameter("facturacom", OracleDbType.NVarchar2)).Value = sFacturado.Length == 0 ? " " : sFacturado;
                        comando.Parameters.Add(new OracleParameter("codigobanco1", OracleDbType.Decimal)).Value = sCodigoBanco;
                        comando.Parameters.Add(new OracleParameter("chequecom", OracleDbType.NVarchar2)).Value = sCheque.Length == 0 ? " " : sCheque;
                        comando.Parameters.Add(new OracleParameter("numerocue", OracleDbType.NVarchar2)).Value = sNumeroCuenta.Length == 0 ? " " : sNumeroCuenta;
                        comando.Parameters.Add(new OracleParameter("cliprovcom", OracleDbType.NVarchar2)).Value = sCliProv.Length == 0 ? " " : sCliProv;
                        comando.Parameters.Add(new OracleParameter("notrancom", OracleDbType.NVarchar2)).Value = sNorTran.Length == 0 ? " " : sNorTran;
                        comando.Parameters.Add(new OracleParameter("fechacom", OracleDbType.Date)).Value = Convert.ToDateTime(sFecha);
                        comando.Parameters.Add(new OracleParameter("estadocom", OracleDbType.NVarchar2)).Value = sEstado;
                        comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                        comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[j]["CODIGO_SUCURSAL"].ToString();
                        comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;

                        OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
                        paramter1.Direction = ParameterDirection.Output;

                        OracleParameter paramterError = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;

                        OracleParameter paramter2 = comando.Parameters.Add("snret", OracleDbType.Decimal);
                        paramter2.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(comando, out sError);
                        sNum = Convert.ToString(paramter.Value);
                        sMensaje = Convert.ToString(paramter1.Value);
                        snRet = Convert.ToString(paramter2.Value);

                        sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                        if (r && sPV_Error.Trim().Length == 0)
                        {
                            if (dt != null)
                            {
                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    for (int k = aux; k < dtDetComprobOfi.Rows.Count; k++)
                                    {
                                        if (ds.Tables[0].Rows[j]["CODIGO_SUCURSAL"].ToString() == dtDetComprobOfi.Rows[k]["CODIGO_SUCURSAL"].ToString() &&
                                            //dt.Rows[i]["NUMERO_LINEA"].ToString() == dtDetComprobOfi.Rows[k]["NUMERO_LINEA"].ToString() &&
                                            dt.Rows[i]["NumeroCuentaPlan"].ToString() == dtDetComprobOfi.Rows[k]["CUE_CODIGO"].ToString())
                                        {
                                            comando = new OracleCommand();
                                            comando.Transaction = myTrans;
                                            comando.Connection = cn;
                                            comando.CommandText = "PK_CONTABILIDAD.ingdetallecomprobantes";
                                            comando.CommandType = CommandType.StoredProcedure;
                                            comando.Parameters.Add(new OracleParameter("numerocom", OracleDbType.NVarchar2)).Value = sNum;
                                            comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
                                            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                                            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                                            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                                            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[j]["CODIGO_SUCURSAL"].ToString();
                                            comando.Parameters.Add(new OracleParameter("reingreso", OracleDbType.NVarchar2)).Value = dt.Rows[i]["R"].ToString();
                                            comando.Parameters.Add(new OracleParameter("codigotipocue", OracleDbType.Decimal)).Value = Convert.ToInt16(dt.Rows[i]["CodigoTipoCuenta"].ToString());
                                            comando.Parameters.Add(new OracleParameter("codigocue", OracleDbType.NVarchar2)).Value = dt.Rows[i]["NumeroCuentaPlan"].ToString();
                                            comando.Parameters.Add(new OracleParameter("conceptocomdet", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Concepto"].ToString().Length == 0 ? " " : dt.Rows[i]["Concepto"].ToString();
                                            comando.Parameters.Add(new OracleParameter("credevcom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DC"].ToString();
                                            comando.Parameters.Add(new OracleParameter("valorcom", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dtDetComprobOfi.Rows[k]["VALOR"].ToString()));
                                            comando.Parameters.Add(new OracleParameter("compromisocom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C"].ToString();
                                            comando.Parameters.Add(new OracleParameter("devengacom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DG"].ToString();
                                            comando.Parameters.Add(new OracleParameter("devenincom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DI"].ToString();
                                            comando.Parameters.Add(new OracleParameter("indice", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_LINEA"].ToString();//i.ToString();
                                            r = GrabarActualizarEliminarTransaccion(comando, out sError);
                                            if (!r)
                                            {
                                                myTrans.Rollback();
                                                cn.Close();
                                                return r;
                                            }


                                            comando = new OracleCommand();
                                            comando.Transaction = myTrans;
                                            comando.Connection = cn;
                                            comando.CommandText = "PK_CONTABILIDAD.P_GUARDAR_DET_COMPROB_OFI";
                                            comando.CommandType = CommandType.StoredProcedure;
                                            comando.Parameters.Add(new OracleParameter("pn_identificador", OracleDbType.Decimal)).Value = sIdentificador;
                                            comando.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2, 20)).Value = sOpcion;
                                            comando.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2, 5)).Value = sPirmeraVez;
                                            comando.Parameters.Add(new OracleParameter("pv_com_numero", OracleDbType.NVarchar2)).Value = sNum;
                                            comando.Parameters.Add(new OracleParameter("pn_mon_codigo", OracleDbType.Decimal)).Value = sCodigoMoneda;
                                            comando.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2)).Value = dtDetComprobOfi.Rows[k]["CUE_CODIGO"].ToString();
                                            comando.Parameters.Add(new OracleParameter("pv_com_concepto", OracleDbType.NVarchar2)).Value = dtDetComprobOfi.Rows[k]["CUE_DESCRIPCION"].ToString();
                                            comando.Parameters.Add(new OracleParameter("pn_com_valor", OracleDbType.Decimal)).Value = dtDetComprobOfi.Rows[k]["VALOR"].ToString();
                                            comando.Parameters.Add(new OracleParameter("pn_numero_linea", OracleDbType.Decimal)).Value = dtDetComprobOfi.Rows[k]["NUMERO_LINEA"].ToString();
                                            comando.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                                            comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = dtDetComprobOfi.Rows[k]["CODIGO_SUCURSAL"].ToString();
                                            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                                            OracleParameter paramterPV_Error = comando.Parameters.Add("pv_CodigoError", OracleDbType.NVarchar2, 5000);
                                            paramterPV_Error.Direction = ParameterDirection.Output;

                                            r = GrabarActualizarEliminarTransaccion(comando, out sError);

                                            sPV_Error = paramterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterPV_Error.Value.ToString();

                                            if (!r || sPV_Error.Trim().Length != 0)
                                            {
                                                myTrans.Rollback();
                                                cn.Close();
                                                return r;
                                            }

                                            break;
                                        }

                                        sPirmeraVez = "N";
                                    }
                                }
                            }
                        }
                        else
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        comando = new OracleCommand();
                        comando.Transaction = myTrans;
                        comando.Connection = cn;
                        comando.CommandText = "PK_CONTABILIDAD.P_GUARDA_COMPROB_NO_DEDUCIBLE";
                        comando.CommandType = CommandType.StoredProcedure;

                        comando.Parameters.Add(new OracleParameter("pv_com_numero", OracleDbType.NVarchar2, 200)).Value = sNum;
                        comando.Parameters.Add(new OracleParameter("pv_gasto_no_deducible", OracleDbType.NVarchar2, 200)).Value = gastoNoDeducible;
                        comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comando.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[j]["CODIGO_SUCURSAL"].ToString();
                        comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        comando.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
                        comando.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sCodigoPeriodo;

                        OracleParameter paramterErrorBD = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorBD.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(comando, out sError);

                        sPV_Error = paramterErrorBD.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorBD.Value.ToString();

                        if (!r || sPV_Error.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                    }


                    if (sNumeroFactura.Length != 0 && sCodigoProveedor.Length != 0)
                    {
                        comando = new OracleCommand();
                        comando.Transaction = myTrans;
                        comando.Connection = cn;
                        comando.CommandText = "PK_BANDEJA_FACTURAS.P_GUARDA_COMPRA_BANDEJA";
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        comando.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2, 20)).Value = sNumeroFactura;
                        comando.Parameters.Add(new OracleParameter("Pn_prov_codigo", OracleDbType.Decimal)).Value = sCodigoProveedor;
                        comando.Parameters.Add(new OracleParameter("Pv_numero_compra", OracleDbType.NVarchar2, 100)).Value = sNum;

                        OracleParameter paramterError = comando.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(comando, out sError);

                        sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                        if (!r || sPV_Error.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }


                    if (sNumCajaChica.Length != 0)//----REALIZA EL CIERRE DE CAJA CHICA
                    {
                        comando = new OracleCommand();
                        comando.Transaction = myTrans;
                        comando.Connection = cn;

                        comando.CommandText = "PK_CAJA_CHICA.P_CIERRE_CAJA_CHICA";
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.Add(new OracleParameter("Pn_num_caja_chica", OracleDbType.Decimal)).Value = sNumCajaChica;
                        comando.Parameters.Add(new OracleParameter("Pv_descripcion_caja", OracleDbType.NVarchar2, 200)).Value = sDescripcionCaja;
                        comando.Parameters.Add(new OracleParameter("Pn_valor_acredita", OracleDbType.Decimal)).Value = sValorAcredita;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_caja", OracleDbType.Decimal)).Value = sCodigoCaja;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursalCC;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgenciaCC;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        comando.Parameters.Add(new OracleParameter("PV_ASIENTO_CONTABLE", OracleDbType.NVarchar2, 200)).Value = sNum;
                        comando.Parameters.Add(new OracleParameter("PN_PERIODO_CONTABLE", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                        comando.Parameters.Add(new OracleParameter("PN_SUCURSAL_ASIENTO", OracleDbType.Decimal)).Value = sCodigoSucursal;

                        OracleParameter paramterErrorCC = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        paramterErrorCC.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(comando, out sError);

                        sPV_Error = paramterErrorCC.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCC.Value.ToString();

                        if (!r || sPV_Error.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
                else//********CUANDO NO TIENE FILAS EL DETALLE DE LAS SUCURSALES DISTRIBUIDAS
                {
                    comando = new OracleCommand();
                    comando.Transaction = myTrans;
                    comando.Connection = cn;
                    comando.CommandText = "PK_CONTABILIDAD.ingmodelicomprobantes";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    comando.Parameters.Add(new OracleParameter("codigotipodoc", OracleDbType.Decimal)).Value = sCodigoTipoDoc;
                    comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    OracleParameter paramter = comando.Parameters.Add("numerocom", OracleDbType.NVarchar2, 200);
                    paramter.Value = sNumeroCom;
                    paramter.Direction = ParameterDirection.InputOutput;
                    comando.Parameters.Add(new OracleParameter("conceptocom", OracleDbType.NVarchar2)).Value = sConceptoCab.Length == 0 ? " " : sConceptoCab;
                    comando.Parameters.Add(new OracleParameter("funetecom", OracleDbType.NVarchar2)).Value = sFuente.Length == 0 ? " " : sFuente;
                    comando.Parameters.Add(new OracleParameter("contabilizadocom", OracleDbType.Decimal)).Value = sCodigoContabiliza;
                    comando.Parameters.Add(new OracleParameter("revisadocom", OracleDbType.Decimal)).Value = sCodigoRevisado;
                    comando.Parameters.Add(new OracleParameter("benificiariocom", OracleDbType.NVarchar2)).Value = sBeneficiario.Length == 0 ? " " : sBeneficiario;
                    comando.Parameters.Add(new OracleParameter("facturacom", OracleDbType.NVarchar2)).Value = sFacturado.Length == 0 ? " " : sFacturado;
                    comando.Parameters.Add(new OracleParameter("codigobanco1", OracleDbType.Decimal)).Value = sCodigoBanco;
                    comando.Parameters.Add(new OracleParameter("chequecom", OracleDbType.NVarchar2)).Value = sCheque.Length == 0 ? " " : sCheque;
                    comando.Parameters.Add(new OracleParameter("numerocue", OracleDbType.NVarchar2)).Value = sNumeroCuenta.Length == 0 ? " " : sNumeroCuenta;
                    comando.Parameters.Add(new OracleParameter("cliprovcom", OracleDbType.NVarchar2)).Value = sCliProv.Length == 0 ? " " : sCliProv;
                    comando.Parameters.Add(new OracleParameter("notrancom", OracleDbType.NVarchar2)).Value = sNorTran.Length == 0 ? " " : sNorTran;
                    comando.Parameters.Add(new OracleParameter("fechacom", OracleDbType.Date)).Value = Convert.ToDateTime(sFecha);
                    comando.Parameters.Add(new OracleParameter("estadocom", OracleDbType.NVarchar2)).Value = sEstado;
                    comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                    comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;

                    OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
                    paramter1.Direction = ParameterDirection.Output;

                    OracleParameter paramterError1 = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterError1.Direction = ParameterDirection.Output;

                    OracleParameter paramter2 = comando.Parameters.Add("snret", OracleDbType.Decimal);
                    paramter2.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(comando, out sError);
                    sNum = Convert.ToString(paramter.Value);
                    sMensaje = Convert.ToString(paramter1.Value);
                    snRet = Convert.ToString(paramter2.Value);

                    sPV_Error = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();
                    if (r && sPV_Error.Trim().Length == 0)
                    {
                        if (dt != null)
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                comando = new OracleCommand();
                                comando.Transaction = myTrans;
                                comando.Connection = cn;
                                comando.CommandText = "PK_CONTABILIDAD.ingdetallecomprobantes";
                                comando.CommandType = CommandType.StoredProcedure;
                                comando.Parameters.Add(new OracleParameter("numerocom", OracleDbType.NVarchar2)).Value = sNum;
                                comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
                                comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                                comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                                comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                                comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                                comando.Parameters.Add(new OracleParameter("reingreso", OracleDbType.NVarchar2)).Value = dt.Rows[i]["R"].ToString();
                                comando.Parameters.Add(new OracleParameter("codigotipocue", OracleDbType.Decimal)).Value = Convert.ToInt16(dt.Rows[i]["CodigoTipoCuenta"].ToString());
                                comando.Parameters.Add(new OracleParameter("codigocue", OracleDbType.NVarchar2)).Value = dt.Rows[i]["NumeroCuentaPlan"].ToString();
                                comando.Parameters.Add(new OracleParameter("conceptocomdet", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Concepto"].ToString().Length == 0 ? " " : dt.Rows[i]["Concepto"].ToString();
                                comando.Parameters.Add(new OracleParameter("credevcom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DC"].ToString();
                                comando.Parameters.Add(new OracleParameter("valorcom", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["Valor"].ToString()));
                                comando.Parameters.Add(new OracleParameter("compromisocom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C"].ToString();
                                comando.Parameters.Add(new OracleParameter("devengacom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DG"].ToString();
                                comando.Parameters.Add(new OracleParameter("devenincom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DI"].ToString();
                                comando.Parameters.Add(new OracleParameter("indice", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_LINEA"].ToString();//i.ToString();
                                r = GrabarActualizarEliminarTransaccion(comando, out sError);
                                if (!r)
                                {
                                    myTrans.Rollback();
                                    cn.Close();
                                    return r;
                                }
                            }

                        if (dtDetComprobOfi != null)
                            if (dtDetComprobOfi.Rows.Count != 0)
                                if (dt != null)//dtDetComprobOfi
                                    for (int j = 0; j < dt.Rows.Count; j++)
                                    {
                                        comando = new OracleCommand();
                                        comando.Transaction = myTrans;
                                        comando.Connection = cn;
                                        comando.CommandText = "PK_CONTABILIDAD.P_GUARDAR_DET_COMPROB_OFI";
                                        comando.CommandType = CommandType.StoredProcedure;
                                        comando.Parameters.Add(new OracleParameter("pn_identificador", OracleDbType.Decimal)).Value = sIdentificador;
                                        comando.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2, 20)).Value = sOpcion;
                                        comando.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2, 5)).Value = sPirmeraVez;
                                        comando.Parameters.Add(new OracleParameter("pv_com_numero", OracleDbType.NVarchar2)).Value = sNum;
                                        comando.Parameters.Add(new OracleParameter("pn_mon_codigo", OracleDbType.Decimal)).Value = sCodigoMoneda;
                                        comando.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[j]["NumeroCuentaPlan"].ToString();//dtDetComprobOfi.Rows[j]["CUE_CODIGO"].ToString();
                                        comando.Parameters.Add(new OracleParameter("pv_com_concepto", OracleDbType.NVarchar2)).Value = dt.Rows[j]["NombreCuentaPlan"].ToString().Length == 0 ? " " : dt.Rows[j]["NombreCuentaPlan"].ToString();//dtDetComprobOfi.Rows[j]["CUE_DESCRIPCION"].ToString();
                                        comando.Parameters.Add(new OracleParameter("pn_com_valor", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[j]["Valor"].ToString()));//dtDetComprobOfi.Rows[j]["VALOR"].ToString();
                                        comando.Parameters.Add(new OracleParameter("pn_numero_linea", OracleDbType.Decimal)).Value = dt.Rows[j]["NUMERO_LINEA"].ToString();//dtDetComprobOfi.Rows[j]["NUMERO_LINEA"].ToString();
                                        comando.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                                        comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;//dtDetComprobOfi.Rows[j]["CODIGO_SUCURSAL"].ToString();
                                        comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                                        OracleParameter paramterPV_Error = comando.Parameters.Add("pv_CodigoError", OracleDbType.NVarchar2, 5000);
                                        paramterPV_Error.Direction = ParameterDirection.Output;

                                        r = GrabarActualizarEliminarTransaccion(comando, out sError);

                                        sPV_Error = paramterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterPV_Error.Value.ToString();

                                        if (!r || sPV_Error.Trim().Length != 0)
                                        {
                                            myTrans.Rollback();
                                            cn.Close();
                                            return r;
                                        }

                                        sPirmeraVez = "N";
                                    }


                        if (sNumeroFactura.Length != 0 && sCodigoProveedor.Length != 0)
                        {
                            comando = new OracleCommand();
                            comando.Transaction = myTrans;
                            comando.Connection = cn;
                            comando.CommandText = "PK_BANDEJA_FACTURAS.P_GUARDA_COMPRA_BANDEJA";
                            comando.CommandType = CommandType.StoredProcedure;
                            comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            comando.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                            comando.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2, 20)).Value = sNumeroFactura;
                            comando.Parameters.Add(new OracleParameter("Pn_prov_codigo", OracleDbType.Decimal)).Value = sCodigoProveedor;
                            comando.Parameters.Add(new OracleParameter("Pv_numero_compra", OracleDbType.NVarchar2, 100)).Value = sNum;

                            OracleParameter paramterError = comando.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                            paramterError.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(comando, out sError);

                            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                            if (!r || sPV_Error.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }

                        if (sNumCajaChica.Length != 0)//----REALIZA EL CIERRE DE CAJA CHICA
                        {
                            comando = new OracleCommand();
                            comando.Transaction = myTrans;
                            comando.Connection = cn;

                            comando.CommandText = "PK_CAJA_CHICA.P_CIERRE_CAJA_CHICA";
                            comando.CommandType = CommandType.StoredProcedure;
                            comando.Parameters.Add(new OracleParameter("Pn_num_caja_chica", OracleDbType.Decimal)).Value = sNumCajaChica;
                            comando.Parameters.Add(new OracleParameter("Pv_descripcion_caja", OracleDbType.NVarchar2, 200)).Value = sDescripcionCaja;
                            comando.Parameters.Add(new OracleParameter("Pn_valor_acredita", OracleDbType.Decimal)).Value = sValorAcredita;
                            comando.Parameters.Add(new OracleParameter("Pn_codigo_caja", OracleDbType.Decimal)).Value = sCodigoCaja;
                            comando.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursalCC;
                            comando.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgenciaCC;
                            comando.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            comando.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                            comando.Parameters.Add(new OracleParameter("PV_ASIENTO_CONTABLE", OracleDbType.NVarchar2, 200)).Value = sNum;
                            comando.Parameters.Add(new OracleParameter("PN_PERIODO_CONTABLE", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                            comando.Parameters.Add(new OracleParameter("PN_SUCURSAL_ASIENTO", OracleDbType.Decimal)).Value = sCodigoSucursal;

                            OracleParameter paramterErrorCC = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            paramterErrorCC.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(comando, out sError);

                            sPV_Error = paramterErrorCC.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCC.Value.ToString();

                            if (!r || sPV_Error.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }

                        comando = new OracleCommand();
                        comando.Transaction = myTrans;
                        comando.Connection = cn;
                        comando.CommandText = "PK_CONTABILIDAD.P_GUARDA_COMPROB_NO_DEDUCIBLE";
                        comando.CommandType = CommandType.StoredProcedure;

                        comando.Parameters.Add(new OracleParameter("pv_com_numero", OracleDbType.NVarchar2, 200)).Value = sNum;
                        comando.Parameters.Add(new OracleParameter("pv_gasto_no_deducible", OracleDbType.NVarchar2, 200)).Value = gastoNoDeducible;
                        comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comando.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        comando.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
                        comando.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sCodigoPeriodo;

                        OracleParameter paramterErrorBD = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorBD.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(comando, out sError);

                        sPV_Error = paramterErrorBD.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorBD.Value.ToString();

                        if (!r || sPV_Error.Trim().Length != 0)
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
                }
            }
            else//********CUANDO ES NULL EL DETALLE DE LAS SUCURSALES DISTRIBUIDAS
            {
                comando = new OracleCommand();
                comando.Transaction = myTrans;
                comando.Connection = cn;
                comando.CommandText = "PK_CONTABILIDAD.ingmodelicomprobantes";
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                comando.Parameters.Add(new OracleParameter("codigotipodoc", OracleDbType.Decimal)).Value = sCodigoTipoDoc;
                comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
                OracleParameter paramter = comando.Parameters.Add("numerocom", OracleDbType.NVarchar2, 200);
                paramter.Value = sNumeroCom;
                paramter.Direction = ParameterDirection.InputOutput;
                comando.Parameters.Add(new OracleParameter("conceptocom", OracleDbType.NVarchar2)).Value = sConceptoCab.Length == 0 ? " " : sConceptoCab;
                comando.Parameters.Add(new OracleParameter("funetecom", OracleDbType.NVarchar2)).Value = sFuente.Length == 0 ? " " : sFuente;
                comando.Parameters.Add(new OracleParameter("contabilizadocom", OracleDbType.Decimal)).Value = sCodigoContabiliza;
                comando.Parameters.Add(new OracleParameter("revisadocom", OracleDbType.Decimal)).Value = sCodigoRevisado;
                comando.Parameters.Add(new OracleParameter("benificiariocom", OracleDbType.NVarchar2)).Value = sBeneficiario.Length == 0 ? " " : sBeneficiario;
                comando.Parameters.Add(new OracleParameter("facturacom", OracleDbType.NVarchar2)).Value = sFacturado.Length == 0 ? " " : sFacturado;
                comando.Parameters.Add(new OracleParameter("codigobanco1", OracleDbType.Decimal)).Value = sCodigoBanco;
                comando.Parameters.Add(new OracleParameter("chequecom", OracleDbType.NVarchar2)).Value = sCheque.Length == 0 ? " " : sCheque;
                comando.Parameters.Add(new OracleParameter("numerocue", OracleDbType.NVarchar2)).Value = sNumeroCuenta.Length == 0 ? " " : sNumeroCuenta;
                comando.Parameters.Add(new OracleParameter("cliprovcom", OracleDbType.NVarchar2)).Value = sCliProv.Length == 0 ? " " : sCliProv;
                comando.Parameters.Add(new OracleParameter("notrancom", OracleDbType.NVarchar2)).Value = sNorTran.Length == 0 ? " " : sNorTran;
                comando.Parameters.Add(new OracleParameter("fechacom", OracleDbType.Date)).Value = Convert.ToDateTime(sFecha);
                comando.Parameters.Add(new OracleParameter("estadocom", OracleDbType.NVarchar2)).Value = sEstado;
                comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;

                OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;

                OracleParameter paramterError2 = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError2.Direction = ParameterDirection.Output;

                OracleParameter paramter2 = comando.Parameters.Add("snret", OracleDbType.Decimal);
                paramter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(comando, out sError);
                sNum = Convert.ToString(paramter.Value);
                sMensaje = Convert.ToString(paramter1.Value);
                snRet = Convert.ToString(paramter2.Value);
                sPV_Error = paramterError2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError2.Value.ToString();
                if (r && sPV_Error.Trim().Length == 0)
                {
                    if (dt != null)
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            comando = new OracleCommand();
                            comando.Transaction = myTrans;
                            comando.Connection = cn;
                            comando.CommandText = "PK_CONTABILIDAD.ingdetallecomprobantes";
                            comando.CommandType = CommandType.StoredProcedure;
                            comando.Parameters.Add(new OracleParameter("numerocom", OracleDbType.NVarchar2)).Value = sNum;
                            comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                            comando.Parameters.Add(new OracleParameter("reingreso", OracleDbType.NVarchar2)).Value = dt.Rows[i]["R"].ToString();
                            comando.Parameters.Add(new OracleParameter("codigotipocue", OracleDbType.Decimal)).Value = Convert.ToInt16(dt.Rows[i]["CodigoTipoCuenta"].ToString());
                            comando.Parameters.Add(new OracleParameter("codigocue", OracleDbType.NVarchar2)).Value = dt.Rows[i]["NumeroCuentaPlan"].ToString();
                            comando.Parameters.Add(new OracleParameter("conceptocomdet", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Concepto"].ToString().Length == 0 ? " " : dt.Rows[i]["Concepto"].ToString();
                            comando.Parameters.Add(new OracleParameter("credevcom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DC"].ToString();
                            comando.Parameters.Add(new OracleParameter("valorcom", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["Valor"].ToString()));
                            comando.Parameters.Add(new OracleParameter("compromisocom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C"].ToString();
                            comando.Parameters.Add(new OracleParameter("devengacom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DG"].ToString();
                            comando.Parameters.Add(new OracleParameter("devenincom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DI"].ToString();
                            comando.Parameters.Add(new OracleParameter("indice", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_LINEA"].ToString();//i.ToString();
                            r = GrabarActualizarEliminarTransaccion(comando, out sError);
                            if (!r)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }

                    if (dtDetComprobOfi != null)
                        if (dtDetComprobOfi.Rows.Count != 0)
                            if (dt != null)//--dtDetComprobOfi
                                for (int j = 0; j < dt.Rows.Count; j++)
                                {
                                    comando = new OracleCommand();
                                    comando.Transaction = myTrans;
                                    comando.Connection = cn;
                                    comando.CommandText = "PK_CONTABILIDAD.P_GUARDAR_DET_COMPROB_OFI";
                                    comando.CommandType = CommandType.StoredProcedure;
                                    comando.Parameters.Add(new OracleParameter("pn_identificador", OracleDbType.Decimal)).Value = sIdentificador;
                                    comando.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2, 20)).Value = sOpcion;
                                    comando.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2, 5)).Value = sPirmeraVez;
                                    comando.Parameters.Add(new OracleParameter("pv_com_numero", OracleDbType.NVarchar2)).Value = sNum;
                                    comando.Parameters.Add(new OracleParameter("pn_mon_codigo", OracleDbType.Decimal)).Value = sCodigoMoneda;
                                    comando.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[j]["NumeroCuentaPlan"].ToString();//dtDetComprobOfi.Rows[j]["CUE_CODIGO"].ToString();
                                    comando.Parameters.Add(new OracleParameter("pv_com_concepto", OracleDbType.NVarchar2)).Value = dt.Rows[j]["NombreCuentaPlan"].ToString().Length == 0 ? " " : dt.Rows[j]["NombreCuentaPlan"].ToString();//dtDetComprobOfi.Rows[j]["CUE_DESCRIPCION"].ToString();
                                    comando.Parameters.Add(new OracleParameter("pn_com_valor", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[j]["Valor"].ToString()));//dtDetComprobOfi.Rows[j]["VALOR"].ToString();
                                    comando.Parameters.Add(new OracleParameter("pn_numero_linea", OracleDbType.Decimal)).Value = dt.Rows[j]["NUMERO_LINEA"].ToString();//dtDetComprobOfi.Rows[j]["NUMERO_LINEA"].ToString();
                                    comando.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                                    comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;//dtDetComprobOfi.Rows[j]["CODIGO_SUCURSAL"].ToString();
                                    comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                                    OracleParameter paramterPV_Error = comando.Parameters.Add("pv_CodigoError", OracleDbType.NVarchar2, 5000);
                                    paramterPV_Error.Direction = ParameterDirection.Output;

                                    r = GrabarActualizarEliminarTransaccion(comando, out sError);

                                    sPV_Error = paramterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterPV_Error.Value.ToString();

                                    if (!r || sPV_Error.Trim().Length != 0)
                                    {
                                        myTrans.Rollback();
                                        cn.Close();
                                        return r;
                                    }

                                    sPirmeraVez = "N";
                                }

                    if (sNumeroFactura.Length != 0 && sCodigoProveedor.Length != 0)
                    {
                        comando = new OracleCommand();
                        comando.Transaction = myTrans;
                        comando.Connection = cn;
                        comando.CommandText = "PK_BANDEJA_FACTURAS.P_GUARDA_COMPRA_BANDEJA";
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        comando.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2, 20)).Value = sNumeroFactura;
                        comando.Parameters.Add(new OracleParameter("Pn_prov_codigo", OracleDbType.Decimal)).Value = sCodigoProveedor;
                        comando.Parameters.Add(new OracleParameter("Pv_numero_compra", OracleDbType.NVarchar2, 100)).Value = sNum;

                        OracleParameter paramterError = comando.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(comando, out sError);

                        sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                        if (!r || sPV_Error.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }


                    if (sNumCajaChica.Length != 0)//----REALIZA EL CIERRE DE CAJA CHICA
                    {
                        comando = new OracleCommand();
                        comando.Transaction = myTrans;
                        comando.Connection = cn;

                        comando.CommandText = "PK_CAJA_CHICA.P_CIERRE_CAJA_CHICA";
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.Add(new OracleParameter("Pn_num_caja_chica", OracleDbType.Decimal)).Value = sNumCajaChica;
                        comando.Parameters.Add(new OracleParameter("Pv_descripcion_caja", OracleDbType.NVarchar2, 200)).Value = sDescripcionCaja;
                        comando.Parameters.Add(new OracleParameter("Pn_valor_acredita", OracleDbType.Decimal)).Value = sValorAcredita;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_caja", OracleDbType.Decimal)).Value = sCodigoCaja;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursalCC;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgenciaCC;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comando.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        comando.Parameters.Add(new OracleParameter("PV_ASIENTO_CONTABLE", OracleDbType.NVarchar2, 200)).Value = sNum;
                        comando.Parameters.Add(new OracleParameter("PN_PERIODO_CONTABLE", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                        comando.Parameters.Add(new OracleParameter("PN_SUCURSAL_ASIENTO", OracleDbType.Decimal)).Value = sCodigoSucursal;

                        OracleParameter paramterErrorCC = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        paramterErrorCC.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(comando, out sError);

                        sPV_Error = paramterErrorCC.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCC.Value.ToString();

                        if (!r || sPV_Error.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                    comando = new OracleCommand();
                    comando.Transaction = myTrans;
                    comando.Connection = cn;
                    comando.CommandText = "PK_CONTABILIDAD.P_GUARDA_COMPROB_NO_DEDUCIBLE";
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add(new OracleParameter("pv_com_numero", OracleDbType.NVarchar2, 200)).Value = sNum;
                    comando.Parameters.Add(new OracleParameter("pv_gasto_no_deducible", OracleDbType.NVarchar2, 200)).Value = gastoNoDeducible;
                    comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    comando.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    comando.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
                    comando.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sCodigoPeriodo;

                    OracleParameter paramterErrorBD = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterErrorBD.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(comando, out sError);

                    sPV_Error = paramterErrorBD.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorBD.Value.ToString();

                    if (!r || sPV_Error.Trim().Length != 0)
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
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public Boolean GuardaComprobantesNormales(string sCodigoUsuario, string sCodigoTipoDoc, string sCodigoMoneda, string sNumeroCom, string sConceptoCab, string sFuente,
                                    string sCodigoContabiliza, string sCodigoRevisado, string sBeneficiario, string sFacturado,
                                    string sCodigoBanco, string sCheque, string sNumeroCuenta, string sCliProv, string sNorTran,
                                    string sFecha, string sEstado, string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal,
                                    string sCodigoAgencia, string sTipo, DataTable dt,string sNumeroFactura, string sCodigoProveedor, string gastoNoDeducible,string nombreMaquina, 
                                    out string sNum, out string sMensaje, out string snRet,
                                    out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comando = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comando.Transaction = myTrans;
            comando.Connection = cn;
            comando.CommandText = "PK_CONTABILIDAD.ingmodelicomprobantes";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("codigotipodoc", OracleDbType.Decimal)).Value = sCodigoTipoDoc;
            comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
            OracleParameter paramter = comando.Parameters.Add("numerocom", OracleDbType.NVarchar2, 200);
            paramter.Value = sNumeroCom;
            paramter.Direction = ParameterDirection.InputOutput;
            comando.Parameters.Add(new OracleParameter("conceptocom", OracleDbType.NVarchar2)).Value = sConceptoCab.Length == 0 ? " " : sConceptoCab;
            comando.Parameters.Add(new OracleParameter("funetecom", OracleDbType.NVarchar2)).Value = sFuente.Length == 0 ? " " : sFuente;
            comando.Parameters.Add(new OracleParameter("contabilizadocom", OracleDbType.Decimal)).Value = sCodigoContabiliza;
            comando.Parameters.Add(new OracleParameter("revisadocom", OracleDbType.Decimal)).Value = sCodigoRevisado;
            comando.Parameters.Add(new OracleParameter("benificiariocom", OracleDbType.NVarchar2)).Value = sBeneficiario.Length == 0 ? " " : sBeneficiario;
            comando.Parameters.Add(new OracleParameter("facturacom", OracleDbType.NVarchar2)).Value = sFacturado.Length == 0 ? " " : sFacturado;
            comando.Parameters.Add(new OracleParameter("codigobanco1", OracleDbType.Decimal)).Value = sCodigoBanco;
            comando.Parameters.Add(new OracleParameter("chequecom", OracleDbType.NVarchar2)).Value = sCheque.Length == 0 ? " " : sCheque;
            comando.Parameters.Add(new OracleParameter("numerocue", OracleDbType.NVarchar2)).Value = sNumeroCuenta.Length == 0 ? " " : sNumeroCuenta;
            comando.Parameters.Add(new OracleParameter("cliprovcom", OracleDbType.NVarchar2)).Value = sCliProv.Length == 0 ? " " : sCliProv;
            comando.Parameters.Add(new OracleParameter("notrancom", OracleDbType.NVarchar2)).Value = sNorTran.Length == 0 ? " " : sNorTran;
            comando.Parameters.Add(new OracleParameter("fechacom", OracleDbType.Date)).Value = Convert.ToDateTime(sFecha);
            comando.Parameters.Add(new OracleParameter("estadocom", OracleDbType.NVarchar2)).Value = sEstado;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;

            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramterError2 = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError2.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = comando.Parameters.Add("snret", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(comando, out sError);
              
            sNum = Convert.ToString(paramter.Value);
            sMensaje = Convert.ToString(paramter1.Value);
            snRet = Convert.ToString(paramter2.Value);
            sPV_Error = paramterError2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError2.Value.ToString();
            if (r && sPV_Error.Trim().Length == 0)
            {
                if (dt != null)
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        comando = new OracleCommand();
                        comando.Transaction = myTrans;
                        comando.Connection = cn;
                        comando.CommandText = "PK_CONTABILIDAD.ingdetallecomprobantes";
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.Add(new OracleParameter("numerocom", OracleDbType.NVarchar2)).Value = sNum;
                        comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                        comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        comando.Parameters.Add(new OracleParameter("reingreso", OracleDbType.NVarchar2)).Value = dt.Rows[i]["R"].ToString();
                        comando.Parameters.Add(new OracleParameter("codigotipocue", OracleDbType.Decimal)).Value = Convert.ToInt16(dt.Rows[i]["CodigoTipoCuenta"].ToString());
                        comando.Parameters.Add(new OracleParameter("codigocue", OracleDbType.NVarchar2)).Value = dt.Rows[i]["NumeroCuentaPlan"].ToString();
                        comando.Parameters.Add(new OracleParameter("conceptocomdet", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Concepto"].ToString().Length == 0 ? " " : dt.Rows[i]["Concepto"].ToString();
                        comando.Parameters.Add(new OracleParameter("credevcom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DC"].ToString();
                        comando.Parameters.Add(new OracleParameter("valorcom", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["Valor"].ToString()));
                        comando.Parameters.Add(new OracleParameter("compromisocom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C"].ToString();
                        comando.Parameters.Add(new OracleParameter("devengacom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DG"].ToString();
                        comando.Parameters.Add(new OracleParameter("devenincom", OracleDbType.NVarchar2)).Value = dt.Rows[i]["DI"].ToString();
                        comando.Parameters.Add(new OracleParameter("indice", OracleDbType.NVarchar2)).Value = i.ToString();
                        r = GrabarActualizarEliminarTransaccion(comando, out sError);
                        if (!r)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                if (sNumeroFactura.Length != 0 && sCodigoProveedor.Length != 0)
                {
                    comando = new OracleCommand();
                    comando.Transaction = myTrans;
                    comando.Connection = cn;
                    comando.CommandText = "PK_BANDEJA_FACTURAS.P_GUARDA_COMPRA_BANDEJA";
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    comando.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    comando.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2, 20)).Value = sNumeroFactura;
                    comando.Parameters.Add(new OracleParameter("Pn_prov_codigo", OracleDbType.Decimal)).Value = sCodigoProveedor;
                    comando.Parameters.Add(new OracleParameter("Pv_numero_compra", OracleDbType.NVarchar2, 100)).Value = sNum;

                    OracleParameter paramterError = comando.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(comando, out sError);

                    sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                    if (!r || sPV_Error.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                comando = new OracleCommand();
                comando.Transaction = myTrans;
                comando.Connection = cn;
                comando.CommandText = "PK_CONTABILIDAD.P_GUARDA_COMPROB_NO_DEDUCIBLE";
                comando.CommandType = CommandType.StoredProcedure;
               
                comando.Parameters.Add(new OracleParameter("pv_com_numero", OracleDbType.NVarchar2, 200)).Value = sNum;
                comando.Parameters.Add(new OracleParameter("pv_gasto_no_deducible", OracleDbType.NVarchar2, 200)).Value = gastoNoDeducible;
                comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                comando.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                comando.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
                comando.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sCodigoPeriodo;

                OracleParameter paramterErrorBD = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterErrorBD.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(comando, out sError);

                sPV_Error = paramterErrorBD.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorBD.Value.ToString();

                if (!r || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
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

        public DataSet CargarDatos(string sTipo, string sNumInicio, string sNumFinal, string sFechaInicio, string sFechaFinal, string sEstado,
                                string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda,
                                string sNumComprobante, string sCodigoTipoDoc, string sIdentificador, out string sError)
        {
            Decimal sDecimal;
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstcomprobantes", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;
            comando.Parameters.Add(new OracleParameter("numeroinicio", OracleDbType.NVarchar2)).Value = sNumInicio;
            comando.Parameters.Add(new OracleParameter("numerofinal", OracleDbType.NVarchar2)).Value = sNumFinal;
            comando.Parameters.Add(new OracleParameter("fechainicio", OracleDbType.Date)).Value = Convert.ToDateTime(sFechaInicio);
            comando.Parameters.Add(new OracleParameter("fechafinal", OracleDbType.Date)).Value = Convert.ToDateTime(sFechaFinal);
            comando.Parameters.Add(new OracleParameter("estado", OracleDbType.NVarchar2)).Value = sEstado;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("numerocom", OracleDbType.NVarchar2)).Value = sNumComprobante;
            comando.Parameters.Add(new OracleParameter("codigotipodoc", OracleDbType.Decimal)).Value = sCodigoTipoDoc;
            comando.Parameters.Add(new OracleParameter("pn_identificador", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sIdentificador, out sDecimal) ? sDecimal : -1);

            comando.Parameters.Add("C_COMCOMPROBANTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_COMCOMPROBANTES1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_COMCOMPROBOFI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(comando, out sError);
        }



        public Boolean GrabarDatosRetencion(string sNumeroComp, string sCodigoUsuario, string sCodigoMoneda, string sRazonSocial, string sPais, string sProvincia, string sCiudad,
                                  string sCanton, string sCalle, string sNCasa, string sIdentificacion, string sFactura, string sConcepto,
                                  string sTelefono, string sFecha, string sTipoRucCedPass, string sTipoFacLiqNot, string sEstado,
                                  string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,
                                  string sNumeroRet, string sNumAutoComp, string sNumRetDoc, string sNumAutoRet, string sCComDoc,
                                  string sTipo, DataTable dt, out string sNum, string sCodCompra, out string sMensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comando = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comando.Transaction = myTrans;
            comando.Connection = cn;
            comando.CommandText = "PK_CONTABILIDAD.ingmodeleretencion";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("numerocomp", OracleDbType.NVarchar2)).Value = sNumeroComp;
            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            comando.Parameters.Add(new OracleParameter("codigomoneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("razonsocialret", OracleDbType.NVarchar2)).Value = sRazonSocial;
            comando.Parameters.Add(new OracleParameter("paisret", OracleDbType.NVarchar2)).Value = sPais;
            comando.Parameters.Add(new OracleParameter("provinciaret", OracleDbType.NVarchar2)).Value = sProvincia;
            comando.Parameters.Add(new OracleParameter("ciudadret", OracleDbType.NVarchar2)).Value = sCiudad;
            comando.Parameters.Add(new OracleParameter("cantonret", OracleDbType.NVarchar2)).Value = sCanton;
            comando.Parameters.Add(new OracleParameter("calleret", OracleDbType.NVarchar2)).Value = sCalle;
            comando.Parameters.Add(new OracleParameter("ncasaret", OracleDbType.NVarchar2)).Value = sNCasa;
            comando.Parameters.Add(new OracleParameter("identifret", OracleDbType.NVarchar2)).Value = sIdentificacion;
            comando.Parameters.Add(new OracleParameter("facturaret", OracleDbType.NVarchar2)).Value = sFactura.Length == 0 ? " " : sFactura;
            comando.Parameters.Add(new OracleParameter("conceptoret", OracleDbType.NVarchar2)).Value = sConcepto.Length == 0 ? " " : sConcepto;
            comando.Parameters.Add(new OracleParameter("telefonoret", OracleDbType.NVarchar2)).Value = sTelefono;
            comando.Parameters.Add(new OracleParameter("fecharet", OracleDbType.Date)).Value = Convert.ToDateTime(sFecha);
            comando.Parameters.Add(new OracleParameter("tiporucpasret", OracleDbType.Decimal)).Value = sTipoRucCedPass;
            comando.Parameters.Add(new OracleParameter("tipofacliqnotret", OracleDbType.Decimal)).Value = sTipoFacLiqNot;
            comando.Parameters.Add(new OracleParameter("estadoret", OracleDbType.NVarchar2)).Value = sEstado;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            OracleParameter paramter = comando.Parameters.Add("numeroret", OracleDbType.NVarchar2, 200);
            paramter.Value = sNumeroRet;
            paramter.Direction = ParameterDirection.InputOutput;
            comando.Parameters.Add(new OracleParameter("numautocompret", OracleDbType.NVarchar2)).Value = sNumAutoComp;
            comando.Parameters.Add(new OracleParameter("numretdocret", OracleDbType.NVarchar2)).Value = sNumRetDoc;
            comando.Parameters.Add(new OracleParameter("numautoret", OracleDbType.NVarchar2)).Value = sNumAutoRet;
            comando.Parameters.Add(new OracleParameter("ccomdocret", OracleDbType.NVarchar2)).Value = sCComDoc;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;
            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(comando, out sError);
            sNum = Convert.ToString(paramter.Value);

            sMensaje = Convert.ToString(paramter1.Value);

            sPvError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            if (r && sPvError.Length == 0 && sError.Length == 0)
            {
                if (sTipo == "GRABAR")
                {
                    if (dt != null)
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            comando = new OracleCommand();
                            comando.Transaction = myTrans;
                            comando.Connection = cn;
                            comando.CommandText = "PK_CONTABILIDAD.ingdetalleretencion";
                            comando.CommandType = CommandType.StoredProcedure;
                            comando.Parameters.Add(new OracleParameter("numeroret", OracleDbType.NVarchar2)).Value = sNum;
                            comando.Parameters.Add(new OracleParameter("codigomoneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            comando.Parameters.Add(new OracleParameter("tiporet", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Tipo"].ToString();
                            //comando.Parameters.Add(new OracleParameter("claseret", OracleDbType.NVarchar2)).Value = new OracleDecimal(Convert.ToInt16(dt.Rows[i]["Clase"].ToString()));
                            comando.Parameters.Add(new OracleParameter("claseret", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Clase"].ToString();
                            comando.Parameters.Add(new OracleParameter("baseret", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["Base"].ToString()));
                            comando.Parameters.Add(new OracleParameter("porcentajeret", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["Porcentaje"].ToString()));
                            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

                            OracleParameter paramter4 = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
                            paramter4.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(comando, out sError);

                            sPvError = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();

                            if (!r || sPvError.Length != 0 || sError.Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                }

                comando = new OracleCommand();
                comando.Transaction = myTrans;
                comando.Connection = cn;
                comando.CommandText = "pk_contabilidad.p_act_reten_en_compra";
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add(new OracleParameter("pv_codigo_compra", OracleDbType.NVarchar2)).Value = sCodCompra;
                comando.Parameters.Add(new OracleParameter("pv_numero_fact_comp", OracleDbType.NVarchar2)).Value = sNumeroComp;

                OracleParameter paramter2 = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(comando, out sError);

                sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sPvError.Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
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



        public DataSet CargarDatosRetencion(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,
                                            string sCodigoMoneda, string sNumComprobante, string sNumRetencion, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstretenciones", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigomoneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("numerocomprobante", OracleDbType.NVarchar2)).Value = sNumComprobante;
            comando.Parameters.Add(new OracleParameter("numeroretencion", OracleDbType.NVarchar2)).Value = sNumRetencion;
            comando.Parameters.Add("C_RETENCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_RETENCION1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosNuevosRetencion(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.devolver_valores_retencion", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add("C_DEVOLVER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosTiposRetencion(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal, string sTipo,
                                                    string sCodigoTipo, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lsttiporetenciones1", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;
            comando.Parameters.Add(new OracleParameter("codigotipo", OracleDbType.NVarchar2)).Value = sCodigoTipo;
            comando.Parameters.Add("C_TIPORETENCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosProcesos(string sTipo, string sNumInicio, string sNumFinal, string sFechaInicio, string sFechaFinal, string sCodigoPeriodo,
                                    string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda, string sCodigoTipoDoc,
                                    out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstcomprobantesprocesos", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;
            comando.Parameters.Add(new OracleParameter("numeroinicio", OracleDbType.NVarchar2)).Value = sNumInicio;
            comando.Parameters.Add(new OracleParameter("numerofinal", OracleDbType.NVarchar2)).Value = sNumFinal;
            comando.Parameters.Add(new OracleParameter("fechainicio", OracleDbType.Date)).Value = Convert.ToDateTime(sFechaInicio);
            comando.Parameters.Add(new OracleParameter("fechafinal", OracleDbType.Date)).Value = Convert.ToDateTime(sFechaFinal);
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("codigotipodoc", OracleDbType.Decimal)).Value = sCodigoTipoDoc;
            comando.Parameters.Add("C_PROCESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public Boolean ActualizarEstadoComprobantes(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda,
                                                    string sCodigoUsuario, string sTipo, ref DataTable dtComp, out string sNumSiFallo, out string sNumFallo,
                                                    out string sTotal, out string sPV_Error, out string sError)
        {
            OracleCommand comando;
            int iSF = 0, iF = 0, iT = 0;
            sPV_Error = "";
            for (int i = 0; i < dtComp.Rows.Count; i++)
            {
                if (dtComp.Rows[i]["selecionado"].ToString().Equals("1"))
                {
                    comando = new OracleCommand("PK_CONTABILIDAD.actestadocomprobantes", cn);
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                    comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    comando.Parameters.Add(new OracleParameter("codigomenada", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    comando.Parameters.Add(new OracleParameter("codigousuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    comando.Parameters.Add(new OracleParameter("numerocom", OracleDbType.NVarchar2)).Value = dtComp.Rows[i]["com_numero"].ToString();
                    comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;
                    OracleParameter paramter = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
                    paramter.Direction = ParameterDirection.Output;

                    OracleParameter paramter1 = comando.Parameters.Add("estado", OracleDbType.NVarchar2, 20);
                    paramter1.Direction = ParameterDirection.Output;

                    OracleParameter paramterError = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    Boolean bb = GrabarActualizarEliminar(comando, out sError);

                    sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                    if (!bb || sPV_Error.Trim().Length != 0)
                    {
                        sNumSiFallo = "";
                        sNumFallo = "";
                        sTotal = "";
                        return false;
                    }
                    string sMensaje = Convert.ToString(paramter.Value);
                    string sEstado = Convert.ToString(paramter1.Value);
                    if (sEstado.Equals("T"))
                        iSF++;
                    else
                        iF++;
                    dtComp.Rows[i]["mensaje"] = sMensaje;
                    iT++;
                }
            }
            sNumSiFallo = iSF.ToString();
            sNumFallo = iF.ToString();
            sTotal = iT.ToString();
            sError = "";
            return true;
        }

        public DataSet CargaDatosSQL(string sQl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        public Boolean ValidaRUC_ID(string sNumID, out string sPVError, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("PK_VALIDACIONES.P_VALIDA_IDENTIFICACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumID;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        public DataSet CargarRetenciones(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,
                                            string sCodigoMoneda, string sNumCompra, out string sPvError, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_COMPRAS.P_RECUPERA_RET_COMPRA", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigomoneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter(" PV_NUMERO_COMPRA ", OracleDbType.NVarchar2)).Value = sNumCompra;
            //comando.Parameters.Add(new OracleParameter("numerocomprobante", OracleDbType.NVarchar2)).Value = sNumComprobante;            
            //comando.Parameters.Add(new OracleParameter("numeroretencion", OracleDbType.NVarchar2)).Value = sNumRetencion;
            comando.Parameters.Add("C_RETENCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_RETENCION1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter3 = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(comando, out sError);

            sPvError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            //sPv_Error = paramter2.Value.ToString();
            return d;

        }

        public DataSet CargarNroDocumento(string sCodEmp, string sCodSucursal, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIDAD.P_OBTIENE_NRODOCUMENTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.NVarchar2, 20)).Value = sCodSucursal;
            myCMD.Parameters.Add("C_ESTAB_PUNTO_SECUENCIAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GeneraRetElec(string sNumRetencion, string sComFechaEmision, string sComNumero, out string sError)
        {//Generar Retencion Electronica
            OracleCommand myCMD = new OracleCommand("P_Retencion_Electronica", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_NumeroRetencion", OracleDbType.NVarchar2, 200)).Value = sNumRetencion;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaGenera", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sComFechaEmision).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_Com_Numero", OracleDbType.NVarchar2, 200)).Value = sComNumero;
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            //  sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        //29/08/2016
        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }
    }
}