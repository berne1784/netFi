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
    public class clsConfiguracionAHP : clsConectar
    {
        public clsConfiguracionAHP(objGeneral obj)
            : base(obj)
        { }

        //---03/12/2020--
        //---Configuraciones/ConfParametrosAHP.aspx
        public DataSet ListaConsultasParamAHP(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoAhorro, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_CONSULTA_PARAM_AHP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AHORRO", OracleDbType.Decimal)).Value  = sCodigoAhorro;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONSULTA_AHORRO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //---03/12/2020
        //---Configuraciones/ConfParametrosAHP.aspx
        public Boolean GuardarParametrosAHP(string sCodigoEmpresa, String sCodigoUsuario, DataTable dt, out string sPvError, out string sError)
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
                //myCMD = new OracleCommand();
                //myCMD.Transaction = myTrans1;
                //myCMD.Connection = cn;
                //myCMD.CommandText = "PK_PARAMETRIZACION.P_GRABAR_PARAM_AHP";
                //myCMD.CommandType = CommandType.StoredProcedure;

                //myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                //myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                //myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.NVarchar2)).Value = "S";
                //myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ahorro_prog", OracleDbType.Decimal)).Value = "0";
                //myCMD.Parameters.Add(new OracleParameter("Pv_nombre_producto", OracleDbType.NVarchar2, 5000)).Value = ".";
                //myCMD.Parameters.Add(new OracleParameter("Pn_valor_rango_ini", OracleDbType.Decimal)).Value = "0";
                //myCMD.Parameters.Add(new OracleParameter("Pn_valor_rango_fin", OracleDbType.Decimal)).Value = "0";
                //myCMD.Parameters.Add(new OracleParameter("Pn_plazo_dias_ini", OracleDbType.Decimal)).Value = "0";
                //myCMD.Parameters.Add(new OracleParameter("Pn_plazo_dias_fin", OracleDbType.Decimal)).Value = "0";
                //myCMD.Parameters.Add(new OracleParameter("Pn_tasa_interes", OracleDbType.Decimal)).Value = "0";
                //myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vigencia_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime("01/01/1900").ToString("dd/MM/yyyy")));
                //myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vigencia_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime("01/01/1900").ToString("dd/MM/yyyy")));


                //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                //paramter2.Direction = ParameterDirection.Output;

                //r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                //sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                //if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
                //{
                //    myTrans1.Rollback();
                //    cn.Close();
                //    return r;
                //}


                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans1;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_PARAMETRIZACION.P_GRABAR_PARAM_AHP";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("PV_PRIMERA_VEZ", OracleDbType.NVarchar2)).Value = "N";
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ahorro_prog", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_AHORRO_PROG"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_nombre_producto", OracleDbType.NVarchar2, 5000)).Value = dt.Rows[i]["NOMBRE_PRODUCTO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor_rango_ini", OracleDbType.Decimal)).Value = dt.Rows[i]["VALOR_RANGO_INI"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor_rango_fin", OracleDbType.Decimal)).Value = dt.Rows[i]["VALOR_RANGO_FIN"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_plazo_dias_ini", OracleDbType.Decimal)).Value = dt.Rows[i]["PLAZO_DIAS_INI"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_plazo_dias_fin", OracleDbType.Decimal)).Value = dt.Rows[i]["PLAZO_DIAS_FIN"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_tasa_interes", OracleDbType.Decimal)).Value = dt.Rows[i]["TASA_INTERES"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vigencia_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["FECHA_VIGENCIA_INICIAL"].ToString()).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vigencia_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["FECHA_VIGENCIA_FINAL"].ToString()).ToString("dd/MM/yyyy")));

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
