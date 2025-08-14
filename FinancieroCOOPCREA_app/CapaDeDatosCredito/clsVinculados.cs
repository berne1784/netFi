using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosScoringCrediticio;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosCredito
{
    public class clsVinculados : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsVinculados(objGeneral obj) : base(obj)
        {
        }

        public string VerificaFamiliarEmpleado(string codigoSocio, string cedula, out string sMensaje, out string sPv_Error, out string sError, string numeroCredito = "")
        {
            sMensaje = ""; sPv_Error = ""; sError = "";

            string sMensajePrincipal = "";
            string sMensajeConyuge = "";
            string sMensajeGarante = "";
            string sMensajeConyugeGarante = "";

            try
            {
                log.Info($">>>INICIA VERIFICACION VINCULADOS. CODIGO_SOCIO: {codigoSocio}, CEDULA: {cedula}, NUMERO_CREDITO: {numeroCredito} \n");
                // Abrir la conexión
                cn.Open();

                #region SOCIO PRINCIPAL
                //--Se verifica al socio principal
                this.VerificaVinculado(codigoSocio, cedula, "", out sMensajePrincipal, out sPv_Error, out sError, "P");

                if (sPv_Error.Length != 0)
                {
                    cn.Close();
                    return sPv_Error;

                }

                if (sError.Length != 0)
                {
                    cn.Close();
                    return sError;
                }
                #endregion

                #region CONYUGE SOCIO PRINCIPAL
                //Verificamos si tiene conyuge el Socio Principal
                DataSet dsConyuge = this.GetInfoConyuge(cedula, out sError);

                if (sError.Length != 0)
                {
                    cn.Close();
                    return sError;
                }

                if (dsConyuge.Tables[0].Rows.Count > 0)
                {
                    if (String.IsNullOrEmpty(dsConyuge.Tables[0].Rows[0]["CODIGO_CONYUGE"].ToString()))
                    {
                        log.Info($"Socio {cedula} no tiene conyuge \n");
                    }
                    else
                    {
                        log.Info($"Socio {cedula} tiene conyuge. CODIGO: {dsConyuge.Tables[0].Rows[0]["CODIGO_CONYUGE"].ToString()}, CEDULA: {dsConyuge.Tables[0].Rows[0]["IDENTIFICACION_CONYUGE"].ToString()} \n");

                        //Verificamos si el conyuge es vinculado
                        this.VerificaVinculado(dsConyuge.Tables[0].Rows[0]["CODIGO_CONYUGE"].ToString(), dsConyuge.Tables[0].Rows[0]["IDENTIFICACION_CONYUGE"].ToString(), dsConyuge.Tables[0].Rows[0]["NOMBRES_CONYUGE"].ToString(),
                                                                 out string sMensajeConyugeAux, out sPv_Error, out sError, "C");

                        if (sPv_Error.Length != 0)
                        {
                            cn.Close();
                            return sPv_Error;

                        }

                        if (sError.Length != 0)
                        {
                            cn.Close();
                            return sError;
                        }

                        if (!String.IsNullOrEmpty(sMensajeConyugeAux))
                            sMensajeConyuge = "CONYUGE VINCULADO: " + sMensajeConyugeAux;
                    }
                }
                #endregion

                #region VERIFICA VINCULADOS GARANTES
                //Primero se verifica que exista el numeroCredito
                if (!String.IsNullOrEmpty(numeroCredito))
                {
                    //--Se verifica si el credito tiene garantes
                    using (OracleCommand comando = new OracleCommand("select * from coopcrea.CRED_GARANTIAS_FIDUCIARIAS cgf WHERE NUMERO_CREDITO = :NUMERO_CREDITO", cn))
                    {
                        comando.CommandType = CommandType.Text;
                        comando.BindByName = true;

                        comando.Parameters.Add(new OracleParameter(":NUMERO_CREDITO", OracleDbType.Decimal)).Value = numeroCredito;

                        // Crear DataSet
                        DataSet dsGarante = new DataSet();

                        // Usar OracleDataAdapter para llenar el DataSet
                        using (OracleDataAdapter da = new OracleDataAdapter(comando))
                        {
                            da.Fill(dsGarante);
                        }

                        if (dsGarante.Tables[0].Rows.Count > 0)
                        {
                            log.Info($"El credito nro {numeroCredito} tiene garante(s). \n");

                            //Verificamos si tiene conyuge
                            DataSet dsConyugeGar = this.GetInfoConyuge(dsGarante.Tables[0].Rows[0]["NUMERO_ID"].ToString(), out sError);

                            if (sError.Length != 0)
                            {
                                cn.Close();
                                return sError;
                            }

                            if (dsConyugeGar.Tables[0].Rows.Count > 0)
                            {
                                if (String.IsNullOrEmpty(dsConyugeGar.Tables[0].Rows[0]["CODIGO_CONYUGE"].ToString()))
                                {
                                    log.Info($"Socio garante {cedula} no tiene conyuge \n");
                                }
                                else
                                {
                                    log.Info($"Socio garante {cedula} tiene conyuge. CODIGO: {dsConyugeGar.Tables[0].Rows[0]["CODIGO_CONYUGE"].ToString()}, CEDULA: {dsConyugeGar.Tables[0].Rows[0]["IDENTIFICACION_CONYUGE"].ToString()} \n");

                                    //Verificamos si el conyuge es vinculado
                                    this.VerificaVinculado(dsConyugeGar.Tables[0].Rows[0]["CODIGO_CONYUGE"].ToString(), dsConyugeGar.Tables[0].Rows[0]["IDENTIFICACION_CONYUGE"].ToString(), dsConyugeGar.Tables[0].Rows[0]["NOMBRES_CONYUGE"].ToString(),
                                                                         out string sMensajeConyugeGaranteAux, out sPv_Error, out sError, "C");

                                    if (sPv_Error.Length != 0)
                                    {
                                        cn.Close();
                                        return sPv_Error;

                                    }

                                    if (sError.Length != 0)
                                    {
                                        cn.Close();
                                        return sError;
                                    }

                                    if (!String.IsNullOrEmpty(sMensajeConyugeGaranteAux))
                                        sMensajeConyugeGarante = "CONYUGE GARANTE VINCULADO: " + sMensajeConyugeGaranteAux;
                                }
                            }

                            //--Se verifica al socio principal GARANTE
                            this.VerificaVinculado(dsGarante.Tables[0].Rows[0]["CODIGO_SOCIO_GARANTE"].ToString(), dsGarante.Tables[0].Rows[0]["NUMERO_ID"].ToString(), "", out sMensajeGarante, out sPv_Error, out sError, "P");

                            if (sPv_Error.Length != 0)
                            {
                                cn.Close();
                                return sPv_Error;

                            }

                            if (sError.Length != 0)
                            {
                                cn.Close();
                                return sError;
                            }
                        }
                        else
                        {
                            log.Info($"El credito nro {numeroCredito} no tiene garante. \n");
                        }
                    }
                }
                #endregion

                //Mensaje Final
                if (!String.IsNullOrEmpty(sMensajeConyuge))
                {
                    sMensaje += sMensajeConyuge;
                    sMensaje += "<br>";
                }

                if (!String.IsNullOrEmpty(sMensajeConyugeGarante))
                {
                    sMensaje += sMensajeConyugeGarante;
                    sMensaje += "<br>";
                }

                if (!String.IsNullOrEmpty(sMensajeGarante))
                {
                    sMensaje += sMensajeGarante;
                    sMensaje += "<br>";
                }

                sMensaje += sMensajePrincipal;
                string mensajeFinal = String.IsNullOrEmpty(sMensaje) ? "Socio " + cedula + " no es vinculado." : sMensaje;
                log.Info($"MENSAJE FINAL VINCULADO: {mensajeFinal} \n");

            }
            catch (Exception ex)
            {
                sError = ex.Message;
                cn.Close();
                return sError;
            }
            finally
            {
                // Cerrar la conexión
                cn.Close();
            }


            return sPv_Error;
        }

        //--Obtenemos datos del Conyuge
        private DataSet GetInfoConyuge(string identificacion, out string sError)
        {
            DataSet ds = new DataSet();
            sError = "";

            try
            {
                using (OracleCommand comando = new OracleCommand(Querys.SQL_GET_DATA_CONYUGE_BY_IDENTIFICACION, cn))
                {
                    comando.CommandType = CommandType.Text;
                    comando.BindByName = true;

                    comando.Parameters.Add(new OracleParameter(":identificacion", OracleDbType.NVarchar2)).Value = identificacion;


                    // Usar OracleDataAdapter para llenar el DataSet
                    using (OracleDataAdapter da = new OracleDataAdapter(comando))
                    {
                        da.Fill(ds);
                    }
                }
            }
            catch (Exception ex)
            {
                sError = "Exception GetInfoConyuge: " + ex.Message;
            }

            return ds;

        }

        //--Verificamos si la persona es vinculada
        //--TIPO: P=Principal, C=Conyuge
        private void VerificaVinculado(string codigoSocio, string identificacion, string nombresSocio, out string sMensaje, out string sPv_Error, out string sError, string tipo)
        {
            sMensaje = ""; sPv_Error = ""; sError = "";
            try
            {
                using (OracleCommand comando1 = new OracleCommand("COOPCREA.P_VERIFICA_FAMILIAR_EMPL", cn))
                {
                    comando1.CommandType = CommandType.StoredProcedure;

                    comando1.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = Int64.Parse(codigoSocio);
                    comando1.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.NVarchar2)).Value = identificacion;

                    // Parámetros de salida
                    OracleParameter paramterMensaje = comando1.Parameters.Add("Pv_mensajeria", OracleDbType.NVarchar2, 5000);
                    paramterMensaje.Direction = ParameterDirection.Output;

                    OracleParameter paramterPv_Error = comando1.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramterPv_Error.Direction = ParameterDirection.Output;

                    // Ejecutar el procedimiento
                    comando1.ExecuteNonQuery();

                    string sMensajeAux = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();

                    if ("C".Equals(tipo))
                    {
                        string[] msgArray = new string[0];
                        if (sMensajeAux.Contains(":"))
                        {
                            msgArray = sMensajeAux.Split(':');

                            // Encuentra la posición donde voy insertar el nuevo texto
                            int position = msgArray[1].IndexOf("El socio") + "El socio".Length;

                            // Inserta el nuevo texto en la posición especificada
                            sMensaje = msgArray[1].Insert(position, " " + nombresSocio);

                        }
                        else
                        {
                            if (!String.IsNullOrEmpty(sMensajeAux))
                                sMensaje = sMensajeAux;
                        }
                    }
                    else
                    {
                        if (!String.IsNullOrEmpty(sMensajeAux))
                            sMensaje = sMensajeAux;
                    }

                    sPv_Error = paramterPv_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterPv_Error.Value.ToString();
                }

            }
            catch (Exception ex)
            {
                sError = "Exception VerificaVinculado: " + ex.Message;
            }
        }
    }
}
