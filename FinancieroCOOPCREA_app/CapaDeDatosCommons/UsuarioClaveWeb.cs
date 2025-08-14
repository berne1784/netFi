using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using Microsoft.SqlServer.Server;
using Oracle.DataAccess.Client;
using System.Data;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace CapaDeDatosCommons
{
    /**
     * Clase para guardar clave temporal del usuario que gestiona cta de una Empresa
     */
    public class ResetUsuarioClaveWeb : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ResetUsuarioClaveWeb(objGeneral obj)
            : base(obj)
        { }

        public Boolean InsertClaveTemporal(string codigoSocio, string codigoSocioTitular, string cedulaUsuario, string tipoUsuario, string usuario, string clave, int temporal, out string sError)
        {
            Boolean insert;
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            string query = @"INSERT INTO coopcrea.historial_clave_usuario_empresa (
                                    codigo_socio,
                                    codigo_socio_titular,
                                    numero_id,
                                    tipo_usuario,
                                    usuario,
                                    clave,
                                    es_temporal
                                ) VALUES (
                                    :codigo_socio,
                                    :codigo_socio_titular,
                                    :numero_id,
                                    :tipo_usuario,
                                    :usuario,
                                    :clave,
                                    :es_temporal
                                )";
            try
            {
                //--Registro de historial de claves
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = query,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                //log.Info($"SOCIO : {codigoSocio}, SOCIO_TITULAR: {codigoSocioTitular}, CEDULA: {cedulaUsuario}, TIPO_USUARIO: {tipoUsuario}, USUARIO:{usuario}, CLAVE: {clave}, TEMMPORAL {temporal} \n");

                myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_socio_titular", OracleDbType.Decimal, codigoSocioTitular, ParameterDirection.Input);
                myCMD.Parameters.Add(":numero_id", OracleDbType.NVarchar2, cedulaUsuario, ParameterDirection.Input);
                myCMD.Parameters.Add(":tipo_usuario", OracleDbType.NVarchar2, tipoUsuario, ParameterDirection.Input);
                myCMD.Parameters.Add(":usuario", OracleDbType.NVarchar2, usuario, ParameterDirection.Input);
                myCMD.Parameters.Add(":clave", OracleDbType.NVarchar2, clave, ParameterDirection.Input);
                myCMD.Parameters.Add(":es_temporal", OracleDbType.Decimal, temporal, ParameterDirection.Input);

                insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!insert && sError.Length != 0)
                {
                    sError = "coopcrea.historial_clave_usuario_empresa: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return insert;
                }

                myTrans.Commit();
                cn.Close();
                return insert;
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

                insert = false;
                myTrans.Rollback();
                cn.Close();

                return insert;
            }
        }

        //--Para validar la vigencia de una clave temporal
        public Boolean ValidaClaveTemporalVigente(string cedula, string codigoSocio, out string sError)
        {
            Boolean vigente = false;

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT ROUND(
                                           EXTRACT(DAY FROM (SYSDATE - fdesde)) * 24 + 
                                           EXTRACT(HOUR FROM (SYSDATE - fdesde)) + 
                                           EXTRACT(MINUTE FROM (SYSDATE - fdesde)) / 60 + 
                                           EXTRACT(SECOND FROM (SYSDATE - fdesde)) / 3600, 2
                                           ) AS horas_transcurridas
                                    FROM coopcrea.historial_clave_usuario_empresa
                                    WHERE numero_id = :cedula
                                      AND es_temporal = 1
                                      AND codigo_socio = :codigo_socio
                                      AND fhasta = TO_DATE('31/12/2999','dd/mm/yyyy') ",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":cedula", OracleDbType.NVarchar2, cedula, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        Double activo = Double.Parse(ds.Tables[0].Rows[0]["HORAS_TRANSCURRIDAS"].ToString());
                        //log.Info($"SOCIO {codigoSocio}, CEDULA: {cedula} TIENE CLAVE TEMPORAL ACTIVA. TIEMPO VIGENTE : {activo} \n");
                        if (activo < 24.00)
                        {
                            vigente = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                vigente = false;
                sError = "EXCEPCION: " + ex.ToString();

            }

            return vigente;
        }

        public String CifrarCadena(string cadena, out string sError)
        {
            string textoCifrado = "";
            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"select coopcrea.f_encripta_usuario(1, :cadena) cifrado from dual ",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":cadena", OracleDbType.NVarchar2, cadena, ParameterDirection.Input);

                DataSet ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        string cifrado = ds.Tables[0].Rows[0]["CIFRADO"].ToString();
                        //log.Info($"TEXTO CLARO:{cadena}, CIFRADO: {cifrado} \n");
                        textoCifrado = cifrado;
                    }
                }
            }
            catch (Exception ex)
            {
                sError = "EXCEPCION CIFRADO: " + ex.ToString();

            }

            return textoCifrado;
        }
    }
}
