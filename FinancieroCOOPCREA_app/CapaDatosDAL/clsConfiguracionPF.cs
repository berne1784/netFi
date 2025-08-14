using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Data;
using System.Diagnostics;

namespace CapaDatosDAL
{
    public class clsConfiguracionPF : clsConectar
    {
        public clsConfiguracionPF(objGeneral obj)
            : base(obj)
        { }

        //---14/10/2020--
        //---Configuraciones/ConfParametrosPF.aspx
        public DataSet ListaConsultasParam(string sCodigoEmpresa, string sCodigoUsuario, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_CONSULTA_PARAM_PF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //---14/10/2020
        //---Configuraciones/ConfParametrosPF.aspx
        public Boolean GuardarParametrosPF(string sCodigoEmpresa, string sCodigoUsuario, DataTable dt, out string sPvError, out string sError)
        {
            sPvError = ""; 
            sError = "";

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            Boolean r = true;

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_PARAMETRIZACION.P_GRABAR_PARAM_PF";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.NVarchar2)).Value = "S";
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_rango", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_rango_inicial", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_rango_final", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vigencia_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime("01/01/1900").ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vigencia_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime("01/01/1900").ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_dias_int_ini", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_dias_int_fin", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_tasa", OracleDbType.Decimal)).Value = "0";

                OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans1;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_PARAMETRIZACION.P_GRABAR_PARAM_PF";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.NVarchar2)).Value = "N";
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_rango", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_RANGO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_rango_inicial", OracleDbType.Decimal)).Value = dt.Rows[i]["RANGO_INICIAL"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_rango_final", OracleDbType.Decimal)).Value = dt.Rows[i]["RANGO_FINAL"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vigencia_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["FECHA_VIGENCIA_INICIAL"].ToString()).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vigencia_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["FECHA_VIGENCIA_FINAL"].ToString()).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pn_dias_int_ini", OracleDbType.Decimal)).Value = dt.Rows[i]["DIAS_INT_INI"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_dias_int_fin", OracleDbType.Decimal)).Value = dt.Rows[i]["DIAS_INT_FIN"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_tasa", OracleDbType.Decimal)).Value = dt.Rows[i]["TASA"].ToString();

                    OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                    if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myTrans1.Commit();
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

                sPvError = "Exception: " + ex.Message + "Linea: " + linea;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }
    }
}
