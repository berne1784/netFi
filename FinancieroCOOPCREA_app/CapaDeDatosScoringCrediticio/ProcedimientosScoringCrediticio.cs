using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCommons.Models;
using CapaDeDatosCommons;
using CapaDeDatosScoringCrediticio.Models;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatosScoringCrediticio.Models.Scoring;

namespace CapaDeDatosScoringCrediticio
{
    public class ProcedimientosScoringCrediticio : clsConectar
    {
        private readonly objGeneral credDB;

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ProcedimientosScoringCrediticio(objGeneral obj) : base(obj)
        {
            this.credDB = obj;
        }

        public Boolean GuardarAuditoriaEquifax360Scoring(AnalisisScoringCrediticio analisisScoring, string numeroOperacion, string tipoGarante, string codigoOficial, string codigoSocio,
                                                         string cedula, string terminal, string jsonRequestScoring, string jsonResponseScoring, out string sError)
        {
            Boolean saveAudit = false;
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            try
            {
                //--Se guarda la consulta a Equifax360
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_INSERT_EQUIFAX360_CONSULTA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":numero_credito", OracleDbType.Decimal, numeroOperacion, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_empresa", OracleDbType.Decimal, 1, ParameterDirection.Input);
                myCMD.Parameters.Add(":tipo_garante", OracleDbType.NVarchar2, tipoGarante, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_oficial", OracleDbType.Decimal, codigoOficial, ParameterDirection.Input);
                myCMD.Parameters.Add(":identificacion", OracleDbType.NVarchar2, cedula, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_equifax", OracleDbType.Decimal, analisisScoring.equifax360.CodigoEquifax, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_terminal", OracleDbType.NVarchar2, terminal, ParameterDirection.Input);
                myCMD.Parameters.Add(":descripcion", OracleDbType.NVarchar2, analisisScoring.descripcionEquifax360, ParameterDirection.Input);

                saveAudit = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!saveAudit || sError.Trim().Length != 0)
                {
                    sError = "INSERT coopcrea.cred_equifax360_consulta: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return saveAudit;
                }

                //--Se guarda el resultado de la consulta la Scoring
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_INSERT_SCORING_CONSULTA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":numero_credito", OracleDbType.Decimal, numeroOperacion, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_empresa", OracleDbType.Decimal, 1, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":identificacion", OracleDbType.NVarchar2, cedula, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_oficial", OracleDbType.Decimal, codigoOficial, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_equifax", OracleDbType.Decimal, analisisScoring.equifax360.CodigoEquifax, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_scoring", OracleDbType.NVarchar2, analisisScoring.scoring.res_id, ParameterDirection.Input);
                myCMD.Parameters.Add(":json_entrada", OracleDbType.Clob, jsonRequestScoring, ParameterDirection.Input);
                myCMD.Parameters.Add(":json_salida", OracleDbType.Clob, jsonResponseScoring, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_terminal", OracleDbType.NVarchar2, terminal, ParameterDirection.Input);

                saveAudit = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!saveAudit || sError.Trim().Length != 0)
                {
                    sError = "INSERT coopcrea.cred_scoring_consulta: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return saveAudit;
                }

                //--Se guarda el resultado de Scoring Crediticio
                myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_INSERT_SCORING_RESULTADO,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_scoring", OracleDbType.NVarchar2, analisisScoring.scoring.res_id, ParameterDirection.Input);
                myCMD.Parameters.Add(":calificacion_equifax", OracleDbType.Decimal, analisisScoring.equifax360.ScoreEquifax, ParameterDirection.Input);
                myCMD.Parameters.Add(":identificacion", OracleDbType.NVarchar2, cedula, ParameterDirection.Input);
                myCMD.Parameters.Add(":calificacion_scoring", OracleDbType.Decimal, analisisScoring.scoring.details[0].score, ParameterDirection.Input);
                myCMD.Parameters.Add(":rating_scoring", OracleDbType.NVarchar2, analisisScoring.scoring.details[0].rating, ParameterDirection.Input);
                myCMD.Parameters.Add(":rating_code_scoring", OracleDbType.Decimal, analisisScoring.scoring.details[0].rating_code, ParameterDirection.Input);


                saveAudit = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!saveAudit || sError.Trim().Length != 0)
                {
                    sError = "INSERT coopcrea.cred_scoring_resultado: " + sError;
                    myTrans.Rollback();
                    cn.Close();
                    return saveAudit;
                }

