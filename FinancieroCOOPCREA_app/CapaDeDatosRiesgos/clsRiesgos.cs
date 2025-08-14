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
    public class clsRiesgos : clsConectar
    {
        public clsRiesgos(objGeneral obj)
            : base(obj)
        { }


        public DataSet cargarMacroProceso(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_MACRO_PROCESO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);            
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public DataSet cargarTipoRiesgo(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_TIPO_RIESGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public DataSet cargarFactorRiesgo(string sDescripcion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_FACTOR_RIESGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2)).Value = sDescripcion;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }


        //**21/08/2018
        //*******************Riesgos/Riesgos.aspx
        public Boolean GrabarRiesgo(string sAccion, string sCodigoMacroProceso, string sCodigoProceso, string sCodigoFuncion, string sCodigoTipoR,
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
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_GUARDAR_RIESGOS", cn);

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

        //**21/08/2018
        //*******************Riesgos/Riesgos.aspx
        public DataSet ListaRiesgos(string sCodigoUsuario, string sFechaIncial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_PARA_ADMIN_EVENTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**23/08/2018
        //*******************Riesgos/Riesgos.aspx
        public Boolean GrabarFactorRiesgo(string sAccion, string sCodigoUsuario, string sInputCodigo,string sDescripcion,string sEstado, out string sOutCodigo,out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_MANT_FACTOR_RIESGO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_codigo", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = new OracleDecimal(Decimal.TryParse(sInputCodigo, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_descripcion", OracleDbType.NVarchar2, 1000)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2, 10)).Value = sEstado;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutCodigo = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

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


        //**23/08/2018
        //*******************Riesgos/MantenimientoFactoreRiesgo.aspx
        public DataSet ConsultaFactoresRiesgo(string sTipoConsulta, string sFiltro, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_FACT_RIESGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 5)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**26/09/2018
        //*******************Riesgos/Riesgos.aspx
        public DataSet ConsultaProceso(string sCodigoMacroProceso, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_PROCESO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MACRO_PROCESO", OracleDbType.Decimal)).Value = sCodigoMacroProceso;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**26/09/2018
        //*******************Riesgos/Riesgos.aspx
        public DataSet ConsultaFuciones(string sCodigoProceso, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_FUNCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PROCESO", OracleDbType.Decimal)).Value = sCodigoProceso;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**26/09/2018
        //*******************Riesgos/Riesgos.aspx
        public DataSet ConsultaTipoRiesgo(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_TIPO_RIESGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**26/09/2018
        //*******************Riesgos/Riesgos.aspx
        public DataSet ConsultaOrigenRiesgo(string sCodigoTipoRiesgo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_ORIGEN_RIESGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_R", OracleDbType.Decimal)).Value = sCodigoTipoRiesgo;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**26/09/2018
        //*******************Riesgos/Riesgos.aspx
        public DataSet ConsultaProbabilidad(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_PROBABILIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**26/09/2018
        //*******************Riesgos/Riesgos.aspx
        public DataSet ConsultaImpacto(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_IMPACTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**26/09/2018
        //*******************Riesgos/Riesgos.aspx
        public DataSet RiesgoInherente(string sCodigoProbabilidad, string sCodigoImpacto, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_RIESGO_INHERENTE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PROBABILIDAD", OracleDbType.Decimal)).Value = sCodigoProbabilidad;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_IMPACTO", OracleDbType.Decimal)).Value = sCodigoImpacto;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**27/09/2018
        //***********************AdminEventoRiesgo.aspx
        public DataSet ListaTipoControl(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONS_TIPO_CONTROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public DataSet ListaDocControl(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONS_DOCU_CONTROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public DataSet ListaFrecuencia(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_FRECUENCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public DataSet ListaRiesgoControl(string sCodTipoControl, string sCodDocuControl, string sCodFrecuencia, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_RIESGO_CONTROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_CONTROL", OracleDbType.Decimal)).Value = sCodTipoControl;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_DOCU_CONTROL", OracleDbType.Decimal)).Value = sCodDocuControl;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_FRECUENCIA", OracleDbType.Decimal)).Value = sCodFrecuencia;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public DataSet ListaRiesgoResidual(string sRiesgoResidual, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_RIESGO_RESIDUAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("PN_RIESGO_RESIDUAL", OracleDbType.Decimal)).Value = sRiesgoResidual;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public Boolean GuardaEmpSocioVinculado(string sAccion, string sCodigoUsuario, string sCodigoSocio, string sCodigoEmpresa,
                                               string sCodigoSucursal, string sCodigoAgencia, string sNombreMaquina, string sObservacion, DataTable dt,
                                               string sCedulaEmpleado, string sTipoCargo, string sVinculado, string sVinculacionNuevo,
                                               string tieneCupoCredInd, string valorCupoCredInd, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sPvError = "";
            sError = "";

            if (sVinculado == "S" && sVinculacionNuevo == "S")
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 10)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 13)).Value = sCedulaEmpleado;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = Convert.ToDecimal(0);
                myCMD.Parameters.Add(new OracleParameter("pn_tipo_cargo", OracleDbType.Decimal)).Value = sTipoCargo;

                myCMD.Parameters.Add(new OracleParameter("pv_tiene_cupoCred_Ind", OracleDbType.NVarchar2)).Value = tieneCupoCredInd;
                myCMD.Parameters.Add(new OracleParameter("pn_ValorCupoCred_ind", OracleDbType.Decimal)).Value = valorCupoCredInd;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPvError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);
                if (!r || sPvError.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_VINCULADOS.P_MANT_VINCULADOS_EMPL_FINAN";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                myCMD.Parameters.Add(new OracleParameter("Pv_CedulaEmpl", OracleDbType.NVarchar2, 10)).Value = dt.Rows[i]["cedula_empleado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Nombre_Empl", OracleDbType.NVarchar2, 60)).Value = dt.Rows[i]["nombre_empleado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Parentesco", OracleDbType.Decimal)).Value = dt.Rows[i]["codigo_parentesco"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_NombreFamEmpl", OracleDbType.NVarchar2, 60)).Value = dt.Rows[i]["nom_familiar_empl"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_CedulaFamEmpl", OracleDbType.NVarchar2, 13)).Value = dt.Rows[i]["ced_familiar_empl"].ToString();

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 1000)).Value = sObservacion;

                OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPvError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                if (!r || sPvError.Trim().Length != 0 || sError.Trim().Length != 0)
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

        public Boolean EliminaEmpSocioVinculado(string sAccion, string sCodigoUsuario, string sCedEmpleado, string sNombEmpleado, string codigoParentesco, string sParentesEmpleado,
                                                string sNombFamEmpleado, string sCedFamEmpleado, string sCodigoSocio, string sCodigoEmpresa,
                                                string sCodigoSucursal, string sCodigoAgencia, string sNombreMaquina, string sObservaciones, out string sPvError, out string sError)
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
            myCMD.CommandText = "PK_VINCULADOS.P_MANT_VINCULADOS_EMPL_FINAN";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 10)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("Pv_CedulaEmpl", OracleDbType.NVarchar2, 10)).Value = sCedEmpleado;
            myCMD.Parameters.Add(new OracleParameter("Pv_Nombre_Empl", OracleDbType.NVarchar2, 60)).Value = sNombEmpleado;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Parentesco", OracleDbType.Decimal)).Value = codigoParentesco;
            myCMD.Parameters.Add(new OracleParameter("Pv_NombreFamEmpl", OracleDbType.NVarchar2, 60)).Value = sNombFamEmpleado;
            myCMD.Parameters.Add(new OracleParameter("Pv_CedulaFamEmpl", OracleDbType.NVarchar2, 13)).Value = sCedFamEmpleado;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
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
        public DataSet ConsultaVinculadosEmpl(string sTipoConsulta, string sCedulaEmpleado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VINCULADOS.P_CONSULTA_VINCULADOS_EMPL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_cedulaEmpl", OracleDbType.NVarchar2, 10)).Value = sCedulaEmpleado;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public DataSet ConsultaVinculadosUser(string sTipoConsulta, string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VINCULADOS.P_CONSULTA_VINCULA_USUARIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.NVarchar2, 10)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        public Boolean GuardarUsuariosVinculados(string sAccion, string sCodigoUsuario, DataTable dt, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sPvError = "";
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 10)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["codigo_socio"].ToString());
                myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 13)).Value = dt.Rows[i]["mcli_numero_id"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = Convert.ToDecimal(0);
                myCMD.Parameters.Add(new OracleParameter("pn_tipo_cargo", OracleDbType.Decimal)).Value = dt.Rows[i]["tipo_cargo"].ToString();

                myCMD.Parameters.Add(new OracleParameter("pv_tiene_cupoCred_Ind", OracleDbType.NVarchar2)).Value = dt.Rows[i]["tiene_cupoCred_Ind"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_ValorCupoCred_ind", OracleDbType.Decimal)).Value = dt.Rows[i]["ValorCupoCred_ind"].ToString();

                OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPvError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                if (!r || sPvError.Trim().Length != 0 || sError.Trim().Length != 0)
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

        public Boolean EliminaUsuariosVinculados(string sAccion, string sCodigoUsuario, string sCodSocio, string sCedSocio, string sCodUsuario, string sTipoCargo, string tieneCupoCredInd, string valorCupoCredInd, out string sPvError, out string sError)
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
            myCMD.CommandText = "PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_RI";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 10)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodSocio);
            myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 60)).Value = sCedSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = Convert.ToDecimal(0);
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_cargo", OracleDbType.Decimal)).Value = sTipoCargo;

            myCMD.Parameters.Add(new OracleParameter("pv_tiene_cupoCred_Ind", OracleDbType.NVarchar2)).Value = tieneCupoCredInd;
            myCMD.Parameters.Add(new OracleParameter("pn_ValorCupoCred_ind", OracleDbType.Decimal)).Value = valorCupoCredInd;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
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

        //***04/10/2018
        //****Riesgos/AdminEventoRiesgo.aspx
        public Boolean GuardarEnventoRiesgos(string sAccion, string sNumeroRiesgo, string sFechaAdminEvento, string sCodigoTipoControl, 
                                             string sCodigoDocuControl,string sCodigoFrecuencia, string sCodigoRiesgoControl, string sValorRiesgoControl, 
                                             string sEfectividadTipoControl,string sPorcentajeCalculo, string sCodigoRiesgoResidual, string sValorRiesgoResidual, 
                                             string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,string sCodigoTerminal, 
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
            myCMD.CommandText = "PK_RIESGOS.P_GUARDAR_EVENTO_RIESGOS";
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

        public DataSet DatosRiesgoAdmin(string sFechaIncial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_RIESGO_ADMIN", cn);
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

        //**14/12/2018
        //*******************Riesgos/Riesgos.aspx
        public DataSet ConsultaSubOrigenRiesgo(string sCodigoOrigenRiesgo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_CONSULTA_SUB_ORIGEN_RIESGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ORIGEN_R", OracleDbType.Decimal)).Value = sCodigoOrigenRiesgo;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**14/12/2018
        //*******************Riesgos/Riesgos.aspx
        public DataSet DatosMapaCalor(string sCodigoUsuario, string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RIESGOS.P_MAPA_CALOR", cn);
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

        //***28/10/2019
        //****Riesgos/CupoCreditoUsuariosVinculados.aspx
        public Boolean GuardarVinculadosCupos(string sAccion, string sCodigoUsuario, string sValorCupo, string sNombreMaquina, string sCodigoSucursal, string codigoUsuSesion, out string sPvError, out string sError)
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
            myCMD.CommandText = "PK_VINCULADOS.P_MANT_USUARIO_VINCULADO_CUPOS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 100)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cupo", OracleDbType.Decimal)).Value = sValorCupo;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_sesion", OracleDbType.Decimal)).Value = codigoUsuSesion;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPvError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        //***28/10/2019
        //****Riesgos/CupoCreditoUsuariosVinculados.aspx
        public DataSet ListaCuposUsuarios(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VINCULADOS.P_CONSULTA_VINCULA_CUPOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
                      
            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //***28/10/2019
        //****Riesgos/CupoCreditoUsuariosVinculados.aspx
        public DataSet ListaUsuario(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VINCULADOS.P_LISTA_USUARIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //***15/06/2020
        //****Riesgos/RiesgoGenerarToken.aspx
        public DataSet BuscarSocioVinculado(string sTipoBusqueda, string sCodigoSocio, string sCondicion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VINCULADOS.P_BUSCA_SOCIOS_VINCULADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 100)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal, 100)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_condicion", OracleDbType.NVarchar2, 100)).Value = sCondicion;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //***15/06/2020
        //****Riesgos/RiesgoGenerarToken.aspx
        public Boolean GenerarToken(string sCodigoSocio, string sMensaje, string sCodigoUsuario, string sCodigoSucursal, string sCodigoAgencia, 
                                    string sCodigoMaquina, out string sPvError, out string sError)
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
            myCMD.CommandText = "PK_VINCULADOS.P_GENERA_TOKEN";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_mensaje", OracleDbType.NVarchar2, 200)).Value = sMensaje;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPvError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        //***15/06/2020
        //****Riesgos/RiesgoGenerarToken.aspx
        public DataSet BuscaDatosSocio(string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VINCULADOS.P_DATOS_SOCIO_VINCULADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.NVarchar2, 100)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //***10/04/2023
        //****Riesgos/ViculacionEmpleadoSocio.aspx
        public Boolean actualizaCupoVinculados(string accion, string codigoUsuario, string codigoSocio, string tieneCupoCredInd, string valorCupoCredInd, out string sPvError, out string sError)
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
            myCMD.CommandText = "PK_VINCULADOS.P_ACT_CUPOCRED_VINCULADO_RI";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_tiene_cupoCred_Ind", OracleDbType.NVarchar2)).Value = tieneCupoCredInd;
            myCMD.Parameters.Add(new OracleParameter("pn_ValorCupoCred_ind", OracleDbType.Decimal)).Value = valorCupoCredInd;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPvError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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
    }
}
