using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosTarjetasCredito
{
    public class clsProceduresConfBatch : clsConectar
    {
        public clsProceduresConfBatch(objGeneral obj) : base(obj)
        {
        }

        public DataSet GetCronProducto(int codigoBatchId, out string sError)
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"select * from coopcrea.conf_cron_batch where codigo_batch_id = :codigo_batch_id",

                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_batch_id", OracleDbType.Decimal, codigoBatchId, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontraron el cron para el id " + codigoBatchId + ".";
                    }
                }

                return ds;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return ds;
            }
        }

        public DataSet GetConfBatchProducto(int codigoBatchId, int codigoCabeceraBatch, out string sError)
        {
            DataSet ds = new DataSet();
            sError = "";

            try
            {
                cn.Open();

                // Configuración del comando: Datos Cabecera
                DataSet dsCab = new DataSet();
                using (OracleCommand myCMD = new OracleCommand())
                {
                    myCMD.Connection = cn;
                    myCMD.CommandText = @"select * from coopcrea.conf_batch_cabecera where codigo_batch_id = :codigo_batch_id and fhasta > sysdate";
                    myCMD.CommandType = CommandType.Text;
                    myCMD.BindByName = true;

                    // Parámetro
                    myCMD.Parameters.Add(new OracleParameter(":codigo_batch_id", OracleDbType.Decimal)
                    {
                        Value = codigoBatchId,
                        Direction = ParameterDirection.Input
                    });

                    // Llenar el DataSet usando un OracleDataAdapter
                    using (OracleDataAdapter adapter = new OracleDataAdapter(myCMD))
                    {
                        adapter.Fill(dsCab);
                    }
                }

                // Validar si el DataSet tiene datos
                if (dsCab.Tables.Count == 0 || dsCab.Tables[0].Rows.Count == 0)
                {
                    sError = $"No se encontraron registros de CABECERA para el id {codigoBatchId}.";
                }

                // Configuración del comando: Datos Detalle
                DataSet dsDet = new DataSet();
                using (OracleCommand myCMD = new OracleCommand())
                {
                    myCMD.Connection = cn;
                    myCMD.CommandText = @"select * from coopcrea.conf_batch_detalle where codigo_batch_cabecera  = :codigo_batch_cabecera and fhasta > sysdate";
                    myCMD.CommandType = CommandType.Text;
                    myCMD.BindByName = true;

                    // Parámetro
                    myCMD.Parameters.Add(new OracleParameter(":codigo_batch_cabecera", OracleDbType.Decimal)
                    {
                        Value = codigoCabeceraBatch,
                        Direction = ParameterDirection.Input
                    });

                    // Llenar el DataSet usando un OracleDataAdapter
                    using (OracleDataAdapter adapter = new OracleDataAdapter(myCMD))
                    {
                        adapter.Fill(dsDet);
                    }
                }

                // Validar si el DataSet tiene datos
                if (dsDet.Tables.Count == 0 || dsDet.Tables[0].Rows.Count == 0)
                {
                    sError += $" No se encontraron registros de DETALLE para la cabecera {codigoCabeceraBatch}.";
                }

                // Agregar las tablas de dsCab y dsDet al DataSet principal con nombres únicos
                ds.Tables.Add(dsCab.Tables[0].Copy()); // Copiar la tabla de dsCab
                ds.Tables[0].TableName = "Cabecera";  // Asignar un nombre único

                ds.Tables.Add(dsDet.Tables[0].Copy()); // Copiar la tabla de dsDet
                ds.Tables[1].TableName = "Detalle";    // Asignar un nombre único

                return ds;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return ds;
            }
            finally
            {
                // Asegurarse de cerrar la conexión
                if (cn.State == ConnectionState.Open)
                {
                    cn.Close();
                }
            }
        }
    }
}
