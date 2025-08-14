using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCommons.Models;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosCommons
{
    public class ProcedimientosCommons : clsConectar
    {
        public ProcedimientosCommons(objGeneral obj) : base(obj) { }

        //--Se obtiene credenciales para consumir API Scoring
        public CredencialesProducto GetCredencialesProducto(int ambiente, int producto, out string sError)
        {
            CredencialesProducto credenciales = null;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = QueryCommons.SQL_CREDENCIALES_PRODUCTO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":PRODUCTO", OracleDbType.Decimal, producto, ParameterDirection.Input);
                myCMD.Parameters.Add(":AMBIENTE", OracleDbType.Decimal, ambiente, ParameterDirection.Input);

                DataSet info = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (info.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontro parametrización de credenciales para el producto " + producto + ".";
                    }
                    else
                    {
                        credenciales = new CredencialesProducto()
                        {
                            Descripcion = info.Tables[0].Rows[0]["DESCRIPCION"].ToString(),
                            Url = info.Tables[0].Rows[0]["URL"].ToString(),
                            Usuario = info.Tables[0].Rows[0]["USUARIO"].ToString(),
                            Clave = info.Tables[0].Rows[0]["CONTRASENA"].ToString(),
                            Ambiente = int.Parse(info.Tables[0].Rows[0]["AMBIENTE"].ToString()),
                            IdProducto = info.Tables[0].Rows[0]["ID_PRODUCTO"].ToString()
                        };
                    }
                }

                return credenciales;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();


                sError = "Exception: " + ex.ToString() + "Linea: " + linea;
                return credenciales;
            }
        }

        public DataSet ConsultaParemetroSistema(string idPametro, string codigoEmpresa, string codigoCanal, string codigoProducto, out string sError)
        {
            DataSet info = null;
            string query = @"SELECT
                             *
                         FROM
                             coopcrea.conf_parametrizaciones_sistema
                         WHERE
                                 id_parametro_sistema = :pv_id_parametro_sistema
                             AND fhasta = TO_DATE('31-12-2999', 'dd-mm-yyyy')
                             AND codigo_canal = :pn_codigo_canal
                             AND codigo_producto = :pn_codigo_producto
                             AND codigo_empresa = :pn_codigo_empresa";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = query,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":pv_id_parametro_sistema", OracleDbType.NVarchar2, idPametro, ParameterDirection.Input);
                myCMD.Parameters.Add(":pn_codigo_canal", OracleDbType.Decimal, codigoCanal, ParameterDirection.Input);
                myCMD.Parameters.Add(":pn_codigo_producto", OracleDbType.Decimal, codigoProducto, ParameterDirection.Input);
                myCMD.Parameters.Add(":pn_codigo_empresa", OracleDbType.Decimal, codigoEmpresa, ParameterDirection.Input);

                info = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (info.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontro parametro del sistema. ID_PARAMETRO: " + idPametro + ".";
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

        public DataSet CargarDatosSql(string sSql, OracleParameter[] parameters, out string sError)
        {
            using (OracleCommand myCMD = new OracleCommand(sSql, cn))
            {
                myCMD.CommandType = CommandType.Text;
                myCMD.BindByName = true;

                // Añadir parámetros de forma segura
                if (parameters != null)
                {
                    myCMD.Parameters.AddRange(parameters);
                }

                // Ejecutar el comando y devolver el DataSet
                return DevolverDatasetFunciones(myCMD, out sError);
            }
        }

    }
}
