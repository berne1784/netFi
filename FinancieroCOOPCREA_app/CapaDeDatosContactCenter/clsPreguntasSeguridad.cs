using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosContactCenter
{
    public class clsPreguntasSeguridad : clsConectar
    {

        public clsPreguntasSeguridad(objGeneral obj)
           : base(obj)
        { }

        public DataSet ListaPreguntasSeguridad(string sTipoPersona, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("coopcrea.PK_CONTACT_CENTER.p_listar_preguntas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_tipo_persona", OracleDbType.Decimal, 10)).Value = Convert.ToDecimal(sTipoPersona);

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public DataSet historialRespuestas(string sTipoPersona, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("coopcrea.PK_CONTACT_CENTER.p_historial_respuestas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_tipo_persona", OracleDbType.Decimal, 10)).Value = Convert.ToDecimal(sTipoPersona);

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public DataSet obtenerPersona(string sIdSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("coopcrea.PK_CONTACT_CENTER.p_info_socio_p", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_id_socio", OracleDbType.NVarchar2, 25)).Value = sIdSocio;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public Boolean guardarRespuestasSeguridad(string sRespuesta, string sRespuestaIngresada, string scodigoSocio, string sidPregunta, int sCorrecto, int sIncorrecto, string scodigoUsuario, out string sPVError, out string sError)
        {
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;

            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            OracleCommand myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "COOPCREA.PK_CONTACT_CENTER.P_GUARDAR_RESPUESTA";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_respuesta", OracleDbType.NVarchar2)).Value = sRespuesta;
            myCMD.Parameters.Add(new OracleParameter("pv_ingresoresp", OracleDbType.NVarchar2)).Value = sRespuestaIngresada;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoSocio", OracleDbType.Decimal)).Value = scodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_Idpregunta", OracleDbType.Decimal)).Value = sidPregunta;
            myCMD.Parameters.Add(new OracleParameter("pn_correcto", OracleDbType.Decimal)).Value = sCorrecto;
            myCMD.Parameters.Add(new OracleParameter("pn_incorrecto", OracleDbType.Decimal)).Value = sIncorrecto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoUsuario", OracleDbType.Decimal)).Value = scodigoUsuario;


            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            myTrans.Commit();
            cn.Close();
            return r;
        }

        public Boolean guardarUsuarioRestringido(string scodigoSocio, string scodigoUsuario, out string sPVError, out string sError)
        {
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;

            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            OracleCommand myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "COOPCREA.PK_CONTACT_CENTER.P_GUARDAR_RESTRINGIDO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigoSocio", OracleDbType.Decimal)).Value = scodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoUsuario", OracleDbType.Decimal)).Value = scodigoUsuario;


            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            myTrans.Commit();
            cn.Close();
            return r;
        }


        public void obtenerMensaje(string sCodigoSocio, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("coopcrea.PK_CONTACT_CENTER.p_contarDias_Restringido", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigoSocio", OracleDbType.NVarchar2, 25)).Value = sCodigoSocio;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 500);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensaje = Convert.ToString(paramterMensaje.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMensaje.Value);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);
        }

        public DataSet obtenerPreguntaSINO(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("coopcrea.PK_CONTACT_CENTER_ALEATORIAS.p_preguntas_aleatorias", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public string obtenerRespuestaSINO(string nombreProcedimiento, string idPregunta, string sCodigoSocio, out string sPVError, out string sError)
        {
            string sRespuesta; 

            OracleCommand myCMD = new OracleCommand(nombreProcedimiento, cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_id_pregunta", OracleDbType.Decimal, 25)).Value = idPregunta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_Socio", OracleDbType.NVarchar2, 25)).Value = sCodigoSocio;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 10);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sRespuesta = Convert.ToString(paramterMensaje.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMensaje.Value);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return sRespuesta;
        }

        public Boolean guardarRespuestasSINO(string sidPregunta,string scodigoSocio, string respuestaI, string respuestaG, string scodigoUsuario, out string sPVError, out string sError)
        {
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;

            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            OracleCommand myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "COOPCREA.PK_CONTACT_CENTER_ALEATORIAS.P_GUARDAR_RESPUESTASINO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_Idpregunta", OracleDbType.Decimal)).Value = sidPregunta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoSocio", OracleDbType.Decimal)).Value = scodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_respuestaI", OracleDbType.NVarchar2)).Value = respuestaI;
            myCMD.Parameters.Add(new OracleParameter("pv_respuestaG", OracleDbType.NVarchar2)).Value = respuestaG;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoUsuario", OracleDbType.Decimal)).Value = scodigoUsuario;


            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            myTrans.Commit();
            cn.Close();
            return r;
        }


        public Boolean guardarHistorial(string scodigoSocio, string respuestaP, string respuestaS, string scodigoUsuario, out string sPVError, out string sError)
        {
            Boolean r = false;
            cn.Open();

            OracleTransaction myTrans;

            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            OracleCommand myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "COOPCREA.PK_CONTACT_CENTER.P_GUARDAR_HISTORIAL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigoSocio", OracleDbType.Decimal)).Value = scodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_respuestaI", OracleDbType.NVarchar2)).Value = respuestaP;
            myCMD.Parameters.Add(new OracleParameter("pv_respuestaG", OracleDbType.NVarchar2)).Value = respuestaS;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoUsuario", OracleDbType.Decimal)).Value = scodigoUsuario;


            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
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
