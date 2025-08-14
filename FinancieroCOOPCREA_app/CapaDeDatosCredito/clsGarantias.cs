using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosScoringCrediticio;
using CapaDeDatosScoringCrediticio.Models;

namespace CapaDeDatosCredito
{
    public class clsGarantias : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly objGeneral credDB;

        public clsGarantias(objGeneral obj) : base(obj)
        {
            this.credDB = obj;
        }


        //---16/02-2018--
        //****~/Credito/listadogarantias.aspx
        public DataSet ListaTipoGarantias(string sNumeroCredito, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_LISTA_TIPO_GARANTIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        public Boolean GuardarGarantias(string sCodigoSocio, string sNumeroCredito, string codigoProducto,
                                        string sCodigoEmpresa, DataSet ds, string sFirmaConyugeGarante,
                                        string sCodigoUsuario, string sNombreMaquina, string tipoCodeudor, string codigoPersonaCodeudor, out string sPVError, out string sError)
        {
            log.Info($"DEBUG>>> GARANTES >>>CODIGO_SOCIO: {sCodigoSocio} >>>NUMERO_CREDITO: {sNumeroCredito} >>>PRODUCTO: {codigoProducto} \n");
            Boolean r = true;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sError = "";
            string sPrimeraVez = "S", sPrimeraVezGar = "S", sPrimeraVezGarRe = "S", sPrimeraVezGarPoli = "S", sPrimeraVezGarProd = "S", sPrimeraVezGarPren = "S";
            int aux = 1, aux1 = 1, aux2 = 1;

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)//****GUARDA LO DIFERENTES TIPOS DE GARANTIAS
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_GRABA_CRED_GARANTIAS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_tiga_codigo", OracleDbType.NVarchar2, 10)).Value = ds.Tables[0].Rows[i]["Pv_tiga_codigo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_primera_vez", OracleDbType.NVarchar2, 10)).Value = sPrimeraVez;
                myCMD.Parameters.Add(new OracleParameter("Pv_Firma_cony_socio", OracleDbType.NVarchar2, 100)).Value = sFirmaConyugeGarante;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2, 100)).Value = sNombreMaquina;

                myCMD.Parameters.Add(new OracleParameter("pv_tipo_codeudor", OracleDbType.NVarchar2, 100)).Value = tipoCodeudor;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_persona_codeudor", OracleDbType.Decimal)).Value = codigoPersonaCodeudor;

                OracleParameter paramter4 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter4.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                sPrimeraVez = "N";
            }

            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)//***GUARDA LOS GARANTES
            {
                #region consulta Scoring Creditcio del Garante
                //Se deshabilita consulta de scoring interno: 13/01/2025
                /*string codigoSocioGarante = ds.Tables[1].Rows[i]["Codigo_Socio_Garante"].ToString();
                string identificacionGarante = ds.Tables[1].Rows[i]["Numero_Id"].ToString();

                log.Info($"DEBUG>>> SOCIO_GARANTE: {codigoSocioGarante} >>>NUMERO_IDENTIFICACION: {identificacionGarante}\n");

                if (credDB == null)
                {
                    sError = "Error al obtener credenciales de base de datos para realizar analisis de Scoring Crediticio";
                    r = false;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                ScoringCrediticioSocio getScoring = new ScoringCrediticioSocio();
                ResultadoScoringCrediticio result = getScoring.ObtenerScoring(sCodigoSocio, identificacionGarante, sNombreMaquina, credDB, sNumeroCredito, "GAR", sCodigoUsuario, codigoSocioGarante, codigoProducto);

                if (result.codError == 0)
                {
                    log.Info($"DEBUG>>> RESULTADO SCORING GARANTE >>>CODIGO: {result.codError} >>>MENSAJE:{result.error}\n");
                }
                else
                {
                    log.Info($"DEBUG>>> RESULTADO SCORING GARANTE >>>CODIGO: {result.codError} >>>ERROR:{result.error}\n");
                    r = false;
                    sError = result.error;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }*/
                #endregion

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_GRABA_GAR_FIDUCIARIAS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio_garante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables[1].Rows[i]["Codigo_Socio_Garante"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Id_Garante", OracleDbType.NVarchar2, 200)).Value = ds.Tables[1].Rows[i]["Numero_Id"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables[1].Rows[i]["Codigo_Grupo"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2, 200)).Value = ds.Tables[1].Rows[i]["Estado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Credito", OracleDbType.NVarchar2, 200)).Value = ds.Tables[1].Rows[i]["Numero_Credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_gar", OracleDbType.Decimal)).Value = aux;
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_formaliza", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables[1].Rows[i]["Num_Formaliza"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pv_firma_conyuge", OracleDbType.NVarchar2, 200)).Value = ds.Tables[1].Rows[i]["Firma_Cony_Garante"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Estado_Cilvil_Garante", OracleDbType.NVarchar2, 200)).Value = ds.Tables[1].Rows[i]["Estado_Civil_Garante"].ToString();
                string codGaradic = ds.Tables[1].Rows[i]["codigo_gara_adicional"].ToString() != "" ? ds.Tables[1].Rows[i]["codigo_gara_adicional"].ToString() : null;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Gara_Adicional", OracleDbType.Decimal)).Value = codGaradic;
                myCMD.Parameters.Add(new OracleParameter("Pv_primera_vez", OracleDbType.NVarchar2, 10)).Value = sPrimeraVezGar;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_maquina", OracleDbType.NVarchar2, 100)).Value = sNombreMaquina;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                aux++;
                sPrimeraVezGar = "N";
            }

            for (int i = 0; i < ds.Tables[2].Rows.Count; i++)//****GUARDA LAS GARANTIAS HIPOTECARIAS
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_ACTUALIZA_GAR_REALES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Principal", OracleDbType.NVarchar2, 200)).Value = ds.Tables[2].Rows[i]["codigo_Principal"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Bien", OracleDbType.NVarchar2, 200)).Value = ds.Tables[2].Rows[i]["codigo_Bien"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Gara_Descrip", OracleDbType.NVarchar2, 200)).Value = ds.Tables[2].Rows[i]["descrip"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Gara_Avaluo", OracleDbType.NVarchar2, 200)).Value = ds.Tables[2].Rows[i]["avaluo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Gara_Fecha_Cons", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(ds.Tables[2].Rows[i]["fecha_cons"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("Pv_Gara_Fecha_Cad", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(ds.Tables[2].Rows[i]["fecha_cad"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("Pv_Num_Documento_Gara", OracleDbType.NVarchar2, 200)).Value = ds.Tables[2].Rows[i]["num_documento"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = ds.Tables[2].Rows[i]["num_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_APELLIDOS_DUENIO", OracleDbType.NVarchar2, 200)).Value = ds.Tables[2].Rows[i]["apellidos_duenio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES_DUENIO", OracleDbType.NVarchar2, 200)).Value = ds.Tables[2].Rows[i]["nombres_duenio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_NUM_ID", OracleDbType.NVarchar2, 200)).Value = ds.Tables[2].Rows[i]["num_id"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_NUM_ARCH", OracleDbType.NVarchar2, 200)).Value = ds.Tables[2].Rows[i]["num_arch"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_garR", OracleDbType.Decimal)).Value = aux1;
                myCMD.Parameters.Add(new OracleParameter("Pn_GARA_AVALUO_COMERCIAL", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables[2].Rows[i]["gara_avaluo_comercial"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_GARA_AVALUO_CATASTRAL", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables[2].Rows[i]["gara_avaluo_catastral"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PV_GARA_LUGAR_DIRECCION", OracleDbType.NVarchar2, 100)).Value = ds.Tables[2].Rows[i]["gara_lugar_direccion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2, 20)).Value = sPrimeraVezGarRe;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_maquina", OracleDbType.NVarchar2, 100)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_hipoteca", OracleDbType.NVarchar2, 5)).Value = ds.Tables[2].Rows[i]["tipo_hipoteca"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_VALOR_M2", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables[2].Rows[i]["valor_metro_cuadrado"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_ANIOS_CONSTRUCCION", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables[2].Rows[i]["anios_construccion"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_M2", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables[2].Rows[i]["total_metros_cuadrados"].ToString(), out sDecimal) ? sDecimal : 0);

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                aux1++;
                sPrimeraVezGarRe = "N";
            }


            for (int i = 0; i < ds.Tables[3].Rows.Count; i++)//****GUARDA LAS GARANTIAS CONTRA POLIZA
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_GRABA_GARANTIAS_POLIZAS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoPlazo", OracleDbType.Decimal)).Value = ds.Tables[3].Rows[i]["CODIGO_PLAZO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorGarantia", OracleDbType.Decimal)).Value = ds.Tables[3].Rows[i]["VALOR_GARANTIA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 500)).Value = ds.Tables[3].Rows[i]["OBSERVACIONES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_primera_vez", OracleDbType.NVarchar2, 200)).Value = sPrimeraVezGarPoli;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_maquina", OracleDbType.NVarchar2, 100)).Value = sNombreMaquina;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                sPrimeraVezGarPoli = "N";
            }

            for (int i = 0; i < ds.Tables[4].Rows.Count; i++)//****GUARDA LAS GARNTIAS PRODUCTOS DE CAPTACION
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_GRABA_GARANTIAS_CUENTAS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = ds.Tables[4].Rows[i]["CODIGO_PRODUCTO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCuenta", OracleDbType.Decimal)).Value = ds.Tables[4].Rows[i]["CUEN_NUMERO_CUENTA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorGarantia", OracleDbType.Decimal)).Value = ds.Tables[4].Rows[i]["VALOR_GARANTIA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 200)).Value = ds.Tables[4].Rows[i]["OBSERVACIONES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_num_formaliza", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_primera_vez", OracleDbType.NVarchar2, 200)).Value = sPrimeraVezGarProd;
                myCMD.Parameters.Add(new OracleParameter("pv_maquina", OracleDbType.NVarchar2, 100)).Value = sNombreMaquina;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                sPrimeraVezGarProd = "N";
            }

            for (int i = 0; i < ds.Tables[5].Rows.Count; i++)//****GUARDA LAS GARNTIAS PRENDARIAS
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_GRABA_GAR_PRENDARIAS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("Pv_descripcion_prenda", OracleDbType.NVarchar2, 1000)).Value = ds.Tables[5].Rows[i]["DESCRIPCION_PRENDA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_valor_avaluo", OracleDbType.Decimal)).Value = ds.Tables[5].Rows[i]["VALOR_AVALUO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_valor_comercial", OracleDbType.Decimal)).Value = ds.Tables[5].Rows[i]["VALOR_COMERCIAL"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_num_reg_propiedad", OracleDbType.NVarchar2, 200)).Value = ds.Tables[5].Rows[i]["NUM_REG_PROPIEDAD"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = ds.Tables[5].Rows[i]["OBSERVACIONES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_registro_propiedad", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables[5].Rows[i]["FECHA_REGISTRO_PROPIEDAD"].ToString()).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_apellidos_propietario", OracleDbType.NVarchar2, 200)).Value = ds.Tables[5].Rows[i]["APELLIDOS_PROPIETARIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_nombres_propietario", OracleDbType.NVarchar2, 200)).Value = ds.Tables[5].Rows[i]["NOMBRES_PROPIETARIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_cedula_ruc_propietario", OracleDbType.NVarchar2, 200)).Value = ds.Tables[5].Rows[i]["CEDULA_RUC_PROPIETARIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_num_registro", OracleDbType.Decimal)).Value = aux2;
                myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2, 200)).Value = sPrimeraVezGarPren;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_maquina", OracleDbType.NVarchar2, 100)).Value = sNombreMaquina;

                myCMD.Parameters.Add(new OracleParameter("pv_nombre_aseguradora", OracleDbType.NVarchar2, 200)).Value = ds.Tables[5].Rows[i]["NOMBRE_ASEGURADORA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_telefono_seguro", OracleDbType.NVarchar2, 50)).Value = ds.Tables[5].Rows[i]["TELEFONO_SEGURO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_ven_seguro", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables[5].Rows[i]["FECHA_VEN_SEGURO"].ToString()).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("pn_suma_asegurada", OracleDbType.Decimal)).Value = ds.Tables[5].Rows[i]["SUMA_ASEGURADA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_tipo_prenda", OracleDbType.Decimal)).Value = ds.Tables[5].Rows[i]["TIPO_PRENDA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_anio_fabricacion", OracleDbType.Decimal)).Value = ds.Tables[5].Rows[i]["ANIO_FABRICACION"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_obser_seguro", OracleDbType.Decimal)).Value = ds.Tables[5].Rows[i]["CODIGO_OBSER_SEGURO"].ToString();

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                aux2++;
                sPrimeraVezGarPren = "N";
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //---20/02-2018--
        //****~/Credito/listadogarantias.aspx
        public DataSet ListaSociosGrupoOrg(string sCodigoGrupo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_LISTA_SOCIOS_GRUPO_ORG", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---20/02-2018--
        //****~/Credito/listadogarantias.aspx
        public DataSet CargarDatosP_RECUPERA_GAR_FIDUCIARIAS(string sNumCredito, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_RECUPERA_GAR_FIDUCIARIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_GARANTIAS_FIDUCIARIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---20/02-2018--
        //****~/Credito/listadogarantias.aspx
        public Boolean GuardaGarantesSocio(DataTable dt, string sCodigoSocio, out string sPVError, out string sError)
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
                myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_INSERTA_GARANTES_DESDE_SOCIO";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio_gar", OracleDbType.Decimal, 100)).Value = dt.Rows[i]["Pn_Codigo_Socio_gar"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal, 100)).Value = sCodigoSocio;

                OracleParameter paramter4 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter4.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);

                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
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

        //---20/02-2018--
        //****~/Credito/listadogarantias.aspx
        public DataSet CargarDatosP_RECUPERA_SOCIOS_GARANTES(string sCodigoSocio, string sCodigoEmpresa, string sFiltro, string sCedula, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_RECUP_GARANTES_DEL_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro", OracleDbType.NVarchar2, 100)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro_Cedula", OracleDbType.NVarchar2, 100)).Value = sCedula;
            myCMD.Parameters.Add("C_RECUPERA_SOCIOS_GARANTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //---20/02-2018--
        //****~/Credito/listadogarantias.aspx
        public DataSet CargarDatosP_RECUPERA_GARANTIAS_REALES(string sCodigoSocio, string sNumCredito, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_RECUPERA_GARANTIAS_REALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_RECUPERA_GARANTIAS_REALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //---21/02-2018--
        //****~/Credito/listadogarantias.aspx
        public DataSet ListaPolizaSocios(string sCodigoSocios, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_CONSULTA_POLIZAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocios;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_polizas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---21/02-2018--
        //****~/Credito/listadogarantias.aspx
        public DataSet ListaGarantiasPoliza(string sCodigoEmpresa, string sNumeroCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_RECUPERA_GARANTIAS_POLIZAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_garantia_polizas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---21/02-2018--
        //****~/Credito/listadogarantias.aspx
        public DataSet ListaProdCaptaciones(string sCodigoSocio, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_LISTA_PROD_CAPTACIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CUENTA_VALOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---21/02-2018--
        //****~/Credito/listadogarantias.aspx
        public DataSet ListaGarCuentas(string sNumeroCredito, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_RECUPERA_GARANTIAS_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_RECUPERA_GAR_CAPTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---22/02-2018--
        //****~/Credito/listadogarantias.aspx
        public DataSet ListaGarantiasPrendarias(string sNumeroCredito, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_RECUPERA_GAR_PRENDARIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_RECUPERA_GARANTIAS_PREND", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //---22/02-2018--
        //****~/Credito/listadogarantias.aspx
        public Boolean FormalizarGarantias(string sNumeroCredito, string sCodigoUsuario, out string sNumeroFormaliza, out string sPVError, out string sError)
        {
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_FORMALIZA_GARANTIAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal, 100)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterNumFormaliza = myCMD.Parameters.Add("Pn_num_formaliza", OracleDbType.Decimal);
            paramterNumFormaliza.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;


            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumeroFormaliza = paramterNumFormaliza.ToString();
            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //---23/02-2018--
        //****~/Credito/PopupCreditosGarantizados.aspx
        public DataSet BuscaCredGarantiasPropGaran(string sCodigoEmpresa, string sIdentificacion, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_BUSCA_CRED_PROP_Y_GARANT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2, 200)).Value = sIdentificacion;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CREDITOS_PROPIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CREDITOS_GARANTIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---23/02-2018--
        //****~/Credito/PopupCreditosGarantizados.aspx
        public DataSet BuscaCredGarantiasPropGaranHipo(string sCodigoEmpresa, string sCodigoSocio, string sNumeroIdentificacion, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_BUSCA_CRED_GARANT_HIPOTECA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Num_ident_propietario", OracleDbType.NVarchar2, 200)).Value = sNumeroIdentificacion;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CREDITOS_PROPIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CREDITOS_GARANTIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---23/02-2018--
        //****~/Credito/PopupCreditosGarantizados.aspx
        public DataSet BuscaCredGarantiasPropGaranPren(string sCodigoEmpresa, string sCodigoSocio, string sNumeroIdentificacion, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_BUSCA_CRED_GARANT_PRENDARIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Num_ident_propietario", OracleDbType.NVarchar2, 200)).Value = sNumeroIdentificacion;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CREDITOS_PROPIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CREDITOS_GARANTIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---23/02-2018--
        //****~/Credito/PopupCreditosGarantizados.aspx
        public DataSet BuscaCredGarantiasPropGaranPoli(string sCodigoEmpresa, string sCodigoSocio, string sCodigoPlazo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_BUSCA_CRED_GARANT_POLIZAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CREDITOS_PROPIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CREDITOS_GARANTIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---23/02-2018--
        //****~/Credito/SolicitudCredito.aspx
        public DataSet ConsultaFormalizacion(string sNumeroCredito, string sCodigoUsuario, string sCodigoEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_CONSULTA_FORMALIZACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //---24/04/2018--
        //****~/Credito/listadogarantias.aspx
        public Boolean EliminarFormalizacion(string sNumeroCredito, string sCodigoUsuario, out string sNumeroFormaliza, out string sPVError, out string sError)
        {
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_ELIMINA_FORMALIZA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal, 100)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterNumFormaliza = myCMD.Parameters.Add("Pn_num_formaliza", OracleDbType.Decimal);
            paramterNumFormaliza.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;


            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumeroFormaliza = paramterNumFormaliza.ToString();
            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //****31/05/2019**
        //****Credito/AutorizacionGarantiasReales.aspx
        public DataSet ListaHipotecasAutoriza(string sCodigoEmpresa, string sTipoConsulta, string sFechaIcial, string sFechaFinal, string sCodigoSocioIncial,
                                      string sCodigoSocioFinal, string sNumeroCredito, string sApellidosDueno, string sNombresDueno, out string sPV_Error, out string sError)
        {
            Decimal sDecimal;

            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_CONSULTA_HIPOTECAS_AUTORIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 100)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIcial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_socio_inicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioIncial, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_socio_final", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioFinal, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumeroCredito, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pv_apellidos_duenio", OracleDbType.NVarchar2, 200)).Value = sApellidosDueno;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_duenio", OracleDbType.NVarchar2, 200)).Value = sNombresDueno;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //---20/02-2018--
        //****~/Credito/listadogarantias.aspx
        public Boolean GuardaGarantiasRealesCalificacion(string sCodigoUsuairo, string sCodigoEmpresa, string sCodigoSucursal,
                                                         string sNombreMaquina, DataTable dt, out string sPVError, out string sError)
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
                myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_GUARDA_GARANT_REALES_CALI";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_num_registro"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_numero_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_num_id", OracleDbType.NVarchar2, 100)).Value = dt.Rows[i]["pv_num_id"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuairo;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 5)).Value = dt.Rows[i]["pv_estado"].ToString();

                OracleParameter paramter4 = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramter4.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);

                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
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

        //****02/03/2020**
        //****Credito/datosgarante.aspx
        public DataSet MensajesGarantes(string sCodigoEmpresa, string sCodigoSocio, string sCedula, string sMensajesInput,
                                        out string sMesajesOUT, out string sContinua, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_MUESTRA_MENSAJES_GARANTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.NVarchar2)).Value = sCedula;

            OracleParameter paramterMensajes = myCMD.Parameters.Add("Pv_mensajeria", OracleDbType.NVarchar2, 5000);
            paramterMensajes.Direction = ParameterDirection.InputOutput;
            paramterMensajes.Value = sMensajesInput;

            OracleParameter paramterContinua = myCMD.Parameters.Add("Pv_continua", OracleDbType.NVarchar2, 5000);
            paramterContinua.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMesajesOUT = paramterMensajes.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensajes.Value.ToString();
            sContinua = paramterContinua.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterContinua.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //****27/02/2024**
        //****Credito/SolicitudCredito.aspx

        public DataSet ConsultaPosibleCodeudor(string codigoPersona, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_CONSULTA_CODEUDOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_persona", OracleDbType.Varchar2)).Value = codigoPersona;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ComprobarCodeudor(string numCredito, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_CONSULTA_TIENE_CODEUDOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = numCredito;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }
        public DataSet ComprobarRepresentante(string codPersona, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_CONSULTA_REPRESENTANTE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PERSONA", OracleDbType.Decimal)).Value = codPersona;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public Boolean InsertaCodeudorCred(string numCredito, string codigoPersona, string codigoEmpresa, string codigoAgencia, string codigoUsuario,
                                            string fechaRegistro, string nombreMaquina, out string sPV_Error, out string sError)
        {
            Boolean r = false;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPV_Error = "";
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_GARANTIAS_CREDITOS.P_INSERTA_CODEUDORES_CREDITOS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = numCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_persona", OracleDbType.Decimal)).Value = codigoPersona;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_fecha_registro", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaRegistro).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.Varchar2)).Value = nombreMaquina;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }



    }
}
