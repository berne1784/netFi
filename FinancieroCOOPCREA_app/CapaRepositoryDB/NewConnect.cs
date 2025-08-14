using CapaDatosObjetos;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaRepositoryDB
{
    public class NewConnect
    {
        protected OracleConnection cn;

        public NewConnect(string sUser, string sPass, string sHost)
        {
            //cn = new OracleConnection("Data Source=" + sHost + "; User Id=" + sUser + "; Password=" + sPass + ";");
            string conStringClean = Encryption.getConString();
            cn = new OracleConnection(conStringClean);
        }

        public NewConnect(objGeneral obj)
        {
            //cn = new OracleConnection("Data Source=" + obj.SServidor + "; User Id=" + obj.SUser + "; Password=" + obj.SPassword + ";");
            string conStringClean = Encryption.getConString();
            cn = new OracleConnection(conStringClean);
        }

        public static DataTable excecuteQuery(string query, OracleConnection con)
        {

            OracleCommand command = new OracleCommand(query, con);
            con.Open();

            OracleDataReader reader = command.ExecuteReader();

            try
            {
                var dataTable = new DataTable();
                dataTable.Load(reader);
                return dataTable;
            }
            catch (OracleException ex)
            {
                return null;
            }
            finally
            {
                reader.Close();
                con.Close();
            }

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
                comando.ExecuteNonQuery();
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