                myTrans.Commit();
                cn.Clone();
                return saveAudit;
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

                saveAudit = false;
                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                myTrans.Rollback();
                cn.Close();
            }

            return saveAudit;
        }

        public DataSet VerificaConyuge(string codigoSocio, out bool tieneConyuge, out string sError)
        {
            DataSet ds = null;
            tieneConyuge = false;
            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_GET_DATA_CONYUGE,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":CODIGO_SOCIO", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                        tieneConyuge = true;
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

        public InfoScoringCrediticio InfoUltimaConsultaScoringAll(string numeroOperacion, out string sError)
        {
            log.Info($"*****INGRESA OBTENER ULTIMA CONSULTA SCORING, NRO CRÉDITO {numeroOperacion}*****\n");
            InfoScoringCrediticio infoScoringCrediticio = new InfoScoringCrediticio()
            {
                dsTitular = null,
                dsConyugeTitular = null,
                dsGarante = null,
                dsConyugeGarante = null,
            };

            if (credDB == null)
            {
                sError = "Error al obtener credenciales de base de datos para realizar analisis de Scoring Crediticio";
                return null;
            }

            GeneraJsonRequest jsonRequest = new GeneraJsonRequest(this.credDB);
            cn.Open();

            //--Se obtiene las cedulas de las personas que se va consultar el Scoring Crediticio
            DataSet dsCedulas;
            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_GET_DATA_IDENTIFICACIONES_SCORING,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":NUMERO_OPERACION", OracleDbType.Decimal, numeroOperacion, ParameterDirection.Input);

                dsCedulas = jsonRequest.DevolverDataSetModel(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (dsCedulas.Tables[0].Rows.Count == 0)
                        sError = "No existe información para el número de operación, " + numeroOperacion + ".";
                }
                else
                {
                    cn.Close();
                    return null;
                }
            }
            catch (Exception ex)
            {
                cn.Close();
                sError = "EXCEPTION>>> CEDULAS CONSULTA SCORING:  " + ex.Message;
                return null;
            }

            //--Obtiene el ultimo Scoring Crediticio de cada una de las Cedulas
            try
            {
                string identificacionTitular = null;
                string identificacionGarante = null;
                for (int i = 0; i < dsCedulas.Tables[0].Rows.Count; i++)
                {
                    string tipoGarante = dsCedulas.Tables[0].Rows[i]["TIPO_GARANTE"].ToString();
                    log.Info($"DEBUG>>> IDENTIFICACION : {dsCedulas.Tables[0].Rows[i]["IDENTIFICACION"].ToString()}, TIPO_GARANTE: {tipoGarante} \n");

                    //--Titular
                    if (tipoGarante.Equals("TIT"))
                    {
                        identificacionTitular = dsCedulas.Tables[0].Rows[i]["IDENTIFICACION"].ToString();
                        DataSet dsTit = this.InfoUltimaConsultaScoring(identificacionTitular, out string sErrorTitular);

                        if (sErrorTitular.Length != 0)
                        {
                            cn.Close();
                            sError = sErrorTitular;
                            return null;
                        }

                        infoScoringCrediticio.dsTitular = dsTit;
                    }
                    //--Garantes
                    else if (tipoGarante.Equals("GAR"))
                    {
                        identificacionGarante = dsCedulas.Tables[0].Rows[i]["IDENTIFICACION"].ToString();
                        DataSet dsGar = this.InfoUltimaConsultaScoring(identificacionGarante, out string sErrorGarante);

                        if (sErrorGarante.Length != 0)
                        {
                            sError = sErrorGarante;
                            cn.Close();
                            return null;
                        }

                        infoScoringCrediticio.dsGarante = dsGar;
                    }
                    //--Conyuges
                    else if (tipoGarante.Equals("CON"))
                    {
                        string identificacionConyuge = dsCedulas.Tables[0].Rows[i]["IDENTIFICACION"].ToString();

                        //--Verifica si el conyuge es del Titular
                        if (!String.IsNullOrEmpty(identificacionTitular))
                        {
                            log.Info($"DEBUG>>> GET SCORING CONYUGE TITULAR \n");
                            OracleCommand myCMD = new OracleCommand
                            {
                                Connection = cn,
                                CommandText = Querys.SQL_GET_DATA_CONYUGE_BY_IDENTIFICACION,
                                CommandType = CommandType.Text,
                                BindByName = true
                            };

                            myCMD.Parameters.Add(":IDENTIFICACION", OracleDbType.NVarchar2, identificacionTitular, ParameterDirection.Input);

                            sError = "";
                            DataSet dsConyuge = jsonRequest.DevolverDataSetModel(myCMD, out sError);

                            if (sError.Length != 0)
                            {
                                cn.Close();
                                return null;
                            }

                            if (dsConyuge.Tables[0].Rows.Count > 0)
                            {
                                if (dsConyuge.Tables[0].Rows[0]["IDENTIFICACION_CONYUGE"].ToString().Trim().Equals(identificacionConyuge))
                                {
                                    log.Info($"DEBUG>>> EXISTE CONYUGE TITULAR \n");
                                    //Se obtiene Scoring Conyuge Titular
                                    DataSet dsConTit = this.InfoUltimaConsultaScoring(identificacionConyuge, out string sErrorConyTitular);

                                    if (sErrorConyTitular.Length != 0)
                                    {
                                        sError = sErrorConyTitular;
                                        cn.Close();
                                        return null;
                                    }

                                    infoScoringCrediticio.dsConyugeTitular = dsConTit;
                                }
                            }
                        }

                        //--Verifica si el conyuge es del Garante
                        if (!String.IsNullOrEmpty(identificacionGarante))
                        {
                            log.Info($"DEBUG>>> GET SCORING CONYUGE GARANTE \n");
                            OracleCommand myCMD = new OracleCommand
                            {
                                Connection = cn,
                                CommandText = Querys.SQL_GET_DATA_CONYUGE_BY_IDENTIFICACION,
                                CommandType = CommandType.Text,
                                BindByName = true
                            };

                            myCMD.Parameters.Add(":IDENTIFICACION", OracleDbType.NVarchar2, identificacionGarante, ParameterDirection.Input);

                            sError = "";
                            DataSet dsConyuge = jsonRequest.DevolverDataSetModel(myCMD, out sError);

                            if (sError.Length != 0)
                            {
                                cn.Close();
                                return null;
                            }

                            if (dsConyuge.Tables[0].Rows.Count > 0)
                            {
                                if (dsConyuge.Tables[0].Rows[0]["IDENTIFICACION_CONYUGE"].ToString().Trim().Equals(identificacionConyuge))
                                {
                                    log.Info($"DEBUG>>> EXISTE CONYUGE GARANTE \n");
                                    //Se obtiene Scoring Conyuge Titular
                                    DataSet dsConGarante = this.InfoUltimaConsultaScoring(identificacionConyuge, out string sErrorConyGarante);

                                    if (sErrorConyGarante.Length != 0)
                                    {
                                        cn.Close();
                                        sError = sErrorConyGarante;
                                        return null;
                                    }

                                    infoScoringCrediticio.dsConyugeGarante = dsConGarante;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                cn.Close();
                sError = "Exception: " + ex.ToString() + "Linea: " + linea;
                return null;
            }

            cn.Close();
            return infoScoringCrediticio;
        }


        public DataSet InfoUltimaConsultaScoring(string identificacion, out string sError)
        {
            DataSet ds = null;

            try
            {
                GeneraJsonRequest jsonRequest = new GeneraJsonRequest(this.credDB);

                if (credDB == null)
                {
                    sError = "Error al obtener credenciales de base de datos para consultar Scoring Crediticio " + identificacion + ".";
                    return null;
                }

                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = Querys.SQL_GET_DATA_ULTIMA_CONSULTA_SCORING,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":IDENTIFICACION", OracleDbType.NVarchar2, identificacion, ParameterDirection.Input);

                ds = jsonRequest.DevolverDataSetModel(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                        sError = "No existe información para el número de identificación nro, " + identificacion + ".";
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
    }
}
