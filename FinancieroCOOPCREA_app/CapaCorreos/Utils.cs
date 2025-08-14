using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaCorreos
{
    public class Utils
    {
        public static DataTable excecuteQuery(string query, OracleConnection con)
        {
            try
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
                }
            }
            catch (OracleException ex)
            {
                return null;
            }
        }
    }
}
