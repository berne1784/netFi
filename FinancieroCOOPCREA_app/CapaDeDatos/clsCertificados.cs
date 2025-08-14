using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using System.IO.Packaging;
using System.Data.SqlClient;

namespace CapaDeDatos
{
    public class clsCertificados : clsConectar
    {
        public clsCertificados(objGeneral obj)
            : base(obj)
        { }


        public Boolean GrabarCertificadoLargoPlazo(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda,
                                                    string sCodigoActFinan, string sCodigoProductoCert, string sCodigoTipoCliente, string sCodigoSocio,
                                                    string sCodigoProducto, string sNumCuenta, string sCodigoUsuario, string sCapital, string sDiasPlazo,
                                                    string sTazaInt, string sTasaInteresParametro, string sTieneRet, string sRenovacion, string sFormaPago,
                                                    string sHost, string sUsuario_asesor, string sPorcentajeImpRenta, string sCodigoException,
                                                    string sObservacionesException, string sTipoPoliza, string sPolizaRenovada, DataTable dtBen, DataTable dtPolizas,
                                                    string sCodigoPlazoInput, string sNumeroCertificadoInput, string stipoBeneficiario, string sClasePoliza, string sEstado,
                                                    out string sDevCodigoPlazo, out string sDevNumCert, out string sOUTLicitud, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFinan;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProductoCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCapital, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = sDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTazaInt, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pn_tasa_int_parametro", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTasaInteresParametro, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100)).Value = sTieneRet;
            myCMD.Parameters.Add(new OracleParameter("Pv_renovacion", OracleDbType.NVarchar2, 100)).Value = sRenovacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 100)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario_asesor", OracleDbType.Decimal)).Value = sUsuario_asesor;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_beneficiario", OracleDbType.Decimal)).Value = stipoBeneficiario;
            //cambios
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_excepcion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoException, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones_excepcion", OracleDbType.NVarchar2)).Value = sObservacionesException;

            myCMD.Parameters.Add(new OracleParameter("Pn_tipo_poliza", OracleDbType.Decimal)).Value = sTipoPoliza;
            myCMD.Parameters.Add(new OracleParameter("pn_poliza_renovada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPolizaRenovada, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Codigo_Plazo", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = new OracleDecimal(Decimal.TryParse(sCodigoPlazoInput, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_numero_certificado", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.InputOutput;
            paramter2.Value = new OracleDecimal(Decimal.TryParse(sNumeroCertificadoInput, out sDecimal) ? sDecimal : 0);

            OracleParameter paramterLicitud = myCMD.Parameters.Add("pv_licitud", OracleDbType.NVarchar2, 20);
            paramterLicitud.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sDevCodigoPlazo = Convert.ToString(paramter1.Value);

            sDevNumCert = Convert.ToString(paramter2.Value);
            sOUTLicitud = paramterLicitud.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterLicitud.Value.ToString();
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtBen != null)
                    for (int i = 0; i < dtBen.Rows.Count; i++)
                    {
                        if (dtBen.Rows[i]["nombres"].ToString().Trim().Length == 0 && dtBen.Rows[i]["cedula"].ToString().Trim().Length == 0 &&
                                    dtBen.Rows[i]["parentesco"].ToString().Trim().Length == 0 &&
                                    dtBen.Rows[i]["cod_parentesco"].ToString().Trim().Length == 0)
                        { }
                        else
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_GRABA_BENEFICIARIOS";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sDevCodigoPlazo;
                            myCMD.Parameters.Add(new OracleParameter("Pv_nombres", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["nombres"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["cedula"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Parentesco", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["parentesco"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Parentesco", OracleDbType.Decimal)).Value = dtBen.Rows[i]["cod_parentesco"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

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


                if (dtPolizas != null)
                {
                    for (int i = 0; i < dtPolizas.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_GRABA_POLIZAS_RENOVA";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PLAZO", OracleDbType.Decimal)).Value = sDevCodigoPlazo;
                        myCMD.Parameters.Add(new OracleParameter("PN_POLIZA_RENOVADA", OracleDbType.Decimal)).Value = dtPolizas.Rows[i]["PN_POLIZA_RENOVADA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PN_CAPITAL_POLIZA_RENOVA", OracleDbType.Decimal)).Value = dtPolizas.Rows[i]["PN_CAPITAL_POLIZA_RENOVA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PN_TIPO_RENOVACION", OracleDbType.Decimal)).Value = sTipoPoliza;
                        myCMD.Parameters.Add(new OracleParameter("PV_CLASE_POLIZA", OracleDbType.NVarchar2)).Value = sClasePoliza;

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

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_TABLA_PAGOS_INTERES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sDevCodigoPlazo;
                myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

                paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                if (sClasePoliza == "D")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_CONFIRMAR_NEGAR_DPF_DESMA";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_plazo", OracleDbType.Decimal)).Value = sCodigoPlazoInput;
                    myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObservacionesException;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sHost;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 10)).Value = sEstado;

                    paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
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

                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public Boolean GrabarActualizarCertificado(string sNumCertificado, string sNumDocumento, string sCodigoAgencia, string sCodigoUsuario,
                                                    out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_REASIGNA_DOCUMENTO";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCertificado", OracleDbType.Decimal)).Value = sNumCertificado;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroDocumentoNuevo", OracleDbType.Decimal)).Value = sNumDocumento;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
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

        public DataSet CargarP_DOCUMENTOS(string sCodigoEmpresa, string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_DOCUMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add("C_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarListaCertificados(string sCodigoEmpresa, string sCodigoSocio,string sClasePoliza, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_LISTA_CERTIFICADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;
            
            myCMD.Parameters.Add("C_LISTA_CERTIFICADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarCertificado(string sCodigoEmpresa, string sCodigoPlazo, string sClasePoliza, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_BUSCA_CERTIFICADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

            myCMD.Parameters.Add("C_BUSCA_CERTIFICADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_BENEFICIARIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_EXCEPCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarDatosCession(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoPlazo,
                                            string sTipoComprador, string sCodigoSocio, string sNombres, string sIdIdentificacion,
                                            string sNumCuenta, string sCodigoUsuario, string sDirecion, string sTelefono, string sFecha,
                                            out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_CESION_CERTIFICADO";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoComprador", OracleDbType.NVarchar2, 100)).Value = sTipoComprador;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_nombres", OracleDbType.NVarchar2, 100)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 100)).Value = sIdIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_Direccion", OracleDbType.NVarchar2, 100)).Value = sDirecion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2, 100)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaVenta", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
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
        public DataSet CargarCertificadoCesion(string sCodigoEmpresa, string sCodigoPlazo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_BUSCA_CESION_CERTIFICADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add("C_BUSCA_CTA_CESION_CERT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CESION_CERT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet PorcentajeImpRenta(string sCodigoEmpresa,string sClasePoliza, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_PORCENTAJE_IMP_RENTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

            myCMD.Parameters.Add("C_PORCENTAJE_IMP_RENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet CargarDatosImprimeComRetencion(string sCodSucrsal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_certificado_deposito.p_imprime_ret_pf", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodSucrsal;
            myCMD.Parameters.Add("c_lista_ret_pf", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }


        public Boolean GuardarRetencionPF(string sCodPlazo, string sNumPago, string sNumAuto, string sNumCompro, string sCodUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_certificado_deposito.p_graba_ret_pf";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PLAZO", OracleDbType.Decimal)).Value = sCodPlazo;
            myCMD.Parameters.Add(new OracleParameter("PN_NRO_PAGO", OracleDbType.Decimal)).Value = sNumPago;
            myCMD.Parameters.Add(new OracleParameter("PV_NRO_AUTORIZACION", OracleDbType.NVarchar2, 200)).Value = sNumAuto;
            myCMD.Parameters.Add(new OracleParameter("PV_NRO_COMPROBANTE", OracleDbType.NVarchar2, 200)).Value = sNumCompro;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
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

        public string MensajesSocios(string sCodigoEmpresa, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_MENSAJES_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dd = DevolverDataSet(myCMD, out sError);

            return Convert.ToString(paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString());
        }

        public DataSet BuscaMoviPlazoFijo(string sCodigoEmpresa, string sCodPlazo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_BUSCA_MOVIMIENTO_PF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodPlazo;
            myCMD.Parameters.Add("C_BUSCA_MOVIMIENTO_PF", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean ActualizarRenovacionAutomatica(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoUsuario, string sCodigoPlazo,
                                                    string sRenovacionAutomatica, string sRenovacionAutomaticaDes, string sCodigoSocio, string sAumDisCapital, string sCapital,
                                                    string sAumDisDias, string sDias,
                                                    out string sPVError, out string sError, out string sMensaje)
        {

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_PLAZO_FIJO_RENOVACION.P_GRABAR_PLAZO_FIJO_CONDICIONES";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            /* myCMD.Parameters.Add(new OracleParameter("Pv_Renovacion_Automatica", OracleDbType.NVarchar2)).Value = sRenovacionAutomatica;
             myCMD.Parameters.Add(new OracleParameter("Pv_Renovacion_Automatica_Des", OracleDbType.NVarchar2)).Value = sRenovacionAutomaticaDes;*/

            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_renov_valor", OracleDbType.NVarchar2)).Value = sAumDisCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_valor", OracleDbType.Decimal)).Value = sCapital;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_renov_dias", OracleDbType.NVarchar2)).Value = sAumDisDias;
            myCMD.Parameters.Add(new OracleParameter("Pn_dias_plazo", OracleDbType.Decimal)).Value = sDias;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_nro_mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter3.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sMensaje = Convert.ToString(paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString()); //paramter5.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter5.Value.ToString();
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();


            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            //return r;
            if (r == true)
            {

                cn.Open();
                OracleTransaction myTrans2;
                OracleCommand myCMD2 = new OracleCommand();
                myTrans2 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
                myCMD2.Transaction = myTrans2;
                myCMD2.Connection = cn;
                myCMD2.CommandText = "PK_PLAZO_FIJO_RENOVACION.P_GRABAR_PLAZO_FIJO_RENOVACIONES";
                myCMD2.CommandType = CommandType.StoredProcedure;
                myCMD2.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
                myCMD2.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD2.Parameters.Add(new OracleParameter("Pv_renovacion_automatica", OracleDbType.NVarchar2)).Value = sRenovacionAutomatica;
                myCMD2.Parameters.Add(new OracleParameter("Pv_renovacion_capital_interes", OracleDbType.NVarchar2)).Value = sRenovacionAutomaticaDes;
                OracleParameter paramter4 = myCMD2.Parameters.Add("Pv_nro_mensaje", OracleDbType.NVarchar2, 5000);
                paramter4.Direction = ParameterDirection.Output;
                OracleParameter paramter5 = myCMD2.Parameters.Add("Pv_mensaje Pv_nro_mensaje", OracleDbType.NVarchar2, 5000);
                paramter5.Direction = ParameterDirection.Output;

                OracleParameter paramter6 = myCMD2.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
                paramter6.Direction = ParameterDirection.Output;
                Boolean r2 = GrabarActualizarEliminarTransaccion(myCMD2, out sError);


                sPVError = paramter6.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter6.Value.ToString();


                if (r2 && sPVError.Trim().Length == 0)
                {
                    myTrans2.Commit();
                }
                else
                {
                    myTrans2.Rollback();
                }
                cn.Close();
                return r2;
            }


            else
            {
                sMensaje = null;
                return false;
            }
        }


        public Boolean verificarCesionUsuarioRol (string codigoUsuario,string codigoSocio,string empresa, string codigoSucursal,out string mensajeError, out string sError, out string mensaje)
        {
            mensajeError = "";
            mensaje = "";
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_VERIFICA_CESION_CERTIFICADO_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = empresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output; 
            OracleParameter paramter2 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            if (sError.Trim().Length > 0)
            {
                return r;
            }
            mensajeError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            mensaje = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return r;

        }
    }
}
