using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosSqlServer
{
    //--Autor: Walter Acevedo
    //--Fecha: 21/11/2023
    public class clsSqlServerConexionBase
    {
        protected SqlConnection cn;

        public clsSqlServerConexionBase(string sUser, string sPass, string sHost)
        {
            cn = new SqlConnection("Data Source=" + sHost + "; User ID=" + sUser + "; Password=" + sPass + ";");
        }

        public clsSqlServerConexionBase(clsSqlServerVarSession obj)
        {
            cn = new SqlConnection("Data Source=" + obj.serverSql + "; User ID=" + obj.userSql + "; Password=" + obj.passwordSql + ";");
        }

        public DataSet DevolverDataSet(SqlCommand command, out string sError)
        {
            SqlDataAdapter da = new SqlDataAdapter(command);
            DataSet ds = null;

            try
            {
                cn.Open();
                ds = new DataSet();
                da.Fill(ds);
                sError = "";
            }
            catch (Exception ex)
            {
                Trace.Write(ex.Message);
                sError = ex.Message;
            }
            finally
            {
                da.Dispose();
                cn.Close();
                cn.Dispose();
            }

            return ds;
        }
    }
}
