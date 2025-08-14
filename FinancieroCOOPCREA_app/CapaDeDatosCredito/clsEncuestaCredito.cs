using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace CapaDeDatosCredito
{
    public class clsEncuestaCredito : clsConectar
    {
        public clsEncuestaCredito(objGeneral obj)
            : base(obj)
        { }


        public DataSet ListaBandejasCreditoLiq(string sCodEmpresa, string sCodUsuario, string sEstadoVisualiza, string sFechaInicial, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ENCUESTAS.P_CONSULTA_CREDITOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_visualiza", OracleDbType.NVarchar2, 10)).Value = sEstadoVisualiza;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONS_CRED_LIQUIDADOS ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListadoPreguntas(string sCodParam, string sCodPregunta, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ENCUESTAS.P_CONSULTA_PREGUNTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_param_encuesta", OracleDbType.Decimal)).Value = sCodParam;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_pregunta", OracleDbType.Decimal)).Value = sCodPregunta;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter p1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            p1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = p1.Value.ToString().ToUpper().Equals("NULL") ? "" : p1.Value.ToString();

            return dt;
        }

        public DataSet BuscaNumeroPreguntas(string sCodigoEncuesta, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ENCUESTAS.p_num_preguntas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_encuesta", OracleDbType.Decimal)).Value = sCodigoEncuesta;

            myCMD.Parameters.Add("c_consulta ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter p1 = myCMD.Parameters.Add("pv_error ", OracleDbType.NVarchar2, 5000);
            p1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = p1.Value.ToString().ToUpper().Equals("NULL") ? "" : p1.Value.ToString();

            return dt;
        }


        public DataSet ListarEncuestas(string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ENCUESTAS.P_CONSULTA_ENCUESTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter p1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            p1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = p1.Value.ToString().ToUpper().Equals("NULL") ? "" : p1.Value.ToString();

            return dt;
        }

        public DataSet ListarDetalleEncuestas(string sCodParamEnc, string sNumEncuesta, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ENCUESTAS.P_DETALLE_ENCUESTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_param_encuesta", OracleDbType.Decimal)).Value = sCodParamEnc;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_encuesta", OracleDbType.Decimal)).Value = sNumEncuesta;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter p1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            p1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = p1.Value.ToString().ToUpper().Equals("NULL") ? "" : p1.Value.ToString();

            return dt;
        }

        public DataSet ListarTelefonos(string sCodSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ENCUESTAS.P_RECUPERA_TELEFONOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;

            myCMD.Parameters.Add("C_TELEFONOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter p1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            p1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = p1.Value.ToString().ToUpper().Equals("NULL") ? "" : p1.Value.ToString();

            return dt;
        }

        public bool GrabarEncuesta(string sAccion, 
                                   string sPrimeraVez, string sInNumEncuesta, out string sOutNumEncuesta, string sNumCred, string sCodParamEncuesta, string sCodPregunta,
                                   string sCodElemento, string sCodUsuario, string sCodEmpresa, string sCodSucursal, string sCodAgencia,
                                   string sCodTerminal, string sObservaciones, string sCodSocio, string sInfoAdicional, string sEstado,            
            out string sPVError, out string sError)
        {
            bool r = false;
            cn.Open();

            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ENCUESTAS.P_GRABA_ENCUESTA", cn);

            myCMD.Transaction = myTrans;

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2)).Value = sPrimeraVez;

            OracleParameter parameter1 = myCMD.Parameters.Add("pn_numero_encuesta", OracleDbType.Decimal);
            parameter1.Direction = ParameterDirection.InputOutput;
            parameter1.Value = sInNumEncuesta;
            
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_param_encuesta", OracleDbType.Decimal)).Value = sCodParamEncuesta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_pregunta", OracleDbType.Decimal)).Value = sCodPregunta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_elemento", OracleDbType.Decimal)).Value = sCodElemento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_INFORMAC_ADIC", OracleDbType.NVarchar2, 200)).Value = sInfoAdicional;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutNumEncuesta = Convert.ToString(parameter1.Value);
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sPVError.Length != 0 || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public DataSet ListaTipoEncuentas(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ENCUESTAS.P_ENCUESTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            
            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter p1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            p1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = p1.Value.ToString().ToUpper().Equals("NULL") ? "" : p1.Value.ToString();

            return dt;
        }
    }
}
