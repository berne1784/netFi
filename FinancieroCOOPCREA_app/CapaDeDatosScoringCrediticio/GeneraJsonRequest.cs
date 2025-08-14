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

namespace CapaDeDatosScoringCrediticio
{
    public class GeneraJsonRequest //: clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        protected OracleConnection cn;

        public GeneraJsonRequest(objGeneral obj)//: base(obj)
        {
            cn = new OracleConnection("Data Source=" + obj.SServidor + "; User Id=" + obj.SUser + "; Password=" + obj.SPassword + ";");
        }

        //--Metodo que obtiene el JSON
        public string GetJsonFromDatabase(string codigoSocio, out string sError)
        {
            sError = string.Empty;

            cn.Open();
            log.Info($"CONEXIÓN BD. ESTATUS: {cn.State} \n");
            try
            {
                //--Obtiene datos de Equifax 360
                DataSet dataSetInfo360 = InfoEquifax360(codigoSocio, out string error1);
                //log.Info($"Size dataSetInfo360: {dataSetInfo360.Tables[0].Rows.Count} \n");
                if (error1.Trim().Length != 0)
                {
                    cn.Close();
                }

                //--Obtiene datos del Socio
                DataSet dataSetInfoSocio = InfoSocioModelo(codigoSocio, out string error2);
                //log.Info($"Size dataSetInfoSocio: {dataSetInfo360.Tables[0].Rows.Count} \n");
                if (error1.Trim().Length != 0)
                {
                    cn.Close();
                }

                // Manejo de errores
                if (!string.IsNullOrEmpty(error1))
                    sError += $"Error en DataSetInfo360: {error1}\n";
                if (!string.IsNullOrEmpty(error2))
                    sError += $"Error en DataSetInfoSocio: {error2}\n";

                if (string.IsNullOrEmpty(sError) && dataSetInfo360 != null && dataSetInfoSocio != null)
                {
                    var jsonObject = JsonHelper.ConvertDataSetsToJson(dataSetInfo360, dataSetInfoSocio);
                    cn.Close(); //Cerramos la conexion
                    log.Info($"CONEXIÓN BD. ESTATUS: {cn.State} \n");
                    return jsonObject.ToString();
                }

                log.Info($"ERROR>>> CONEXIÓN BD. ESTATUS: {cn.State} \n");
                return null;
            }

            catch (Exception ex)
            {
                cn.Close(); //Cerramos la conexion
                log.Info($"EXCEPTION>>> CONEXIÓN BD. ESTATUS: {cn.State} \n");

                //sError = ex.Message;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sError = "Exception: " + ex.ToString() + "Linea: " + linea;
                return null;
            }
        }

        //--Se obtiene información de Equifax 360
        public DataSet InfoEquifax360(string codigoSocio, out string sError)
        {
            DataSet info = null;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_EQUIFAX360,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":CODIGO_SOCIO", OracleDbType.NVarchar2, codigoSocio, ParameterDirection.Input);

                info = this.DevolverDataSetModel(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (info.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontro información de equifax360 para el socio.";
                    }
                }

                return info;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();


                sError = "Exception: " + ex.ToString() + "Linea: " + linea;
                return info;
            }
        }

        //--Se obtiene los datos del Socio
        public DataSet InfoSocioModelo(string codigoSocio, out string sError)
        {
            DataSet ds = null;

            try
            {
                OracleCommand myCMD = new OracleCommand()
                {
                    Connection = cn,
                    CommandText = Querys.SQL_SOCIOS,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":CODIGO_SOCIO", codigoSocio);

                ds = this.DevolverDataSetModel(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontro información del socio.";
                    }
                }

                return ds;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();


                sError = "Exception: " + ex.ToString() + "Linea: " + linea;
                return ds;
            }
        }

        public DataSet DevolverDataSetModel(OracleCommand command, out string sError)
        {
            OracleDataAdapter da = new OracleDataAdapter(command);
            DataSet ds = null;

            try
            {
                //cn.Open();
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
            }

            return ds;
        }
    }
}
