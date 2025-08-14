using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using System.Data.OracleClient;
using Oracle.DataAccess.Client;
using Oracle;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;

namespace CapaDatosDAL
{
    public class clsConectar
    {
        protected OracleConnection cn;

        public clsConectar(string sUser, string sPass, string sHost)
        {
            cn = new OracleConnection("Data Source=" + sHost + "; User Id=" + sUser + "; Password=" + sPass + ";");
        }

        public clsConectar(objGeneral obj)
        {
            cn = new OracleConnection("Data Source=" + obj.SServidor + "; User Id=" + obj.SUser + "; Password=" + obj.SPassword + ";");
        }

        public DataSet DevolverDataSet(OracleCommand command, out string sError)
        {
            OracleDataAdapter da = new OracleDataAdapter(command);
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

        public DataSet DevolverDatasetFunciones(OracleCommand comando, out string sError)
        {
            DataSet dt = null;
            OracleDataReader rdr = null;
            try
            {
                cn.Open();
                rdr = comando.ExecuteReader();
                dt = new DataSet();
                dt.Tables.Add("Tabla");
                dt.Tables[0].Load(rdr);
                sError = "";
            }
            catch (Exception ex)
            {
                Trace.Write(ex.Message);
                sError = ex.Message;
            }
            finally
            {
                comando.Dispose();
                cn.Close();
            }
            return dt;
        }

        public Boolean GrabarActualizarEliminar(OracleCommand comando, out string sError)
        {
            Boolean ban;
            try
            {
                cn.Open();
                comando.ExecuteNonQuery();
                ban = true;
                sError = "";
            }
            catch (Exception ex)
            {
                Trace.Write(ex.Message);
                ban = false;
                sError = ex.Message;
            }
            finally
            {
                comando.Dispose();
                cn.Close();
            }
            return ban;
        }

        public Boolean GrabarActualizarEliminarTransaccion(OracleCommand comando, out string sError)
        {
            Boolean ban;
            try
            {
                comando.ExecuteNonQuery();
                ban = true;
                sError = "";
            }
            catch (Exception ex)
            {
                Trace.Write(ex.Message);
                ban = false;
                sError = ex.Message;
            }
            finally
            {
                comando.Dispose();
            }
            return ban;
        }

    }
}
