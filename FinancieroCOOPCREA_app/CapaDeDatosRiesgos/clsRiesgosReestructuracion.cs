using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace CapaDeDatosRiesgos
{
    public class clsRiesgosReestructuracion : clsConectar
    {
        public clsRiesgosReestructuracion(objGeneral obj)
            : base(obj)
        { }

        //---09/01/2020
        //---Riesgos/Riesgos.aspx
        public DataSet CargarNivelesCombos(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_CONS_NIVEL_COMBOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //---09/01/2020
        //---Riesgos/Riesgos.aspx
        public DataSet DatosCombos(string sCodigoNivel, string sCodigoCombo,string sNumeroComboAnt,string sCodigoComboAnt, 
                                   out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_CONSULTA_COMBO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_NIVEL", OracleDbType.Decimal)).Value = sCodigoNivel;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_COMBO", OracleDbType.NVarchar2)).Value = sCodigoCombo;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_COMBO_ANT", OracleDbType.Decimal)).Value = sNumeroComboAnt;
            myCMD.Parameters.Add(new OracleParameter("PV_COD_COMBO_ANT", OracleDbType.NVarchar2)).Value = sCodigoComboAnt;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //---09/01/2020
        //---Riesgos/Riesgos.aspx
        public DataSet CosultaCalificacion(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_CONSULTA_CALIFICACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //---10/01/2020
        //---Riesgos/Riesgos.aspx
        public DataSet CosultaCalificacionImpacto(string sCodigoConfidencialidad,string sCodigoIntegridad,string sCodigoDisponibilidad, 
                                                  out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_CALIFICA_IMPACTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_CONFIDEN", OracleDbType.Decimal)).Value = sCodigoConfidencialidad;
            myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_INTEGRIDAD", OracleDbType.Decimal)).Value = sCodigoIntegridad;
            myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_DISPONIB", OracleDbType.Decimal)).Value = sCodigoDisponibilidad;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //---10/01/2020
        //---Riesgos/Riesgos.aspx
        public Boolean GrabarRiesgoReestructuracion(string sAccion, string sCodigoMacroProceso, string sCodigoProceso, string sCodigoFuncion, string sCodigoTipoR,
                                                    string sCodigoOrigenR, string sCodigoFactorR, string sEventoRiesgo, string sPosibleCausa, string sConsecuencia,
                                                    string sCodigoProbabilidad, string sCodigoImpacto, string sCodigoRiesgoInherente, string sFechaRiesgo,
                                                    string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminal,
                                                    string sInputNumeroRiesgo, string sCodigoSubOriR, string sOportunidadMejorar,

                                                    string sOportunidadRiesgo, string sNivel1Combo1, string sNivel1Combo2, string sNivel1Combo3, string sNivel1Combo4, string sNivel1Combo5,
                                                    string sNivel2Combo1, string sNivel2Combo2, string sNivel2Combo3, string sNivel2Combo4, string sNivel2Combo5,
                                                    string sNivel3Combo1, string sNivel3Combo2, string sNivel3Combo3, string sNivel3Combo4, string sNivel3Combo5,
                                                    string sNivel4Combo1, string sNivel4Combo2, string sNivel4Combo3, string sNivel4Combo4, string sNivel4Combo5,

                                                    string sValorActivosSegInfo, string sVulnerabilidadSegInfo, string sAmenazaSegInfo, string sCaliConfidencialidadInfo,
                                                    string sCaliIntegridadInfo, string sCaliDisponibilidadInfo, string sCodigoImpactoInfo, string sDescripcionImapactoIfno,

                                                    out string sOutPutNumeroRiesgo, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_GUARDAR_RIESGOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_macro_proceso", OracleDbType.Decimal)).Value = sCodigoMacroProceso;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_proceso", OracleDbType.Decimal)).Value = sCodigoProceso;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_funcion", OracleDbType.Decimal)).Value = sCodigoFuncion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_r", OracleDbType.Decimal)).Value = sCodigoTipoR;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_origen_r", OracleDbType.Decimal)).Value = sCodigoOrigenR;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_factor_r", OracleDbType.Decimal)).Value = sCodigoFactorR;
            myCMD.Parameters.Add(new OracleParameter("pv_evento_riesgo", OracleDbType.NVarchar2, 5000)).Value = sEventoRiesgo;
            myCMD.Parameters.Add(new OracleParameter("pv_posible_causa", OracleDbType.NVarchar2, 5000)).Value = sPosibleCausa;
            myCMD.Parameters.Add(new OracleParameter("pv_consecuencia", OracleDbType.NVarchar2, 5000)).Value = sConsecuencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_probabilidad", OracleDbType.Decimal)).Value = sCodigoProbabilidad;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_impacto", OracleDbType.Decimal)).Value = sCodigoImpacto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_riesgo_inherente", OracleDbType.Decimal)).Value = sCodigoRiesgoInherente;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_riesgo", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRiesgo).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sub_ori_r", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSubOriR, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pv_oportunidad_mejora", OracleDbType.NVarchar2)).Value = sOportunidadMejorar;

            //--nuevo
            myCMD.Parameters.Add(new OracleParameter("PV_OPORT_O_RIESGO", OracleDbType.NVarchar2)).Value = sOportunidadRiesgo;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL1_COMBO1", OracleDbType.NVarchar2)).Value = sNivel1Combo1;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL1_COMBO2", OracleDbType.NVarchar2)).Value = sNivel1Combo2;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL1_COMBO3", OracleDbType.NVarchar2)).Value = sNivel1Combo3;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL1_COMBO4", OracleDbType.NVarchar2)).Value = sNivel1Combo4;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL1_COMBO5", OracleDbType.NVarchar2)).Value = sNivel1Combo5;

            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL2_COMBO1", OracleDbType.NVarchar2)).Value = sNivel2Combo1;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL2_COMBO2", OracleDbType.NVarchar2)).Value = sNivel2Combo2;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL2_COMBO3", OracleDbType.NVarchar2)).Value = sNivel2Combo3;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL2_COMBO4", OracleDbType.NVarchar2)).Value = sNivel2Combo4;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL2_COMBO5", OracleDbType.NVarchar2)).Value = sNivel2Combo5;

            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL3_COMBO1", OracleDbType.NVarchar2)).Value = sNivel3Combo1;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL3_COMBO2", OracleDbType.NVarchar2)).Value = sNivel3Combo2;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL3_COMBO3", OracleDbType.NVarchar2)).Value = sNivel3Combo3;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL3_COMBO4", OracleDbType.NVarchar2)).Value = sNivel3Combo4;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL3_COMBO5", OracleDbType.NVarchar2)).Value = sNivel3Combo5;

            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL4_COMBO1", OracleDbType.NVarchar2)).Value = sNivel4Combo1;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL4_COMBO2", OracleDbType.NVarchar2)).Value = sNivel4Combo2;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL4_COMBO3", OracleDbType.NVarchar2)).Value = sNivel4Combo3;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL4_COMBO4", OracleDbType.NVarchar2)).Value = sNivel4Combo4;
            myCMD.Parameters.Add(new OracleParameter("PV_NIVEL4_COMBO5", OracleDbType.NVarchar2)).Value = sNivel4Combo5;

            myCMD.Parameters.Add(new OracleParameter("PV_VALORA_ACTIVO_SEG_INFO", OracleDbType.NVarchar2, 5000)).Value = sValorActivosSegInfo;
            myCMD.Parameters.Add(new OracleParameter("PV_VULNERAB_SEG_INFO", OracleDbType.NVarchar2, 5000)).Value = sVulnerabilidadSegInfo;
            myCMD.Parameters.Add(new OracleParameter("PV_AMENAZA_SEG_INFO", OracleDbType.NVarchar2, 5000)).Value = sAmenazaSegInfo;
            myCMD.Parameters.Add(new OracleParameter("PN_CALI_CONFIDEN_INFO", OracleDbType.Decimal)).Value = sCaliConfidencialidadInfo;
            myCMD.Parameters.Add(new OracleParameter("PN_CALI_INTEGRIDAD_INFO", OracleDbType.Decimal)).Value = sCaliIntegridadInfo;
            myCMD.Parameters.Add(new OracleParameter("PN_CALI_DISPONIB_INFO", OracleDbType.Decimal)).Value = sCaliDisponibilidadInfo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_IMPACTO_INFO", OracleDbType.Decimal)).Value = sCodigoImpactoInfo;
            myCMD.Parameters.Add(new OracleParameter("PV_DESC_IMPACTO_INFO", OracleDbType.NVarchar2, 5000)).Value = sDescripcionImapactoIfno;

            OracleParameter paramterNumRiesgo = myCMD.Parameters.Add("pn_numero_riesgo", OracleDbType.Decimal);
            paramterNumRiesgo.Direction = ParameterDirection.InputOutput;
            paramterNumRiesgo.Value = new OracleDecimal(Decimal.TryParse(sInputNumeroRiesgo, out sDecimal) ? sDecimal : 0);

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutNumeroRiesgo = paramterNumRiesgo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumRiesgo.Value.ToString();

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

        //---10/01/2020
        //---Riesgos/Riesgos.aspx
        public DataSet ConsultaRiesgos(string sFechaIncial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_CONSULTA_RIESGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //---13/01/2020
        //---Riesgos/AdminEventoRiesgo.aspx
        public DataSet ConsultaAnexos(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_CONS_ANEX_SEG_INFO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //***13/01/2020
        //****Riesgos/AdminEventoRiesgo.aspx
        public Boolean GuardarEnventoRiesgos(string sAccion, string sNumeroRiesgo, string sFechaAdminEvento, string sCodigoTipoControl,
                                             string sCodigoDocuControl, string sCodigoFrecuencia, string sCodigoRiesgoControl, string sValorRiesgoControl,
                                             string sEfectividadTipoControl, string sPorcentajeCalculo, string sCodigoRiesgoResidual, string sValorRiesgoResidual,
                                             string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminal,
                                             string sCaliAnexoControlSegInfo, string sInteresGanado, string sNumeroCreditos, string sValorPatrimonio, string sNumCreditosPromedio,
                                             string sEstimaPerdidaAfecPatri, string sEstimaPerdidaAfecEr, string sRequierePlanAccion,
                                             
                                             string sDescripcionTipoControl, string sDescripcionDocControl, string sDescripcionFrecuencia,
                                             string sDescripcionAnexoControl, string sCodigoEstrategia,

                                             out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sPvError = "";
            sError = "";
            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RIESGOS_NUEVO.P_GUARDAR_EVENTOS_RIESGOS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 10)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_RIESGO", OracleDbType.Decimal)).Value = sNumeroRiesgo;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_ADMIN_EVENTO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaAdminEvento).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_CONTROL", OracleDbType.Decimal)).Value = sCodigoTipoControl;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_DOCU_CONTROL", OracleDbType.Decimal)).Value = sCodigoDocuControl;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_FRECUENCIA", OracleDbType.Decimal)).Value = sCodigoFrecuencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_RIESGO_CONTROL", OracleDbType.Decimal)).Value = sCodigoRiesgoControl;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_RIESGO_CONTROL", OracleDbType.Decimal)).Value = sValorRiesgoControl;
            myCMD.Parameters.Add(new OracleParameter("PN_EFECTIVIDAD_TIPO_CONTROL", OracleDbType.Decimal)).Value = sEfectividadTipoControl;
            myCMD.Parameters.Add(new OracleParameter("PN_PORCENTAJE_CALCULO", OracleDbType.Decimal)).Value = sPorcentajeCalculo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_RIESGO_RESIDUAL", OracleDbType.Decimal)).Value = sCodigoRiesgoResidual;

            myCMD.Parameters.Add(new OracleParameter("pn_valor_riesgo_residual", OracleDbType.Decimal)).Value = sValorRiesgoResidual;

            myCMD.Parameters.Add(new OracleParameter("PN_COD_ANEX_CONT_SEG_INFO", OracleDbType.Decimal)).Value = sCaliAnexoControlSegInfo;
            myCMD.Parameters.Add(new OracleParameter("PN_INTERES_GANADO", OracleDbType.Decimal)).Value = sInteresGanado;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITOS", OracleDbType.Decimal)).Value = sNumeroCreditos;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_PATRIMONIO", OracleDbType.Decimal)).Value = sValorPatrimonio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CRED_PROMEDIO", OracleDbType.Decimal)).Value = sNumCreditosPromedio;
            myCMD.Parameters.Add(new OracleParameter("PN_ESTIMA_PERD_AFETA_PATRI", OracleDbType.Decimal)).Value = sEstimaPerdidaAfecPatri;
            myCMD.Parameters.Add(new OracleParameter("PN_ESTIMA_PERD_AFECTA_ER", OracleDbType.Decimal)).Value = sEstimaPerdidaAfecEr;
            myCMD.Parameters.Add(new OracleParameter("PV_REQUIERE_PLAN_ACCION", OracleDbType.NVarchar2)).Value = sRequierePlanAccion;

            myCMD.Parameters.Add(new OracleParameter("pv_descrip_tipo_control", OracleDbType.NVarchar2)).Value = sDescripcionTipoControl;
            myCMD.Parameters.Add(new OracleParameter("pv_descrip_doc_control", OracleDbType.NVarchar2)).Value = sDescripcionDocControl;
            myCMD.Parameters.Add(new OracleParameter("pv_descrip_frecuencia", OracleDbType.NVarchar2)).Value = sDescripcionFrecuencia;
            myCMD.Parameters.Add(new OracleParameter("pv_descrip_anexo_control", OracleDbType.NVarchar2)).Value = sDescripcionAnexoControl;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_estra_imp", OracleDbType.Decimal)).Value = sCodigoEstrategia;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPvError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            if (sPvError.Trim().Length != 0)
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

        //***13/01/2020
        //****Riesgos/AdminEventoRiesgo.aspx
        public DataSet DatosRiesgoAdmin(string sFechaIncial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_CONSULTA_RIESGO_ADMIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //***13/01/2020
        //****Riesgos/AdminEventoRiesgo.aspx
        public DataSet ListaRiesgoControl(string sCodigoProbabilidad, string sCodigoImpacto, string sCodTipoControl, string sCodDocuControl, string sCodFrecuencia, string sCodSegInformacion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_RIESGO_CONTROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PROBABILIDAD", OracleDbType.Decimal)).Value = sCodigoProbabilidad;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_IMPACTO", OracleDbType.Decimal)).Value = sCodigoImpacto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_CONTROL", OracleDbType.Decimal)).Value = sCodTipoControl;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_DOCU_CONTROL", OracleDbType.Decimal)).Value = sCodDocuControl;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_FRECUENCIA", OracleDbType.Decimal)).Value = sCodFrecuencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SEG_INFOR", OracleDbType.Decimal)).Value = sCodSegInformacion;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //***14/01/2020
        //****Riesgos/AdminEventoRiesgo.aspx
        public DataSet EstragiaImplementar(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_CONS_ESTRATEGIA_IMP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //***14/01/2020
        //****Riesgos/AdminEventoRiesgo.aspx
        public DataSet AdministracionRiesgosConsulta(string sFechaIncial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_CONSULTA_ADMIN_RIESGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //***15/01/2020
        //****Riesgos/AdminEventoRiesgo.aspx
        public DataSet AdministracionRiesgosConsultaExcel(string sFechaIncial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_CONSULTA_ADMIN_RIESGO_EXCEL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }


        //**14/01/2020
        //*******************Riesgos/Riesgos.aspx
        public DataSet DatosMapaCalorRes(string sCodigoUsuario, string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS_NUEVO.P_MAPA_CALOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }
    }
}
