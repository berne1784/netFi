using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;
using System.Data;

namespace CapaWebServicesEQUIFAX
{
    public class clsProcedimientosEquifax : clsConectar
    {
        public clsProcedimientosEquifax(objGeneral obj) : base(obj) { }

        //***20/08/2018
        //****Credito/SolicitudCredito.aspx
        public DataSet DatosUsuarioContrasenaEquifax(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_DATOS_EQUIFAX_COOP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //***20/08/2018
        //****Credito/SolicitudCredito.aspx
        public Boolean GuardarDatosCaliEquifax(string sNumeroCredito, string sCaliRiegoTitular, string sCaliRiegoConyuge, 
                                               string sCompromisoCentRiesgo, string sCaliRiesgoGarante, string sCaliRiesgoGaraCony,
                                               string sCompromisoCentRiesgoGara, string sCodigoUsuario, string sCodigoEmpresa, 
                                               string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminal,
                                               out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_GUARDA_CALI_EQUIFAX", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_titular", OracleDbType.Decimal)).Value = sCaliRiegoTitular;
            myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_cony_titular", OracleDbType.Decimal)).Value = sCaliRiegoConyuge;
            myCMD.Parameters.Add(new OracleParameter("pn_comp_central_titular", OracleDbType.Decimal)).Value = sCompromisoCentRiesgo;
            myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_gara", OracleDbType.Decimal)).Value = sCaliRiesgoGarante;
            myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_cony_gara", OracleDbType.Decimal)).Value = sCaliRiesgoGaraCony;
            myCMD.Parameters.Add(new OracleParameter("pn_comp_central_garante", OracleDbType.Decimal)).Value = sCompromisoCentRiesgoGara;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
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


        //***23/08/2018
        //****Credito/SolicitudCredito.aspx
        public DataSet EquifaxTipoCredito(string sCodigoProducto, string sCodigoGrupo, string sCodigoSocio,string sNumeroCredito, 
                                          out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_EQUIFAX_DATOS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_DATOS_TIP_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_GARANTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***20/10/2021
        //****Credito/SolicitudCredito.aspx
        public DataSet _verificaConsulta(string sCodigoSocio, out string sConsultaEquifax, out string sScoreSocio, out string sScoreConyuge, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_EQUIFAX_CONSULTA_SCORE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            OracleParameter parameterConsultaEqui = myCMD.Parameters.Add("pv_consulta_equi", OracleDbType.NVarchar2, 20);
            parameterConsultaEqui.Direction = ParameterDirection.Output;

            OracleParameter paramterScoreSocio = myCMD.Parameters.Add("pn_score_socio", OracleDbType.Decimal);
            paramterScoreSocio.Direction = ParameterDirection.Output;

            OracleParameter paramterScoreConyuge = myCMD.Parameters.Add("pn_score_conyuge", OracleDbType.Decimal);
            paramterScoreConyuge.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sConsultaEquifax = parameterConsultaEqui.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterConsultaEqui.Value.ToString();
            sScoreSocio = paramterScoreSocio.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterScoreSocio.Value.ToString();
            sScoreConyuge = paramterScoreConyuge.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterScoreConyuge.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***20/10/2021
        //****Credito/SolicitudCredito.aspx
        public Boolean _guardaConsultaEquifax(string sNumeroCredito, string sCodigoSocio, string sScoreSocio,
                                               string sScoreConyuge, string sCodigoUsuario, string sCodigoEmpresa,
                                               string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminal,
                                              string sPlataforma, string sResultado, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_GUARDA_CONSULTA_EQUIFAX", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_score_socio", OracleDbType.Decimal)).Value = sScoreSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_score_conyuge", OracleDbType.Decimal)).Value = sScoreConyuge;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("pv_plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("pv_resultado", OracleDbType.NVarchar2, 5000)).Value = sResultado;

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
    }
}
