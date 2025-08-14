using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using Oracle.DataAccess.Client;
using System.Diagnostics;
using Oracle.DataAccess.Types;
using System.Web.Script.Serialization;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using static System.Collections.Specialized.BitVector32;
using System.Security.Policy;
using System.Web.UI;
using log4net;

namespace CapaDeDatosTarjetasCredito
{
    public class clsProcedimientosTarjetasCredito : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public clsProcedimientosTarjetasCredito(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        public DataSet CargarCredenciales(string sCodigo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_OBTENER_CREDENCIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = sCodigo;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***24/02/2021
        //****TarjetasCredito/TCAvancesTarjetas.aspx
        public Boolean GuardaTransaAvances(string sAccion, string sNumeroTarjeta, string sValor, string sNumeroAutorizacion,
                                          string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sCodigoMaquina,
                                          string sEstado, string sObservacionesAnula, string sNumAutoAnula, string sFormaPago, string sPlazo, DataSet ds,
                                          string modulo, string tasaNominal, string comision,

                                          //--DATOS WEB SERVICES
                                          string sURL, string sUsuario, string sContraseña, string sSoapAccion, string sTipoElemento, string sDatosPago,
                                          out string sOUTNumeroAutorizacion, out string sMensajeErrorWebServices, out string sOUTID,
                                          out string sPVError, out string sError)
        {
            string sRespuestas, sMensajeError, sEtiqueta;
            sMensajeErrorWebServices = "";
            sOUTNumeroAutorizacion = "";
            sOUTID = "";

            int aux = 1;

            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            sMensajeErrorWebServices = "";

            log.Info($">>>>>DATOS AVANCE: OPCION: {sAccion}, ID_TARJETA: {sNumeroTarjeta}, VALOR: {sValor}, ESTADO: {sEstado}, TASANOMINAL: {tasaNominal}, DATASET: {ds}, OBS: {sObservacionesAnula}, TRAMA: {sDatosPago}, SOAP ACTION: {sSoapAccion}, TIPO_ELEMENTO: {sTipoElemento} \n");
            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_TRANSA_AVANCES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = sNumeroTarjeta;
                myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = sValor;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = sNumeroAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 5)).Value = sEstado;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones_modifica", OracleDbType.NVarchar2, 1000)).Value = sObservacionesAnula;
                myCMD.Parameters.Add(new OracleParameter("pv_num_auto_modifica", OracleDbType.NVarchar2)).Value = sNumAutoAnula;

                myCMD.Parameters.Add(new OracleParameter("pv_forma_pago", OracleDbType.NVarchar2)).Value = sFormaPago;
                myCMD.Parameters.Add(new OracleParameter("pn_plazo", OracleDbType.Decimal)).Value = sPlazo;


                OracleParameter paramterID = myCMD.Parameters.Add("pn_id", OracleDbType.Decimal);
                paramterID.Direction = ParameterDirection.Output;


                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_tasa_nominal", OracleDbType.Decimal)).Value = tasaNominal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = 4;
                myCMD.Parameters.Add(new OracleParameter("pn_comision", OracleDbType.Decimal)).Value = comision;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOUTID = paramterID.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterID.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }

                //--Tabla de amortizacion
                if (ds != null)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans1;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GUARDA_TC_TAB_AMORTIZA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = sOUTID;
                        myCMD.Parameters.Add(new OracleParameter("pv_id_numero_tarjeta", OracleDbType.NVarchar2)).Value = sNumeroTarjeta;
                        myCMD.Parameters.Add(new OracleParameter("pn_num_cuota", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["NUM_CUOTA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valor_cuota", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["VALOR_CUOTA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_interes", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["INTERES"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_capital", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["CAPITAL"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["SALDO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
                        myCMD.Parameters.Add(new OracleParameter("pv_modulo", OracleDbType.NVarchar2)).Value = modulo;
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["TOTAL"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total_interes", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["TOTAL_INTERES"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valor_solca", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["VALOR_SOLCA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pd_fecha_pago", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables[0].Rows[i]["FPAGO"].ToString()).ToString("dd/MM/yyyy")));

                        OracleParameter paramterErrorTab = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterErrorTab.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorTab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTab.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }
                //--


                //---LLAMADA AL WEB SERVICES
                (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContraseña, sSoapAccion, sTipoElemento, sDatosPago, out sRespuestas, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuestas.IndexOf("</return>");

                    sRespuestas = sRespuestas.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '|' };
                    string[] words = sRespuestas.Split(delimiterChars);

                    if (words.Length != 1)
                    {
                        if (sAccion == "GRABAR")
                        {
                            if (words[2] == "AUTORIZADO")
                            {
                                sOUTNumeroAutorizacion = words[3];

                                myTrans1.Commit();
                                cn.Close();
                                return r;
                            }
                            else
                            {
                                sMensajeErrorWebServices = sRespuestas;
                                myTrans1.Rollback();
                                cn.Close();
                                return r;
                            }
                        }

                        if (sAccion == "REGISTRAR")
                        {
                            if (words[2] == "PROCESADA")
                            {
                                sOUTNumeroAutorizacion = words[1];

                                myTrans1.Commit();
                                cn.Close();
                                return r;
                            }
                            else
                            {
                                sMensajeErrorWebServices = sRespuestas;
                                myTrans1.Rollback();
                                cn.Close();
                                return r;
                            }
                        }

                        if (sAccion == "REVERSO")
                        {
                            if (words[2] == "REVERSADA")
                            {
                                sOUTNumeroAutorizacion = words[1];

                                myTrans1.Commit();
                                cn.Close();
                                return r;
                            }
                            else
                            {
                                sMensajeErrorWebServices = sRespuestas;
                                myTrans1.Rollback();
                                cn.Close();
                                return r;
                            }
                        }

                        r = false;
                        return r;
                    }
                    else
                    {
                        sMensajeErrorWebServices = sRespuestas;
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sEtiqueta + " - " + sMensajeError;
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }


        //***10/05/2021
        //****TarjetasCredito/TCAvancesTarjetas.aspx
        public Boolean ActualizarAvances(string sAccion, string sID, string sNumeroAutorizacion, string sNumAutoAnula, out string sPVError, out string sError)
        {
            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_ACTUALIZA_AVANCES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = sID;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = sNumeroAutorizacion;
                myCMD.Parameters.Add(new OracleParameter("pv_num_auto_modifica", OracleDbType.NVarchar2)).Value = sNumAutoAnula;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    myTrans1.Commit();
                    cn.Close();
                    return r;
                }
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //***24/02/2021
        //****TarjetasCredito/TCAvancesTarjetas.aspx
        public DataSet ListaTransaAvances(string sCodigoUsuairo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_LISTA_TRANSA_AVANCES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuairo;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***02/03/2021
        //****TarjetasCredito/TCGeneraTarjetasCredito.aspx
        public DataSet DatosSocio(string sCodigoSocio, string sCodigoEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***04/03/2021
        //****TarjetasCredito/TCGeneraTarjetasCredito.aspx
        public DataSet CuentasSocios(string sCodigoSocio, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_OBTIENE_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***06/03/2021
        //****TarjetasCredito/TCCargaDeArchivos.aspx
        public DataSet CredencialesFTP(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_OBTIENE_CREDENCIALES_FTP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CREDENCIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--28/04/2021
        //--TARJETASCREDITO/TCGenerarTarjetaCredito.aspx
        public Boolean GuardarSolicitud(string sAccion, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sTipoIdentificacion,
                                        string sNumeroIdentificacion, string sPrimerNombre, string sSegundoNombre, string sPrimerApellido, string sSegundoApellido,
                                        string sCodigoGenero, string sFechaNacimiento, string sCodigoEstadoCivil, string sCodigoNacionalidad, string sCodigoActividadEconomica,
                                        string sCodigoTablaIngresa, string sCodigoOficina, string sCodigoCiudad, string sCodigoEntregaTarjeta, string sCodigoEntregaEstado,
                                        string sCodigoDireccion1, string sDireccion1, string sCodigoTelefono1, string sNumeroTelefono1, string sCodigoDireccion2, string sDireccion2,
                                        string sCodigoTelefono2, string sNumeroTelefono2, string sEmail, string sTotalIngresos, string sNumeroCuenta, string sMetodoCadena,
                                        string sCadena, string sNombreMaquina,

                                        //--DATOS WEB SERVICES
                                        string sUrl, string sUsuario, string sContraseña, string sDatos, out string sCodigoCliente, out string sMensajeErrorWebServices,
                                        out string sPVError, out string sError)
        {
            string sRespuesta, sMensajeError, sEtiqueta;

            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            sCodigoCliente = "";
            sMensajeErrorWebServices = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_SOLICITUD";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = sTipoIdentificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_identificacion", OracleDbType.NVarchar2)).Value = sNumeroIdentificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_primer_nombre", OracleDbType.NVarchar2)).Value = sPrimerNombre;
                myCMD.Parameters.Add(new OracleParameter("Pv_segundo_nombre", OracleDbType.NVarchar2)).Value = sSegundoNombre;
                myCMD.Parameters.Add(new OracleParameter("Pv_primer_apellido", OracleDbType.NVarchar2)).Value = sPrimerApellido;
                myCMD.Parameters.Add(new OracleParameter("Pv_segundo_apellido", OracleDbType.NVarchar2)).Value = sSegundoApellido;
                myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_GENERO", OracleDbType.NVarchar2)).Value = sCodigoGenero;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_nacimiento", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaNacimiento).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_estado_civil", OracleDbType.NVarchar2)).Value = sCodigoEstadoCivil;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_nacionalidad", OracleDbType.NVarchar2)).Value = sCodigoNacionalidad;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_actividad_economica", OracleDbType.NVarchar2)).Value = sCodigoActividadEconomica;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_tabla_ingreso", OracleDbType.NVarchar2)).Value = sCodigoTablaIngresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_oficina", OracleDbType.NVarchar2)).Value = sCodigoOficina;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_ciudad", OracleDbType.NVarchar2, 200)).Value = sCodigoCiudad;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_entrega_tarjeta", OracleDbType.NVarchar2, 200)).Value = sCodigoEntregaTarjeta;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_entrega_estado_cuenta", OracleDbType.NVarchar2, 200)).Value = sCodigoEntregaEstado;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_direccion_1", OracleDbType.NVarchar2, 200)).Value = sCodigoDireccion1;
                myCMD.Parameters.Add(new OracleParameter("Pv_direccion_1", OracleDbType.NVarchar2, 200)).Value = sDireccion1;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_telefono_1", OracleDbType.NVarchar2, 200)).Value = sCodigoTelefono1;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_telefono_1", OracleDbType.NVarchar2, 200)).Value = sNumeroTelefono1;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_direccion_2", OracleDbType.NVarchar2, 200)).Value = sCodigoDireccion2;
                myCMD.Parameters.Add(new OracleParameter("Pv_direccion_2", OracleDbType.NVarchar2, 200)).Value = sDireccion2;
                myCMD.Parameters.Add(new OracleParameter("Pv_cod_telefono_2", OracleDbType.NVarchar2, 200)).Value = sCodigoTelefono2;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_telefono_2", OracleDbType.NVarchar2, 200)).Value = sNumeroTelefono2;
                myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2, 200)).Value = sEmail;
                myCMD.Parameters.Add(new OracleParameter("Pn_total_ingresos", OracleDbType.Decimal)).Value = sTotalIngresos;
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }


                //--CONSUMO WEB SERVICES
                (new clsWSCaptec())._ConsumirWebServices(sUrl, sUsuario, sContraseña, "CreaClientePrincipal", "datos", sDatos, out sRespuesta, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuesta.IndexOf("</return>");

                    sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '|' };
                    string[] words = sRespuesta.Split(delimiterChars);

                    if (words.Length != 1)
                    {
                        if (words[1] == "CLIENTE REGISTRADO")
                        {
                            sCodigoCliente = words[0];
                            myTrans.Commit();
                            cn.Close();
                            return r;
                        }
                        else
                        {
                            sMensajeErrorWebServices = words[0];
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        sMensajeErrorWebServices = sRespuesta;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sMensajeError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--28/04/2021
        //--TARJETASCREDITO/TCGenerarTarjetaCredito.aspx
        public Boolean CrearTarjeta(string sAccion, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sCodigoSocio, string sCodigoCliente,
                                    string sCodigoOficina, string sCodigoVendedor, string sNombrePlastico, string sBin, string sCodigoAfinidad, string sCupo,
                                    string sCodigoModoDebito, string sInNumeroTarjeta, string sNumeroCuenta, string sNombreMaquina, string sFormaPago,

                                    //--DATOS WEB SERVICES
                                    string sUrl, string sUsuario, string sContraseña, string sDatos, out string sNumeroTarjeta, out string sMensaje, out string sMensajeErrorWebServices,
                                    out string sSecuenciaCoop, out string sPVError, out string sError)
        {
            string sRespuesta, sMensajeError, sEtiqueta;

            Boolean r = false;

            sPVError = "";
            sError = "";
            sSecuenciaCoop = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            sMensaje = "";
            sMensajeErrorWebServices = "";
            sNumeroTarjeta = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GENERA_PLASTICO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_cliente", OracleDbType.Decimal)).Value = sCodigoCliente;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_oficina", OracleDbType.NVarchar2)).Value = sCodigoOficina;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_vendedor", OracleDbType.NVarchar2)).Value = sCodigoVendedor;
                myCMD.Parameters.Add(new OracleParameter("Pv_nombre_plastico", OracleDbType.NVarchar2)).Value = sNombrePlastico;
                myCMD.Parameters.Add(new OracleParameter("Pn_bin", OracleDbType.Decimal)).Value = sBin;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_afinidad", OracleDbType.NVarchar2)).Value = sCodigoAfinidad;
                myCMD.Parameters.Add(new OracleParameter("Pn_cupo", OracleDbType.Decimal)).Value = sCupo;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_modo_debito", OracleDbType.NVarchar2)).Value = sCodigoModoDebito;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = sInNumeroTarjeta;
                myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

                OracleParameter paramterSec = myCMD.Parameters.Add("Pn_Sec_creacion_TarjCoop", OracleDbType.Decimal);
                paramterSec.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("Pv_FormaPago", OracleDbType.NVarchar2)).Value = sFormaPago;


                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sSecuenciaCoop = paramterSec.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterSec.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }

                //--CONSUMO WEB SERVICES
                (new clsWSCaptec())._ConsumirWebServices(sUrl, sUsuario, sContraseña, "GeneraTarjetaPrincipal", "datos", sDatos, out sRespuesta, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    sMensajeErrorWebServices = sMensajeError;
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }
                int iposY = 0;
                int iposX = 0;

                iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = sRespuesta.IndexOf("</return>");

                sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { ' ' };
                string[] words = sRespuesta.Split(delimiterChars);

                if (words[0] != "GENERACION")
                {
                    sMensajeErrorWebServices = sRespuesta;
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }
                sNumeroTarjeta = words[5];
                sMensaje = sRespuesta;

                myTrans.Commit();
                cn.Close();
                return true;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--29/04/2021
        //--TARJETASCREDITO/TCGenerarTarjetaCredito.aspx
        public Boolean ActualizaTarjeta(string sCodigoEmpresa, string sSecCreacionTarjetaCoop, string sNumeroTarjeta, out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_ACTUALIZA_NUMTARJETA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Sec_creacion_TarjCoop", OracleDbType.Decimal)).Value = sSecCreacionTarjetaCoop;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = sNumeroTarjeta;

                OracleParameter paramterError2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError2.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }
                myTrans.Commit();
                cn.Close();
                return true;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--28/04/2021
        //--TARJETASCREDITO/TCGenerarTarjetaCredito.aspx
        public Boolean GuardaTramaEntrada(string sCodigoEmpresa, string sCodigoUsuario, string sNombreMaquina, string sIndentificacion, string sMetodoCadena, string sCadena,
                                          out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_TRAMAS_CAPTEC_ENTRADA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIndentificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_Metodo_Cadena", OracleDbType.NVarchar2)).Value = sMetodoCadena;
                myCMD.Parameters.Add(new OracleParameter("Pv_cadena", OracleDbType.NVarchar2)).Value = sCadena;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    myTrans.Commit();
                    cn.Close();
                    return r;
                }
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--29/04/2021
        //--TARJETASCREDITO/TCGenerarTarjetaCredito.aspx
        public Boolean GuardaTramaSalida(string sCodigoEmpresa, string sCodigoUsuario, string sNombreMaquina, string sIndentificacion, string sMetodoCadena, string sCadena,
                                         string sMensajeError, string codigoSocio, string codigoClienteCaptec, out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_TRAMAS_CAPTEC_SALIDA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIndentificacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_Metodo_Cadena", OracleDbType.NVarchar2)).Value = sMetodoCadena;
                myCMD.Parameters.Add(new OracleParameter("Pv_cadena", OracleDbType.NVarchar2)).Value = sCadena;
                myCMD.Parameters.Add(new OracleParameter("Pv_MensajeError", OracleDbType.NVarchar2)).Value = sMensajeError;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_cliente_captec", OracleDbType.Decimal)).Value = codigoClienteCaptec;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    myTrans.Commit();
                    cn.Close();
                    return r;
                }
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--29/04/2021
        //--TARJETASCREDITO/TCConsultaTarjeta.aspx
        public Boolean GuardarPagosTarjeta(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sNumeroTarjeta,
                                           string sValorPago, string sNombreMaquina,

                                           //--DATOS WEB SERVICES
                                           string sURL, string sUsuario, string sContraseña, string sDatosPago, out string sMensaje, out string sMensajeErrorWebServices,
                                           out string sOUTRespuestaPago, out string sPVError, out string sError,out int numeroTrx)
        {
            string sRespuesta, sMensajeError, sEtiqueta;
            ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

            Boolean r = false;

            sPVError = "";
            sError = "";
            sMensajeErrorWebServices = "";
            sMensaje = "";
            sOUTRespuestaPago = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            numeroTrx = 0;
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_PAGOS_TARCRED";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodigoEmpresa);
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodigoSucursal);
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodigoUsuario);
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = sNumeroTarjeta;
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorPagoTar", OracleDbType.Decimal)).Value = Convert.ToDecimal(sValorPago);
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = 4;
                myCMD.Parameters.Add(new OracleParameter("pv_motivo_pago", OracleDbType.NVarchar2)).Value = "OK";
                myCMD.Parameters.Add(new OracleParameter("pv_num_tarjeta_enmascarada", OracleDbType.NVarchar2)).Value = "";
                
                OracleParameter paramNumeroTrx = myCMD.Parameters.Add("Pn_Numero_Trx", OracleDbType.Int32);
                paramNumeroTrx.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                numeroTrx = paramNumeroTrx.Value != DBNull.Value?((OracleDecimal)paramNumeroTrx.Value).ToInt32(): 0;

                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //myTrans.Commit();
                //cn.Close();
                //return r;

                (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContraseña, "RegistraPago", "pago", sDatosPago, out sRespuesta, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    sOUTRespuestaPago = sRespuesta;
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuesta.IndexOf("</return>");

                    sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '|' };
                    string[] words = sRespuesta.Split(delimiterChars);

                    if (words.Length != 1)
                    {
                        if (words[3] == "CORRECTO")
                        {
                            sMensaje = sRespuesta;
                            myTrans.Commit();
                            cn.Close();
                            return r;
                        }
                        else
                        {
                            sMensajeErrorWebServices = sRespuesta;
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        sMensajeErrorWebServices = sRespuesta;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sMensajeError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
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

                log.Error("Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError);
                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        /**
          * 22/05/2023
          * Guardar informacion de pago de tc.
          * COOPERATIVA CREA
          */
        public Boolean GuardarInformacionTCPago(string numeroTarjeta, decimal diferido, decimal valorAPagar, decimal valorVencido, int diasMora,
            decimal pagoMinimo, decimal deudaTotal, string fechaTopePago, string estadoPlastico,string tipoPago, string codigoUsuario,
            int numeroTransaccion, out string sPVError, out string sError)
        {

            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {
                OracleCommand insertCMD = new OracleCommand();
                insertCMD.Transaction = myTrans;
                insertCMD.Connection = cn;


                // Comando INSERT
                insertCMD.CommandText = @"
                                         INSERT INTO COOPCREA.TC_CONSULTA_INFORMACION_PAGO 
                                         (ID_NUMERO_TARJETA, DIFERIDO, VALOR_A_PAGAR, VALOR_VENCIDO,
                                         DIAS_MORA, PAGO_MINIMO, DEUDA_TOTAL, FECHA_TOPE_PAGO,
                                         ESTADO_PLASTICO,TIPO_PAGO,CODIGO_USUARIO_ACTUALIZA, FECHA_USUARIO_ACTUALIZA, CODIGO_USUARIO_REGISTRA,
                                         FECHA_USUARIO_REGISTRA, CODIGO_MOVIMIENTO)
                                         VALUES 
                                         (:numeroTarjeta, :diferido, :valorAPagar, :valorVencido,
                                         :diasMora, :pagoMinimo, :deudaTotal, TO_DATE(:fechaTopePago, 'YYYY-MM-DD'),
                                         :estadoPlastico,:tipoPago, NULL, NULL, :codigoUsuario,
                                         SYSDATE, :numeroTransaccion)";

                insertCMD.CommandType = CommandType.Text;
                insertCMD.Parameters.Add(new OracleParameter("numeroTarjeta", OracleDbType.Varchar2)).Value = numeroTarjeta;
                insertCMD.Parameters.Add(new OracleParameter("diferido", OracleDbType.Decimal)).Value = diferido;
                insertCMD.Parameters.Add(new OracleParameter("valorAPagar", OracleDbType.Decimal)).Value = valorAPagar;
                insertCMD.Parameters.Add(new OracleParameter("valorVencido", OracleDbType.Decimal)).Value = valorVencido;
                insertCMD.Parameters.Add(new OracleParameter("diasMora", OracleDbType.Int32)).Value = diasMora;
                insertCMD.Parameters.Add(new OracleParameter("pagoMinimo", OracleDbType.Decimal)).Value = pagoMinimo;
                insertCMD.Parameters.Add(new OracleParameter("deudaTotal", OracleDbType.Decimal)).Value = deudaTotal;
                insertCMD.Parameters.Add(new OracleParameter("fechaTopePago", OracleDbType.Varchar2)).Value = fechaTopePago;
                insertCMD.Parameters.Add(new OracleParameter("estadoPlastico", OracleDbType.Varchar2)).Value = estadoPlastico;
                insertCMD.Parameters.Add(new OracleParameter("tipoPago", OracleDbType.Varchar2)).Value = tipoPago;
                insertCMD.Parameters.Add(new OracleParameter("codigoUsuario", OracleDbType.Int32)).Value = int.Parse(codigoUsuario);
                insertCMD.Parameters.Add(new OracleParameter("numeroTransaccion", OracleDbType.Decimal)).Value = numeroTransaccion;

                // Ejecutar INSERT
                insertCMD.ExecuteNonQuery();

                // Commit de la transacción si todo va bien
                myTrans.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Rollback en caso de error
                myTrans.Rollback();
                sError = ex.Message;
                return false;
            }
            finally
            {
                cn.Close();
            }
        }

        /**
         * 11/12/2023
         * Pago de TC en Efectivo 
         * COOPERATIVA CREA
         */
        public Boolean GuardarPagosTarjetaEfectivo(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSucursal,
                                    string sCodigoAgencia, string sCodigoOTTransacciones, string sCodigoConcepto,
                                    string sValorEfectivo, string sNumeroTarjeta,
                                    string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                    DataTable dtDinero, DataTable dtCheques,

                                    DataTable dtSeries, string sCodigoProductoOT, string sValorTransaCodDesglose,
                                    string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa,
                                    string sNumeroTransaccion /*0*/, out string sDevFecha, out string sDevNumeTransaccion,
                                    //--DATOS WEB SERVICES
                                    string sURL, string sUsuario, string sContraseña, string sDatosPago, out string sMensaje, out string sMensajeErrorWebServices,
                                    out string sOUTRespuestaPago, out string sNumeroComprobante, out string sPVError, out string sError)
        {
            Decimal sDecimal;

            string sRespuesta, sMensajeError, sEtiqueta;

            sMensajeErrorWebServices = "";
            sMensaje = "";
            sOUTRespuestaPago = "";

            sDevFecha = "";
            sDevNumeTransaccion = "";

            cn.Open();
            OracleTransaction myTrans;


            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_PAGOS_TARCRED_EFEC";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = sNumeroTarjeta;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorPagoTar", OracleDbType.Decimal)).Value = sValorEfectivo;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            OracleParameter paramterIdpago = myCMD.Parameters.Add("pn_Sec_NumPago", OracleDbType.Decimal);
            paramterIdpago.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumeroComprobante = Convert.ToString(paramterIdpago.Value);
            //sPVError = Convert.ToString(paramter2.Value);
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;

                myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_OT";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ot_Transaccion", OracleDbType.Decimal)).Value = sCodigoOTTransacciones;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot", OracleDbType.Decimal)).Value = sCodigoConcepto;
                myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_destino", OracleDbType.Decimal)).Value = sCodigoSucursal;

                myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                OracleParameter paramter0 = myCMD.Parameters.Add("Pd_fecha_transaccion", OracleDbType.Date);
                paramter0.Direction = ParameterDirection.Output;

                OracleParameter paramter1 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
                paramter1.Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTransac", OracleDbType.Decimal)).Value = sNumeroTransaccion;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sDevFecha = Convert.ToString(paramter0.Value);
                sDevNumeTransaccion = Convert.ToString(paramter1.Value);
                //sPVError = Convert.ToString(paramter2.Value);
                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                if (r && sPVError.Trim().Length == 0)
                {
                    if (dtDinero != null)
                        for (int i = 0; i < dtDinero.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECT_OT";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                            paramter2.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            //sPVError = Convert.ToString(paramter2.Value);
                            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    if (dtCheques != null)
                        for (int i = 0; i < dtCheques.Rows.Count; i++)
                        {
                            if (dtCheques.Rows[i]["PE"].ToString().Trim().Length != 0)
                            {
                                myCMD = new OracleCommand();
                                myCMD.Transaction = myTrans;
                                myCMD.Connection = cn;
                                myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES_OT";
                                myCMD.CommandType = CommandType.StoredProcedure;
                                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["Bancos"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Efectiviza", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["PE"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NumCheque"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NumCuenta"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(dtCheques.Rows[i]["Valor"].ToString(), out sDecimal) ? sDecimal : 0;
                                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                                paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                                paramter2.Direction = ParameterDirection.Output;
                                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                                //sPVError = Convert.ToString(paramter2.Value);
                                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                                if (!r || sPVError.Trim().Length != 0)
                                {
                                    myTrans.Rollback();
                                    cn.Close();
                                    return r;
                                }
                            }
                        }

                    if (dtSeries != null)
                    {
                        for (int i = 0; i < dtSeries.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_SERIES_BILL_OT";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtSeries.Rows[i]["Pn_codigo_Desglose"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProductoOT;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoOTTransacciones;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                            myCMD.Parameters.Add(new OracleParameter("pv_serie_billete", OracleDbType.NVarchar2, 200)).Value = dtSeries.Rows[i]["pv_serie_billete"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_val_transa_cod_desg", OracleDbType.Decimal)).Value = sValorTransaCodDesglose;

                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                            paramter2.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }

                    (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContraseña, "RegistraPago", "pago", sDatosPago, out sRespuesta, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        sOUTRespuestaPago = sRespuesta;
                        int iposY = 0;
                        int iposX = 0;

                        iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                        iposY = sRespuesta.IndexOf("</return>");

                        sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                        char[] delimiterChars = { '|' };
                        string[] words = sRespuesta.Split(delimiterChars);

                        if (words.Length != 1)
                        {
                            if (words[3] == "CORRECTO")
                            {
                                sMensaje = sRespuesta;
                                myTrans.Commit();
                                cn.Close();
                                return r;
                            }
                            else
                            {
                                sMensajeErrorWebServices = sRespuesta;
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                        else
                        {
                            sMensajeErrorWebServices = sRespuesta;
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        sMensajeErrorWebServices = sMensajeError;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            else
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--29/04/2021
        //--TARJETASCREDITO/TCConsultaTarjeta.aspx
        public Boolean GuardarPagosTerceros(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sCuenNumeroCuenta, string sNumeroTarjeta,
                                           string sValorPago, string sNombreMaquina,

                                           //--DATOS WEB SERVICES
                                           string sURL, string sUsuario, string sContraseña, string sDatosPago, out string sMensaje, out string sMensajeErrorWebServices,
                                           out string sOUTRespuestaPago, out string sPVError, out string sError)
        {
            string sRespuesta, sMensajeError, sEtiqueta;

            Boolean r = false;

            sPVError = "";
            sError = "";
            sMensajeErrorWebServices = "";
            sMensaje = "";
            sOUTRespuestaPago = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_PAGOS_TERCEROS_TARCRED";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta_terc", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = sNumeroTarjeta;
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorPagoTar", OracleDbType.Decimal)).Value = sValorPago;
                myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContraseña, "RegistraPago", "pago", sDatosPago, out sRespuesta, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    sOUTRespuestaPago = sRespuesta;

                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuesta.IndexOf("</return>");

                    sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '|' };
                    string[] words = sRespuesta.Split(delimiterChars);

                    if (words.Length != 1)
                    {
                        if (words[3] == "CORRECTO")
                        {
                            sMensaje = sRespuesta;
                            myTrans.Commit();
                            cn.Close();
                            return r;
                        }
                        else
                        {
                            sMensajeErrorWebServices = sRespuesta;
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        sMensajeErrorWebServices = sRespuesta;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sMensajeError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        public DataSet BuscarSocio(string tipoBusqueda, string sFiltro, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_BUSCAR_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_criterio", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_busca", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet BuscarSocioPagos(string tipoBusqueda, string sFiltro, string codigoSocio, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_BUSCAR_SOCIO_PAGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_criterio", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_busca", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet BuscarDatosInvestigacion(string codigoSocio, out string sPV_Error, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_DATOS_INVESTIGACION_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.NVarchar2)).Value = codigoSocio;
            myCMD.Parameters.Add("C_INVESTIGACION_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CINCO_C", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUPOS_TC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public Boolean Guardar5C(string codigoSocio, string[] cs, out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                for (int i = 0; i < 5; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_INFTEC_5C";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_5C", OracleDbType.NVarchar2)).Value = "C" + (i + 1);
                    myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = cs[i];

                    OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                myTrans.Commit();
                cn.Close();
                return r;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--23/06/2022
        //--TarjetasCredito/TCConsultasTarjetas.aspx
        public DataSet listaPagosTarjetas(string tipoBusqueda, string codigoSocio, string codigoUsuario, string numeroTarjeta, string fechaInicial, string fechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_DATOS_PAGOS_TARJETAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuairo", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--24/06/2022
        //--TarjetasCredito/TCAvancesTarjedas.aspx
        public DataSet listaAvancesTarjetas(string tipoBusqueda, string codigoSocio, string codigoUsuario, string numeroTarjeta, string fechaInicial, string fechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_LISTA_AVANCES_TARJETAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuairo", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***28/06/2022
        //****TarjetasCredito/TCDiferidos.aspx
        public Boolean GuardaDiferidos(string numeroTarjeta, string valorMinimo, string valorTotal, string valorDiferido,
                                          string formaPago, string plazo, string codigoEmpresa, string codigoSucursal, string codigoAgencia,
                                          string codigoUsuario, string codigoMaquina, DataSet ds, string modulo, string tasaNominal,

                                          //--DATOS WEB SERVICES
                                          string sURL, string sUsuario, string sContraseña, string sSoapAccion, string sTipoElemento, string sDatosPago,
                                          out string sMensajeErrorWebServices, out string sMensajeWS, out string sOUTSecuenciaDiferido,
                                          out string sPVError, out string sError)
        {
            string sRespuestas, sMensajeError, sEtiqueta;
            sMensajeErrorWebServices = "";
            sOUTSecuenciaDiferido = "";
            sMensajeWS = "";

            int aux = 1;

            Boolean r = false;

            log.Info($"DATOS DIFERIDO======> PLAZO DIFERIDO: {plazo}. VMINIMO: {valorMinimo} VTOTAL: {valorTotal}. VDIFERIDO: {valorDiferido} \n");

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            sMensajeErrorWebServices = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_TRANSA_DIFERIDOS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_id_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_minimo", OracleDbType.Decimal)).Value = valorMinimo.Replace(",", "");
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = valorTotal.Replace(",", "");
                myCMD.Parameters.Add(new OracleParameter("pn_valor_diferido", OracleDbType.Decimal)).Value = valorDiferido.Replace(",", "");
                myCMD.Parameters.Add(new OracleParameter("pv_forma_pago", OracleDbType.NVarchar2)).Value = formaPago;
                myCMD.Parameters.Add(new OracleParameter("pn_plazo", OracleDbType.Decimal)).Value = plazo;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = codigoMaquina;

                OracleParameter paramterID = myCMD.Parameters.Add("pn_secuencia_diferido", OracleDbType.Decimal);
                paramterID.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_tasa_nominal", OracleDbType.Decimal)).Value = tasaNominal;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOUTSecuenciaDiferido = paramterID.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterID.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }

                //--Tabla de amortizacion
                if (ds != null)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans1;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GUARDA_TC_TAB_AMORTIZA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = sOUTSecuenciaDiferido;
                        myCMD.Parameters.Add(new OracleParameter("pv_id_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
                        myCMD.Parameters.Add(new OracleParameter("pn_num_cuota", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["NUM_CUOTA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valor_cuota", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["VALOR_CUOTA"].ToString().Replace(",", "");
                        myCMD.Parameters.Add(new OracleParameter("pn_interes", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["INTERES"].ToString().Replace(",", "");
                        myCMD.Parameters.Add(new OracleParameter("pn_capital", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["CAPITAL"].ToString().Replace(",", "");
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["SALDO"].ToString().Replace(",", "");
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = codigoMaquina;
                        myCMD.Parameters.Add(new OracleParameter("pv_modulo", OracleDbType.NVarchar2)).Value = modulo;
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["TOTAL"].ToString().Replace(",", "");
                        myCMD.Parameters.Add(new OracleParameter("pn_total_interes", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["TOTAL_INTERES"].ToString().Replace(",", "");
                        myCMD.Parameters.Add(new OracleParameter("pn_valor_solca", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["VALOR_SOLCA"].ToString().Replace(",", "");
                        myCMD.Parameters.Add(new OracleParameter("pd_fecha_pago", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables[0].Rows[i]["FPAGO"].ToString()).ToString("dd/MM/yyyy")));


                        OracleParameter paramterErrorTab = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterErrorTab.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorTab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTab.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }
                //--


                //---LLAMADA AL WEB SERVICES
                (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContraseña, sSoapAccion, sTipoElemento, sDatosPago, out sRespuestas, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuestas.IndexOf("</return>");

                    sRespuestas = sRespuestas.Substring(iposX, iposY - iposX);

                    if (sRespuestas == "TRANSACCION EXITOSA")
                    {
                        myTrans1.Commit();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        sMensajeWS = sRespuestas;
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sEtiqueta + " - " + sMensajeError;
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //--28/06/2022
        //--TarjetasCredito/TCDiferidos.aspx
        public DataSet listaDiferidosTarjetas(string tipoBusqueda, string codigoSocio, string codigoUsuario, string numeroTarjeta, string fechaInicial, string fechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_LISTA_DIFERIDOS_TARJETAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuairo", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--29/06/2022
        //--TarjetasCredito/TCTajetasMOvimientos.aspx
        public DataSet movimientosTarjetas(string tipoBusqueda, string numeroTarjeta, string fechaInicial, string fechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_MOVIMIENTOS_TARJETAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***30/06/2022
        //****TarjetasCredito/TCCambioPin.aspx
        public Boolean guardarCambioPin(string numeroTarjeta, string pinActual, string pinNuevo, string proceso, string observaciones, string codigoEmpresa,
                                        string codigoSucursal, string codigoAgencia, string codigoUsuario, string codigoMaquina,

                                          //--DATOS WEB SERVICES
                                          string sURL, string sUsuario, string sContraseña, out string sMensajeErrorWebServices, out string sMensajeWS,
                                          out string sOUTSecuenciaPin, out string codigoError, out string sPVError, out string sError)
        {
            string sRespuestas, sMensajeError, sEtiqueta;
            sMensajeErrorWebServices = "";
            sOUTSecuenciaPin = "";
            sMensajeWS = "";
            codigoError = "";

            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            sMensajeErrorWebServices = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_CAMBIO_PIN";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_id_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
                myCMD.Parameters.Add(new OracleParameter("pn_pin_actual", OracleDbType.Decimal)).Value = pinActual;
                myCMD.Parameters.Add(new OracleParameter("pn_pin_nuevo", OracleDbType.Decimal)).Value = pinNuevo;
                myCMD.Parameters.Add(new OracleParameter("pv_proceso", OracleDbType.NVarchar2)).Value = proceso;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = observaciones;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = codigoMaquina;

                OracleParameter parameterSecuenciaPin = myCMD.Parameters.Add("pn_secuencia_pin", OracleDbType.Decimal);
                parameterSecuenciaPin.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOUTSecuenciaPin = parameterSecuenciaPin.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterSecuenciaPin.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }

                //--Cambiar pin
                (new clsWSCaptec())._cambioPin(sURL, sUsuario, sContraseña, out sRespuestas, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    var error = new JavaScriptSerializer().Deserialize<clsJSONPin>(sRespuestas);
                    codigoError = error.status.codigoRespuesta;
                    if (codigoError == "000")
                    {
                        myTrans1.Commit();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        sMensajeWS = codigoError + " " + error.status.mensajeRespuesta;
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sEtiqueta + " - " + sMensajeError;
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //--30/06/2022
        //--TarjetasCredito/TCCambioPin.aspx
        public DataSet listaCambioPin(string tipoBusqueda, string codigoSocio, string secuenciaPin, string numeroTarjeta, string fechaInicial, string fechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_LISTA_CAMBIO_PIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pin", OracleDbType.Decimal)).Value = secuenciaPin;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***30/06/2022
        //****TarjetasCredito/TCBloqueoDesbloquoe.aspx
        public Boolean guardarBloqueos(string codigoBloqueo, string numeroTarjeta, string observaciones, string proceso, string codigoEmpresa, string codigoSucursal,
                                       string codigoUsuario, string codigoMaquina,

                                       //--DATOS WEB SERVICES
                                       string sURL, string sUsuario, string sContraseña, string sSoapAccion, string sTipoElemento, string sDatosPago,
                                       out string sMensajeErrorWebServices, out string sMensajeWS, out string sOUTSecuenciaBloq,
                                       out string sPVError, out string sError)
        {
            string sRespuestas, sMensajeError, sEtiqueta;
            sMensajeErrorWebServices = "";
            sOUTSecuenciaBloq = "";
            sMensajeWS = "";

            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            sMensajeErrorWebServices = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_BLOQUEO_TARJETAS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_bloqueo", OracleDbType.Decimal)).Value = codigoBloqueo;
                myCMD.Parameters.Add(new OracleParameter("pv_id_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = observaciones;
                myCMD.Parameters.Add(new OracleParameter("pv_proceso", OracleDbType.NVarchar2)).Value = proceso;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = codigoMaquina;

                OracleParameter paramterSecBloq = myCMD.Parameters.Add("pn_secuencia_bloqueo", OracleDbType.Decimal);
                paramterSecBloq.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sOUTSecuenciaBloq = paramterSecBloq.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterSecBloq.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }

                //---LLAMADA AL WEB SERVICES

                (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContraseña, sSoapAccion, sTipoElemento, sDatosPago, out sRespuestas, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuestas.IndexOf("</return>");

                    sRespuestas = sRespuestas.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '|' };
                    string[] words = sRespuestas.Split(delimiterChars);

                    if (words.Length != 1)
                    {
                        sMensajeWS = sRespuestas;
                        myTrans1.Commit();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        sMensajeErrorWebServices = sRespuestas;
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sEtiqueta + " - " + sMensajeError;
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //--30/06/2022
        //--TarjetasCredito/TCBloqueoDesbloqueo.aspx
        public DataSet datosImpresionBloqueo(string secuenciaBloqueo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_DATOS_IMPRESION_BLOQUEO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_bloqueo", OracleDbType.Decimal)).Value = secuenciaBloqueo;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--14/07/2022
        //--TarjetasCredito/TCSolicitud.aspx
        public DataSet datosSocioSolicitud(string codigoEmpresa, string codigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_DATOS_SOCIO_SOLI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ING_EGR_TC_I", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ING_EGR_TC_E", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACT_PAS_TC_A", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACT_PAS_TC_P", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DIRECCION_ENTREGA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--28/04/2021
        //--TARJETASCREDITO/TCGenerarTarjetaCredito.aspx
        public Boolean guardarSolicitud(string codigoEmpresa, string numeroSolicitud, string codigoSocio, string fechaSolicitud, string codigoUsuEjecutivo, string cuenNumeroCuenta,
                                        string tipoCobro, string cupoSolicitud, string bin, string tipoPago, string nombrePlastico, string lugarDireccion, string direccion,
                                        string tieneGarante, string estadoTC, string observaciones, string codigoSucursal, string codigoAgencia, string email, string vinculado,
                                        string codigoTerminal, string codigoUsuario, string montoEndeudamiento, string cuotaPagar, string observacionesAclaratoria, string codigoSocioGarante,

                                        //--Calificacion Equifax
                                        string resultadoEvaluacion, string modelo, string segmentacion,
                                        string ingresos, string restaGastosFinancieros, string capacidadPago, string modeloTarjeta, string cupoSugerido,
                                        string scoreDeudor,

                                        //Recibe la informacion financiera del Socio y mas.
                                        DataSet ds,
                                        //--DATOS WEB SERVICES
                                        string sUrl, string sUsuario, string sContraseña, string sDatos, out string sCodigoCliente, out string sMensajeErrorWebServices,
                                        out string outNumeroSolicitud, out string sPVError, out string sError)
        {
            string sRespuesta, sMensajeError, sEtiqueta;

            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            sCodigoCliente = "";
            sMensajeErrorWebServices = "";
            outNumeroSolicitud = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_SOLICITUD_TC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;

                OracleParameter paramterNumSoli = myCMD.Parameters.Add("Pn_numero_solicitud", OracleDbType.NVarchar2, 200);
                paramterNumSoli.Direction = ParameterDirection.InputOutput;
                paramterNumSoli.Value = numeroSolicitud;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_solicitud", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaSolicitud).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario_ejecutivo", OracleDbType.Decimal)).Value = codigoUsuEjecutivo;
                myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = cuenNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_cobro", OracleDbType.NVarchar2)).Value = tipoCobro;
                myCMD.Parameters.Add(new OracleParameter("Pn_cupo_solicitado", OracleDbType.Decimal)).Value = cupoSolicitud;
                myCMD.Parameters.Add(new OracleParameter("Pn_bin", OracleDbType.Decimal)).Value = bin;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_pago", OracleDbType.NVarchar2)).Value = tipoPago;
                myCMD.Parameters.Add(new OracleParameter("Pv_nombre_plastico", OracleDbType.NVarchar2)).Value = nombrePlastico;
                myCMD.Parameters.Add(new OracleParameter("Pv_lugar_direccion", OracleDbType.NVarchar2)).Value = lugarDireccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_direccion", OracleDbType.NVarchar2)).Value = direccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_tiene_garante", OracleDbType.NVarchar2)).Value = tieneGarante;
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_tc", OracleDbType.NVarchar2)).Value = estadoTC;
                myCMD.Parameters.Add(new OracleParameter("Pv_obs", OracleDbType.NVarchar2, 500)).Value = observaciones;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2)).Value = email;
                myCMD.Parameters.Add(new OracleParameter("Pv_vinculado", OracleDbType.NVarchar2)).Value = vinculado;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_terminal", OracleDbType.NVarchar2)).Value = codigoTerminal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                outNumeroSolicitud = paramterNumSoli.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumSoli.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                for (int i = 0; i < ds.Tables["infofinancieraTC"].Rows.Count - 1; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;

                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_INF_FINANCIERA_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Monto_Endeudamiento", OracleDbType.Decimal)).Value = montoEndeudamiento;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuota_Paga", OracleDbType.Decimal)).Value = cuotaPagar;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CodActNegocio", OracleDbType.NVarchar2)).Value = ds.Tables["infofinancieraTC"].Rows[i]["Pv_CodActNegocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tamano_Negocio", OracleDbType.NVarchar2)).Value = ds.Tables["infofinancieraTC"].Rows[i]["Pv_Tamano_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Negocio", OracleDbType.Decimal)).Value = ds.Tables["infofinancieraTC"].Rows[i]["Pn_Codigo_Tipo_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Ingresos_Ventas_Contado", OracleDbType.Decimal)).Value = ds.Tables["infofinancieraTC"].Rows[i]["Pn_Ingresos_Ventas_Contado"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Recuperacion_Ctas_Cobrar", OracleDbType.Decimal)).Value = ds.Tables["infofinancieraTC"].Rows[i]["Pn_Recuperacion_Ctas_Cobrar"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Compras_Costos_ventas", OracleDbType.Decimal)).Value = ds.Tables["infofinancieraTC"].Rows[i]["Pn_Compras_Costos_ventas"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Mano_Obra_directa", OracleDbType.Decimal)).Value = ds.Tables["infofinancieraTC"].Rows[i]["Pn_Mano_Obra_directa"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Gastos_Empresa", OracleDbType.Decimal)).Value = ds.Tables["infofinancieraTC"].Rows[i]["Pn_Gastos_Empresa"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Deuda_Financiera_Negocio", OracleDbType.Decimal)).Value = ds.Tables["infofinancieraTC"].Rows[i]["Pn_Deuda_Financiera_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Nivel", OracleDbType.NVarchar2)).Value = ds.Tables["infofinancieraTC"].Rows[i]["Pv_Tipo_Nivel"].ToString();

                    OracleParameter paramterErrorInfFinan = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErrorInfFinan.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = Convert.ToString(paramterErrorInfFinan.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorInfFinan.Value);
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < ds.Tables["ingresosTC"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_INGRESOS_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2)).Value = ds.Tables["ingresosTC"].Rows[i]["Pv_Cue_Codigo"].ToString().Replace(",", ".");
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2)).Value = ds.Tables["ingresosTC"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = ds.Tables["ingresosTC"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 500)).Value = ds.Tables["ingresosTC"].Rows[i]["Pv_Observacion"].ToString();

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < ds.Tables["egresosTC"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_EGRESOS_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2)).Value = ds.Tables["egresosTC"].Rows[i]["Pv_Cue_Codigo"].ToString().Replace(",", ".");
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2)).Value = ds.Tables["egresosTC"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = ds.Tables["egresosTC"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 500)).Value = ds.Tables["egresosTC"].Rows[i]["Pv_Observacion"].ToString();

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < ds.Tables["activosTC"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_ACTIVOS_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2)).Value = ds.Tables["activosTC"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2)).Value = ds.Tables["activosTC"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = ds.Tables["activosTC"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 500)).Value = ds.Tables["activosTC"].Rows[i]["Pv_Observacion"].ToString();

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < ds.Tables["pasivosTC"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_PASIVOS_TC";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2)).Value = ds.Tables["pasivosTC"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2)).Value = ds.Tables["pasivosTC"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = ds.Tables["pasivosTC"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 500)).Value = ds.Tables["pasivosTC"].Rows[i]["Pv_Observacion"].ToString();

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                if (estadoTC == "R")
                {
                    for (int i = 0; i < ds.Tables["5C"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_INFTEC_5C";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                        myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_5C", OracleDbType.NVarchar2)).Value = ds.Tables["5C"].Rows[i]["CODIGO_CINCO_CS"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = ds.Tables["5C"].Rows[i]["OBSERVACIONES"].ToString();

                        OracleParameter paramterErrorInfoTec = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterErrorInfoTec.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorInfoTec.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorInfoTec.Value.ToString();
                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_CALIFICACION_EQUIFAX";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pv_resultado_evaluacion", OracleDbType.NVarchar2)).Value = resultadoEvaluacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_modelo", OracleDbType.NVarchar2)).Value = modelo;
                    myCMD.Parameters.Add(new OracleParameter("Pv_segmentacion", OracleDbType.NVarchar2)).Value = segmentacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_ingresos", OracleDbType.NVarchar2)).Value = ingresos;
                    myCMD.Parameters.Add(new OracleParameter("Pv_resta_gasto_financiero", OracleDbType.NVarchar2)).Value = restaGastosFinancieros;
                    myCMD.Parameters.Add(new OracleParameter("Pv_capacidad_pago", OracleDbType.NVarchar2)).Value = capacidadPago;
                    myCMD.Parameters.Add(new OracleParameter("Pv_modelo_tarjeta", OracleDbType.NVarchar2)).Value = modeloTarjeta;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cupo_sugerido", OracleDbType.NVarchar2)).Value = cupoSugerido;
                    myCMD.Parameters.Add(new OracleParameter("Pn_score_deudor", OracleDbType.Decimal)).Value = scoreDeudor;
                    myCMD.Parameters.Add(new OracleParameter("PV_OBS_GENERAL", OracleDbType.NVarchar2, 500)).Value = observacionesAclaratoria;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = codigoUsuario;

                    OracleParameter paramterErrorCali = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                    paramterErrorCali.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterErrorCali.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCali.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                if (tieneGarante == "S")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_GARANTES";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = outNumeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio_gar", OracleDbType.Decimal)).Value = codigoSocioGarante;
                    myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = 1;

                    OracleParameter paramterErrorCali = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                    paramterErrorCali.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterErrorCali.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCali.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--28/04/2021
        //--TARJETASCREDITO/TCGenerarTarjetaCredito.aspx
        public Boolean guardarInformeTecnicoTC(string codigoEmpresa, string codigoUsuario, string codigoSocio, string numeroSolicitud, string resultadoEvaluacion, string modelo, string segmentacion,
                                               string ingresos, string restaGastosFinancieros, string capacidadPago, string modeloTarjeta, string cupoSugerido,
                                               string scoreDeudor, string observacionesAclaratoria, DataSet ds, int existeSolicitud,

                                                //--DATOS SOLICITUD TC
                                                string sAccion, string sCodigoSucursal, string sTipoIdentificacion,
                                                string sNumeroIdentificacion, string sPrimerNombre, string sSegundoNombre, string sPrimerApellido, string sSegundoApellido,
                                                string sCodigoGenero, string sFechaNacimiento, string sCodigoEstadoCivil, string sCodigoNacionalidad, string sCodigoActividadEconomica,
                                                string sCodigoTablaIngresa, string sCodigoOficina, string sCodigoCiudad, string sCodigoEntregaTarjeta, string sCodigoEntregaEstado,
                                                string sCodigoDireccion1, string sDireccion1, string sCodigoTelefono1, string sNumeroTelefono1, string sCodigoDireccion2, string sDireccion2,
                                                string sCodigoTelefono2, string sNumeroTelefono2, string sEmail, string sTotalIngresos, string sNumeroCuenta,

                                               //--DATOS WEB SERVICES--
                                               string sUrl, string sUsuario, string sContraseña, string sDatos, out string sCodigoCliente, out string sMensajeErrorWebServices,
                                               out string sPVError, out string sError)
        {
            string sRespuesta, sMensajeError, sEtiqueta;

            Boolean r = false;

            sPVError = "";
            sError = "";
            sCodigoCliente = "";
            sMensajeErrorWebServices = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                for (int i = 0; i < ds.Tables["5C"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_INFTEC_5C";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_5C", OracleDbType.NVarchar2)).Value = ds.Tables["5C"].Rows[i]["CODIGO_CINCO_CS"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = ds.Tables["5C"].Rows[i]["OBSERVACIONES"].ToString();

                    OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_CALIFICACION_EQUIFAX";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
                myCMD.Parameters.Add(new OracleParameter("Pv_resultado_evaluacion", OracleDbType.NVarchar2)).Value = resultadoEvaluacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_modelo", OracleDbType.NVarchar2)).Value = modelo;
                myCMD.Parameters.Add(new OracleParameter("Pv_segmentacion", OracleDbType.NVarchar2)).Value = segmentacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_ingresos", OracleDbType.NVarchar2)).Value = ingresos;
                myCMD.Parameters.Add(new OracleParameter("Pv_resta_gasto_financiero", OracleDbType.NVarchar2)).Value = restaGastosFinancieros;
                myCMD.Parameters.Add(new OracleParameter("Pv_capacidad_pago", OracleDbType.NVarchar2)).Value = capacidadPago;
                myCMD.Parameters.Add(new OracleParameter("Pv_modelo_tarjeta", OracleDbType.NVarchar2)).Value = modeloTarjeta;
                myCMD.Parameters.Add(new OracleParameter("Pv_cupo_sugerido", OracleDbType.NVarchar2)).Value = cupoSugerido;
                myCMD.Parameters.Add(new OracleParameter("Pn_score_deudor", OracleDbType.Decimal)).Value = scoreDeudor;
                myCMD.Parameters.Add(new OracleParameter("PV_OBS_GENERAL", OracleDbType.NVarchar2, 500)).Value = observacionesAclaratoria;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = codigoUsuario;

                OracleParameter paramterErrorCali = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterErrorCali.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorCali.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCali.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //--

                if (existeSolicitud == 0)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABAR_SOLICITUD";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = sTipoIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_identificacion", OracleDbType.NVarchar2)).Value = sNumeroIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_primer_nombre", OracleDbType.NVarchar2)).Value = sPrimerNombre;
                    myCMD.Parameters.Add(new OracleParameter("Pv_segundo_nombre", OracleDbType.NVarchar2)).Value = sSegundoNombre;
                    myCMD.Parameters.Add(new OracleParameter("Pv_primer_apellido", OracleDbType.NVarchar2)).Value = sPrimerApellido;
                    myCMD.Parameters.Add(new OracleParameter("Pv_segundo_apellido", OracleDbType.NVarchar2)).Value = sSegundoApellido;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_GENERO", OracleDbType.NVarchar2)).Value = sCodigoGenero;
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_nacimiento", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaNacimiento).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_estado_civil", OracleDbType.NVarchar2)).Value = sCodigoEstadoCivil;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_nacionalidad", OracleDbType.NVarchar2)).Value = sCodigoNacionalidad;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_actividad_economica", OracleDbType.NVarchar2)).Value = sCodigoActividadEconomica;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_tabla_ingreso", OracleDbType.NVarchar2)).Value = sCodigoTablaIngresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_oficina", OracleDbType.NVarchar2)).Value = sCodigoOficina;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_ciudad", OracleDbType.NVarchar2, 200)).Value = sCodigoCiudad;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_entrega_tarjeta", OracleDbType.NVarchar2, 200)).Value = sCodigoEntregaTarjeta;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_entrega_estado_cuenta", OracleDbType.NVarchar2, 200)).Value = sCodigoEntregaEstado;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_direccion_1", OracleDbType.NVarchar2, 200)).Value = sCodigoDireccion1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_direccion_1", OracleDbType.NVarchar2, 200)).Value = sDireccion1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_telefono_1", OracleDbType.NVarchar2, 200)).Value = sCodigoTelefono1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_telefono_1", OracleDbType.NVarchar2, 200)).Value = sNumeroTelefono1;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_direccion_2", OracleDbType.NVarchar2, 200)).Value = sCodigoDireccion2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_direccion_2", OracleDbType.NVarchar2, 200)).Value = sDireccion2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cod_telefono_2", OracleDbType.NVarchar2, 200)).Value = sCodigoTelefono2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_numero_telefono_2", OracleDbType.NVarchar2, 200)).Value = sNumeroTelefono2;
                    myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2, 200)).Value = sEmail;
                    myCMD.Parameters.Add(new OracleParameter("Pn_total_ingresos", OracleDbType.Decimal)).Value = sTotalIngresos;
                    myCMD.Parameters.Add(new OracleParameter("Pn_numero_cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;

                    OracleParameter paramterErrorTC = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErrorTC.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterErrorTC.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTC.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }


                //--CONSUMO WEB SERVICES
                /*(new clsWSCaptec())._ConsumirWebServices(sUrl, sUsuario, sContraseña, "CreaClientePrincipal", "datos", sDatos, out sRespuesta, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuesta.IndexOf("</return>");

                    sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                    char[] delimiterChars = { '|' };
                    string[] words = sRespuesta.Split(delimiterChars);

                    if (words.Length != 1)
                    {
                        if (words[1] == "CLIENTE REGISTRADO")
                        {
                            sCodigoCliente = words[0];
                            myTrans.Commit();
                            cn.Close();
                            return r;
                        }
                        else
                        {
                            sMensajeErrorWebServices = words[0];
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        sMensajeErrorWebServices = sRespuesta;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sMensajeError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }*/

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : GUARDA INFORME TECNICO" + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--28/04/2021
        //--TARJETASCREDITO/TCGenerarTarjetaCredito.aspx
        public Boolean guardarInformeTecnicoTCFinan(string codigoEmpresa, string codigoUsuario, string codigoSocio, string numeroSolicitud, string resultadoEvaluacion, string modelo, string segmentacion,
                                                    string ingresos, string restaGastosFinancieros, string capacidadPago, string modeloTarjeta, string cupoSugerido,
                                                    string scoreDeudor, string observacionesAclaratoria, DataSet ds,

                                                    out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                for (int i = 0; i < ds.Tables["5C"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_INFTEC_5C";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_5C", OracleDbType.NVarchar2)).Value = ds.Tables["5C"].Rows[i]["CODIGO_CINCO_CS"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = ds.Tables["5C"].Rows[i]["OBSERVACIONES"].ToString();

                    OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_CALIFICACION_EQUIFAX";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
                myCMD.Parameters.Add(new OracleParameter("Pv_resultado_evaluacion", OracleDbType.NVarchar2)).Value = resultadoEvaluacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_modelo", OracleDbType.NVarchar2)).Value = modelo;
                myCMD.Parameters.Add(new OracleParameter("Pv_segmentacion", OracleDbType.NVarchar2)).Value = segmentacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_ingresos", OracleDbType.NVarchar2)).Value = ingresos;
                myCMD.Parameters.Add(new OracleParameter("Pv_resta_gasto_financiero", OracleDbType.NVarchar2)).Value = restaGastosFinancieros;
                myCMD.Parameters.Add(new OracleParameter("Pv_capacidad_pago", OracleDbType.NVarchar2)).Value = capacidadPago;
                myCMD.Parameters.Add(new OracleParameter("Pv_modelo_tarjeta", OracleDbType.NVarchar2)).Value = modeloTarjeta;
                myCMD.Parameters.Add(new OracleParameter("Pv_cupo_sugerido", OracleDbType.NVarchar2)).Value = cupoSugerido;
                myCMD.Parameters.Add(new OracleParameter("Pn_score_deudor", OracleDbType.Decimal)).Value = scoreDeudor;
                myCMD.Parameters.Add(new OracleParameter("PV_OBS_GENERAL", OracleDbType.NVarchar2, 500)).Value = observacionesAclaratoria;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = codigoUsuario;

                OracleParameter paramterErrorCali = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterErrorCali.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorCali.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCali.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //--

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : GUARDA INFORME TECNICO" + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--15/07/2022
        //--TarjetasCredito/TCSolicitud.aspx
        public DataSet recuperaDatosSolicitud(string codigoEmpresa, string codigoSocio, string numeroSolicitud, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_RECUPERA_SOLICITUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ING_EGR_TC_I", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ING_EGR_TC_E", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACT_PAS_TC_A", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACT_PAS_TC_P", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DIRECCION_ENTREGA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INFTEC_5C", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALIFICA_EQUIFAX", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--15/07/2022
        //--TarjetasCredito/TCSolicitud.aspx
        public DataSet busquedaSolicitud(string codigoEmpresa, string fechaInicial, string fechaFinal, string codigoSocio, string numeroSolicitud,
                                         string estadoCred, string tipoConsulta, string codigoUsuario, string codigoSucursal, string codigoCanal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_BUSCA_SOLICTUD_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado_cred", OracleDbType.NVarchar2)).Value = estadoCred;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_consulta", OracleDbType.NVarchar2)).Value = tipoConsulta;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = codigoCanal;

            myCMD.Parameters.Add("C_LISTA_SOL_TC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaSolicitudesPorTipo(string codigoEmpresa, string tipo, string tipoSolicitud, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_LISTA_BUSQ_SOLICITUD_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_consulta", OracleDbType.NVarchar2, 1)).Value = tipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_solicitud", OracleDbType.NVarchar2, 1)).Value = tipoSolicitud;
            myCMD.Parameters.Add("C_LISTA_SOL_TC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ObtenerSolicitudParaAprobacion(string codigoEmpresa, string codigoSocio, string numeroSolicitud, string estado, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_DATOS_APROB_CAPTEC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado_cred", OracleDbType.NVarchar2, 1)).Value = estado;
            myCMD.Parameters.Add("C_DAT_APROB_CAPTEC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean AprobarNegarSolicitudTarjetaCredito(string codigoEmpresa, string codigoSocio, string numeroSolicitud, string observaciones, string cupoAprobado, string codigoUsuarioModifica, string estado,
                                                          string modulo, string codigoSucursal, string codigoAgencia, string codigoMaquina, out string sPVError, out string sError)
        {
            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_APROBACION_TC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_cred", OracleDbType.NVarchar2)).Value = estado;
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = observaciones;
                myCMD.Parameters.Add(new OracleParameter("Pn_Cupo_Aprobado", OracleDbType.Decimal)).Value = cupoAprobado;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario_mod", OracleDbType.Decimal)).Value = codigoUsuarioModifica;
                myCMD.Parameters.Add(new OracleParameter("pv_modulo", OracleDbType.NVarchar2)).Value = modulo;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = codigoMaquina;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }

                myTrans.Commit();
                cn.Close();
                return true;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return false;
            }
        }

        public DataSet BuscarTarjetasRevisionTecnica(string codigoEmpresa, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_LISTA_BUSQ_IMPACT_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;

            myCMD.Parameters.Add("C_LISTA_IMPACT_TC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet BuscarTarjetasPorEntregar(string codigoEmpresa, string tipo, string filtro, out string sError)
        {
            int aux = 0;
            bool b = int.TryParse(filtro, out aux);

            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_LISTA_TC_ENTREGA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = (b) ? filtro : "0";
            myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 200)).Value = filtro;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2, 200)).Value = filtro;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = (b) ? filtro : "0";
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = tipo;

            myCMD.Parameters.Add("C_LISTA_TC_ENTREGA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean EnviarRevisionTecnicaTarjetaCredito(string codigoEmpresa, string codigoSocio, string numeroSolicitud, string usuario,
                                                        out string sPVError, out string sError)
        {
            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_IMPACT_TC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario_mod", OracleDbType.Decimal)).Value = usuario;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }

                myTrans.Commit();
                cn.Close();
                return true;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return false;
            }
        }

        public Boolean EntregarTarjetaCredito(string codigoEmpresa, string codigoSocio, string numeroSolicitud, string usuario,

                                              //--DATOS WEB SERVICES--
                                              string sURL, string sUsuario, string sContraseña, string sSoapAccionEntrega, string sTipoElementoEntrega, string sDatosPagoEntrega,
                                              string sSoapAccionActiva, string sTipoElementoActiva, string sDatosPagoActiva, out string sMensajeErrorWebServices,
                                              out string sPVError, out string sError)
        {
            string sRespuestas = "", sMensajeError, sEtiqueta;

            sPVError = "";
            sError = "";
            sMensajeErrorWebServices = "";


            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GRABA_ENTREGA_TC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario_mod", OracleDbType.Decimal)).Value = usuario;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }

                //---LLAMADA AL WEB SERVICES
                int iposY = 0;
                int iposX = 0;

                (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContraseña, sSoapAccionEntrega, sTipoElementoEntrega, sDatosPagoEntrega, out sRespuestas, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    iposX = sRespuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuestas.IndexOf("</return>");

                    sRespuestas = sRespuestas.Substring(iposX, iposY - iposX);

                    if (sRespuestas == "ENTREGADA")
                    {
                        (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContraseña, sSoapAccionActiva, sTipoElementoActiva, sDatosPagoActiva, out sRespuestas, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                        {
                            iposY = 0;
                            iposX = 0;

                            iposX = sRespuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                            iposY = sRespuestas.IndexOf("</return>");

                            sRespuestas = sRespuestas.Substring(iposX, iposY - iposX);

                            if (sRespuestas == "ACTIVADA")
                            {
                                myTrans.Commit();
                                cn.Close();
                                return true;
                            }
                            else
                            {
                                sMensajeErrorWebServices = "ACTIVA: " + sRespuestas;
                                myTrans.Rollback();
                                cn.Close();
                                return false;
                            }
                        }
                        else
                        {
                            sMensajeErrorWebServices = "ACTIVA: " + sEtiqueta + " - " + sMensajeError;
                            myTrans.Rollback();
                            cn.Close();
                            return false;
                        }
                    }
                    else
                    {
                        sMensajeErrorWebServices = "ENTREGA: " + sRespuestas;
                        myTrans.Rollback();
                        cn.Close();
                        return false;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = "ENTREGA: " + sEtiqueta + " - " + sMensajeError;
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError + sRespuestas;

                myTrans.Rollback();
                cn.Close();
                return false;
            }
        }

        public DataSet CargarDatosSucursal(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_LISTA_SUCURSALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_sucursal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet listaTarjetasEntregadas(string codigoEmpresa, string tipo, string filtro, out string sError)
        {
            int aux = 0;
            bool b = int.TryParse(filtro, out aux);

            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_LISTA_SOLICITUDES_ENTREGADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = (b) ? filtro : "0";
            myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 200)).Value = filtro;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2, 200)).Value = filtro;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = (b) ? filtro : "0";
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = tipo;

            myCMD.Parameters.Add("C_LISTA_SOLI_ENT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--24/08/2022
        public Boolean regresarPendiente(string codigoEmpresa, string codigoSocio, string numeroSolicitud, string estadoSolicitud, string codigoUsuario, out string sPVError, out string sError)
        {
            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_REGRESA_PENDIENTE_TC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Solicitud", OracleDbType.Decimal)).Value = numeroSolicitud;
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_cred", OracleDbType.NVarchar2)).Value = estadoSolicitud;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario_mod", OracleDbType.Decimal)).Value = codigoUsuario;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return false;
                }

                myTrans.Commit();
                cn.Close();
                return true;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return false;
            }
        }

        //--26/08/2022f
        //--TarjetasCredito/TCAvancesTarjedas.aspx
        public DataSet tablaAmortizacionTc(string numeroAutorizacion, string numeroTarjeta, string modulo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_BUSCA_TC_TAB_AMORTIZACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2)).Value = numeroAutorizacion;
            myCMD.Parameters.Add(new OracleParameter("pv_id_numero_tarjeta", OracleDbType.NVarchar2)).Value = numeroTarjeta;
            myCMD.Parameters.Add(new OracleParameter("pv_modulo", OracleDbType.NVarchar2)).Value = modulo;

            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        #region CARGAS MASIVAS
        //--22/08/2022
        //--TarjetasCredito/TCSolicitudMasivo.aspx
        public DataSet secuenciaCargaMasiva(out string sPVError, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_SECUENCIA_CARGA_MASIVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--22/08/2022
        //--TarjetasCredito/TCSolicitudMasivo.aspx
        public Boolean guardaCargaMasiva(string accion, DataTable dt, string codigoEmpresa, string codigoSucursal, string codigoAgencia,
                                         string codigoUsuario, string nombreMaquina, string numeroCarga, out string outCodigoSocio, out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";
            outCodigoSocio = "";

            int aux = 1;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    outCodigoSocio = dt.Rows[i]["C1"].ToString();

                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GUARDA_SOLICITUD_MASIVO";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = accion;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = dt.Rows[i]["C1"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_usuario_ejecutivo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C2"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = dt.Rows[i]["C3"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_tipo_cobro", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C4"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_cupo_solicitado", OracleDbType.Decimal)).Value = dt.Rows[i]["C5"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_bin", OracleDbType.Decimal)).Value = dt.Rows[i]["C6"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_tipo_pago", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C7"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_nombre_plastico", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C8"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_lugar_direccion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C9"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C10"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_observacion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C11"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_email", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C12"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_vinculado", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C13"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = nombreMaquina;
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_carga", OracleDbType.Decimal)).Value = numeroCarga;
                    myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;

                    OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        if (sError.Length != 0)
                            sError = sError + " CODIGO_SOCIO: " + outCodigoSocio;

                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    aux++;
                }

                myTrans.Commit();
                cn.Close();
                return r;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError + " CODIGO_SOCIO: " + outCodigoSocio;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //--23/08/2022
        //--TarjetasCredito/TCSolicitudMasivo.aspx
        public DataSet busquedaCargaMasiva(string tipoBusqueda, string fechaInicial, string fechaFinal, string numeroCarga, string estado, out string sPVError, out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_BUSCA_CARGAS_MASIVAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_numero_carga", OracleDbType.Decimal)).Value = numeroCarga;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = estado;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--25/08/2022
        //--TarjetasCredito/TCSolicitudMasivo.aspx
        public Boolean generarCargaMasiva(string codigoEmpresa, string numeroSolicitud, string codigoSocio, string fechaSolicitud, string codigoUsuEjecutivo,
                                         string numeroCuenta, string tipoCobro, string cupoSoicitado, string bin, string tipoPago, string nombrePlastico,
                                         string lugarDireccion, string direccion, string tieneGarante, string estadoTC, string Observaciones, string codigoSucursal,
                                         string codigoAgencia, string email, string vinculado, string nombreMaquina, string codigoUsuario, string canal, out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            int aux = 1;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_SOLICITUD_TC_MASIVO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;

                OracleParameter paramterNumSoli = myCMD.Parameters.Add("Pn_numero_solicitud", OracleDbType.NVarchar2);
                paramterNumSoli.Direction = ParameterDirection.InputOutput;
                paramterNumSoli.Value = numeroSolicitud;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_solicitud", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaSolicitud).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario_ejecutivo", OracleDbType.Decimal)).Value = codigoUsuEjecutivo;
                myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = numeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_cobro", OracleDbType.NVarchar2)).Value = tipoCobro;
                myCMD.Parameters.Add(new OracleParameter("Pn_cupo_solicitado", OracleDbType.Decimal)).Value = cupoSoicitado;
                myCMD.Parameters.Add(new OracleParameter("Pn_bin", OracleDbType.Decimal)).Value = bin;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_pago", OracleDbType.NVarchar2)).Value = tipoPago;
                myCMD.Parameters.Add(new OracleParameter("Pv_nombre_plastico", OracleDbType.NVarchar2)).Value = nombrePlastico;
                myCMD.Parameters.Add(new OracleParameter("Pv_lugar_direccion", OracleDbType.NVarchar2)).Value = lugarDireccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_direccion", OracleDbType.NVarchar2)).Value = direccion;
                myCMD.Parameters.Add(new OracleParameter("Pv_tiene_garante", OracleDbType.NVarchar2)).Value = tieneGarante;
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_tc", OracleDbType.NVarchar2)).Value = estadoTC;
                myCMD.Parameters.Add(new OracleParameter("Pv_obs", OracleDbType.NVarchar2, 1000)).Value = Observaciones;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2)).Value = email;
                myCMD.Parameters.Add(new OracleParameter("Pv_vinculado", OracleDbType.NVarchar2)).Value = vinculado;
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_terminal", OracleDbType.NVarchar2)).Value = nombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = canal;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    if (sError.Length != 0)

                        myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myTrans.Commit();
                cn.Close();
                return r;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }
        #endregion

        //--05/10/2022
        //--TarjetasCredito/PopupTCBusquedaSolicitudes.aspx
        public DataSet tiposCanal(string codigoUsuario, string codigoSucursal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_TIPOS_CANAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;

            myCMD.Parameters.Add("C_CANAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--21/11/2022
        //--TarjetasCredito/TCSolicitud.aspx
        public Boolean guardaComentariosGestionTC(string sCodigoUsuario, string sCodigoEmpresa, string sNumeroSolicitud, string sComentario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_GRABAR_COMENTARIOS_GESTION", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal, 200)).Value = sNumeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pv_comentario", OracleDbType.NVarchar2, 5000)).Value = sComentario;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.Decimal);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //--21/11/2022
        //--TarjetasCredito/TCSolicitud.aspx
        public DataSet listarComentariosGestionTC(string sNumeroSolicitud, string sCodigoEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_BUSCA_GESTIONTC_SOLICITUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--09/01/2022
        //--TarjetasCredito/ActualizacionTipoPagoTC.aspx
        public DataSet ObtenerDatosTipoPagoTCSocio(string sCodigoSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"select
                                    tst.codigo_socio,
                                    s.MCLI_APELLIDO_PAT||' '||s.MCLI_APELLIDO_MAT||' '||s.MCLI_NOMBRES AS nombre_socio,
                                    s.MCLI_NUMERO_ID,
                                    DECODE(tst.ESTADO_CRED,'A','Aprobada','E','Entregada') AS estado_tc,
                                    tst.ESTADO_CRED,
                                    tst.TIPO_PAGO AS codigo_tipo_pago,
                                    DECODE(tst.TIPO_PAGO,'1', 'Mínimo', '2', 'Pago total') AS tipo_pago
                                from TC_SOLICITUD_TC tst
                                INNER JOIN socios s ON
                                s.codigo_socio = tst.codigo_socio
                                AND s.codigo_empresa = :COD_EMPRESA
                                WHERE tst.CODIGO_SOCIO = :COD_SOCIO AND ESTADO_CRED IN ('A','E')";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("COD_EMPRESA", sCodigoEmpresa);
            myCMD.Parameters.Add("COD_SOCIO", sCodigoSocio);

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean updateTipoPagoTCSocio(string sCodigoSocio, string sTipoPago, string sTerminal, string sCanal, string sModificaTipoPago, string sCodigoUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            Boolean r = false;
            try
            {
                if (sModificaTipoPago == "1")
                {
                    myCMD = new OracleCommand();
                    myCMD.CommandText = "PK_SERVICIOS_WEB2.P_ACTUALIZAR_TIPO_PAGOTC_SOCIO";
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Int32)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("pv_tipo_pago", OracleDbType.Int16)).Value = sTipoPago;

                    OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.Decimal);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                    if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SERVICIOS_WEB2.P_MANT_HISTORICO_TIPO_PAGOTC_SOCIO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Int32)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_pago", OracleDbType.Int16)).Value = sTipoPago;
                myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Int16)).Value = sCanal;
                myCMD.Parameters.Add(new OracleParameter("pn_modifica_tipo_pago", OracleDbType.NVarchar2, 500)).Value = sModificaTipoPago;

                OracleParameter paramterError3 = myCMD.Parameters.Add("Pv_error", OracleDbType.Decimal);
                paramterError3.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Int32)).Value = sCodigoUsuario;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError3.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }

        }

        //--11/01/2022
        //--TarjetasCredito/TCAprobacionTarjetaCredito.aspx
        public DataSet ObtenerDatosSolictudTCSocio(string sCodigoSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT *
                                    FROM TC_SOLICITUD  ts
                                    WHERE ts.CODIGO_SOCIO = :COD_SOCIO
                                    AND ts.FECHA_SISTEMA = (SELECT max(FECHA_SISTEMA) FROM TC_SOLICITUD WHERE CODIGO_SOCIO = ts.CODIGO_SOCIO AND CODIGO_EMPRESA = 1)
                                    AND CODIGO_EMPRESA = :COD_EMPRESA";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("COD_SOCIO", sCodigoSocio);
            myCMD.Parameters.Add("COD_EMPRESA", sCodigoEmpresa);

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ValidaSocioTieneTC(string sCodigoSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"select count(*) AS tiene_tarjeta from TC_TARJETAS_ACTIVAS tta WHERE CODIGO_SOCIO = :COD_SOCIO AND CODIGO_EMPRESA = :COD_EMPRESA AND ESTADO_TARJETA=0";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("COD_SOCIO", sCodigoSocio);
            myCMD.Parameters.Add("COD_EMPRESA", sCodigoEmpresa);

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ValidaSolicitudTC(string sCodigoSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT count(*) AS tiene_solicitud FROM TC_SOLICITUD ts WHERE CODIGO_SOCIO= :COD_SOCIO AND CODIGO_EMPRESA = :COD_EMPRESA";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("COD_SOCIO", sCodigoSocio);
            myCMD.Parameters.Add("COD_EMPRESA", sCodigoEmpresa);

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ObtieneCodigoClienteCaptec(string sCodigoSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT * FROM coopcrea.tc_solicitud WHERE codigo_socio = :COD_SOCIO AND codigo_empresa = :COD_EMPRESA";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("COD_SOCIO", sCodigoSocio);
            myCMD.Parameters.Add("COD_EMPRESA", sCodigoEmpresa);

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ObtieneDatosWeb(string sCodigo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_crea_servicios.P_OBTENER_TOKEN_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigo;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ObtieneDatosDesencriptados(string sCodigoSocio, string sCedula, out string resultado, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_crea_servicios.P_DESENCRIPTA_WEB_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cedula", OracleDbType.NVarchar2, 200)).Value = sCedula;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramResult = myCMD.Parameters.Add("Pn_resultado", OracleDbType.NVarchar2, 5000);
            paramResult.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            resultado = paramResult.Value.ToString().ToUpper().Equals("NULL") ? "" : paramResult.Value.ToString();

            return dt;
        }

        //--Listado de Agencias de la Ciudad de Cuenca, para habiltar opciones de entrega TC
        public DataSet AgenciasCuenca(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"select codigo_sucursal, descripcion nombre from coopcrea.sifv_sucursales where codigo_provincia=1
                                and upper(ciudad)=upper('cuenca')
                                and upper(zona)=upper('azuay')
                                and codigo_sucursal not in (0, 15, 16, 17)
                                and codigo_empresa = :COD_EMPRESA
                                order by codigo_sucursal";

            myCMD.CommandType = CommandType.Text;
            myCMD.Parameters.Add("COD_EMPRESA", sCodigoEmpresa);
            return DevolverDataSet(myCMD, out sError);
        }

        //--Listado de Ciudades en las que la Cooperativa tiene Agencias
        public DataSet CiudadesAgencias(out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT
                                    ROWNUM      codigo,
                                    descripcion ciudad
                                FROM
                                    coopcrea.sifv_ciudades c
                                WHERE
                                        c.codigo_pais = 1
                                    AND c.codigo_ciudad IN (
                                        SELECT
                                            codigo_ciudad
                                        FROM
                                            coopcrea.sifv_sucursales
                                        WHERE
                                                codigo_pais = c.codigo_pais
                                            AND codigo_provincia = c.codigo_provincia
                                            AND codigo_ciudad = c.codigo_ciudad
                                    )
                                ORDER BY
                                    c.descripcion";

            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet SucursalesAgencias(out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT
                                    ROWNUM      codigo,
                                    descripcion ciudad
                                FROM
                                    coopcrea.sifv_ciudades c
                                WHERE
                                        c.codigo_pais = 1
                                    AND c.codigo_ciudad IN (
                                        SELECT
                                            codigo_ciudad
                                        FROM
                                            coopcrea.sifv_sucursales
                                        WHERE
                                                codigo_pais = c.codigo_pais
                                            AND codigo_provincia = c.codigo_provincia
                                            AND codigo_ciudad = c.codigo_ciudad
                                    )
                                ORDER BY
                                    c.descripcion";

            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }

        public bool p_guardar_soli_negada(string sCodigoSocio, string sCodigoEmpresa, string sEstado, string sCodigoCanal, string sCodigoSucursal, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACTURACION.p_ingreso_fact_cliente";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.Decimal)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = sCodigoCanal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.NVarchar2, 13)).Value = sCodigoSucursal;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }




        public DataSet datosSocioModelo(string codigoEmpresa, string codigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("COOPCREA.PK_TARJETAS_CREDITO_MODELO.P_DATOS_SOCIO_MODELO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DIRECCION_ENTREGA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        public Boolean GuardaSoliNegadas(string sCodigoSocio, string sCodigoEmpresa, string sEstado, string sCodigoCanal, string sCodigoSucursal,
                                         string sTipoSolicitud, string sEstadoSolicitud, out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "COOPCREA.PK_TARJETAS_CREDITO_MODELO.p_soli_negadas_rechazadas_modelo";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 50)).Value = sEstado;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = sCodigoCanal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_tipo_solicitud", OracleDbType.NVarchar2, 2)).Value = sTipoSolicitud;
                myCMD.Parameters.Add(new OracleParameter("pn_estado_solicitud", OracleDbType.NVarchar2, 2)).Value = sEstadoSolicitud;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    myTrans.Commit();
                    cn.Close();
                    return r;
                }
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        public DataSet CargarEstados(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("coopcrea.PK_TARJETAS_CREDITO_MODELO.P_ESTADOS_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("c_estados", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet obtenerAnalisis(string sCodigoSocio, string sPaso, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("coopcrea.PK_TARJETAS_CREDITO_MODELO.P_AnalisisAuditoria_SEL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_paso", OracleDbType.Decimal)).Value = sPaso;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet getObtieneTCPreaprobadas(string sSucursal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO_MODELO.p_tc_preaprobadas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigoSucursal", OracleDbType.Decimal)).Value = sSucursal;
            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        public DataSet getObtieneEstadoTCPreaprobadas(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO_MODELO.p_estado_tc_preaprobadas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        public Boolean setRegistraRechazoTCPreaprobadas(string codigo_socio, string codigo_empresa, string solicitud_estado, string codigo_canal, string codigo_sucursal,
                                                        string tipo_solicitud, string estado_solicitud, string observacion, string id_solicitud, string estado_solic_modelo, out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "COOPCREA.PK_TARJETAS_CREDITO_MODELO.p_ingresa_motivo_rechazo_tc";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigo_socio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigo_empresa;
                myCMD.Parameters.Add(new OracleParameter("pv_solicitud_estado", OracleDbType.NVarchar2, 2)).Value = solicitud_estado;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = codigo_canal;
                myCMD.Parameters.Add(new OracleParameter("pn_id_sucursal", OracleDbType.Decimal)).Value = codigo_sucursal;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_solicitud", OracleDbType.NVarchar2, 1)).Value = tipo_solicitud;
                myCMD.Parameters.Add(new OracleParameter("pv_estado_solicitud", OracleDbType.NVarchar2, 1)).Value = estado_solicitud;
                myCMD.Parameters.Add(new OracleParameter("pv_observacion", OracleDbType.NVarchar2, 700)).Value = observacion;
                myCMD.Parameters.Add(new OracleParameter("pv_prem_id", OracleDbType.NVarchar2, 700)).Value = id_solicitud;
                myCMD.Parameters.Add(new OracleParameter("pv_estd_solic_modelo", OracleDbType.NVarchar2, 10)).Value = estado_solic_modelo;


                OracleParameter paramterError = myCMD.Parameters.Add("pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    myTrans.Commit();
                    cn.Close();
                    return r;
                }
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }

        }

        public Boolean ActualizarEstSoli(string sCodigoSocio, string sEstado, out string sPVError, out string sError)
        {
            Boolean r = false;

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "COOPCREA.PK_TARJETAS_CREDITO_MODELO.P_ACTUALIZA_SOLICITUD_MOD";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pv_esta_soli", OracleDbType.NVarchar2)).Value = sEstado;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    myTrans1.Commit();
                    cn.Close();
                    return r;
                }
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        public Boolean ActualizaPreaprobadosSolCT(string estado, long id, string codigoSocio, out string sError)
        {
            Boolean success;
            sError = "";
            var query = "update coopcrea.tc_preaprobadas_modelo set TPREM_FECHA_ESTADO = sysdate,  TPREM_ESTADO_SOLICITUD=:estado_solicitud where TPREM_ID = :id";
            try
            {
                OracleCommand cmd = new OracleCommand()
                {
                    Connection = cn,
                    CommandText = query,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                cmd.Parameters.Add(":estado_solicitud", OracleDbType.NVarchar2, estado, ParameterDirection.Input);
                cmd.Parameters.Add(":id", OracleDbType.Decimal, id, ParameterDirection.Input);
                success = GrabarActualizarEliminar(cmd, out sError);
                return success;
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
                success = false;
                return success;
            }
        }

        public DataSet ListaSolicitudesModelo(out string sError)
        {

            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO_MODELO.P_LISTA_BUSQ_SOLICITUD_TC_MODELO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_LISTA_SOL_TC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet getObtieneSucursalCiudad(string sCiudadNombre, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("COOPCREA.PK_TARJETAS_CREDITO_MODELO.P_DATOS_SUCURSALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_ciudad", OracleDbType.NVarchar2)).Value = sCiudadNombre;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        public Boolean GuardaImpresionDoc(string sNumeroSoli, string sCodigoDocumento, out string sPVError, out string sError)
        {
            Boolean r = false;

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "COOPCREA.PK_TARJETAS_CREDITO_MODELO.p_impresion_documentos";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_numero_solicitud", OracleDbType.Decimal)).Value = sNumeroSoli;
                myCMD.Parameters.Add(new OracleParameter("pn_tipo_documento", OracleDbType.Decimal)).Value = sCodigoDocumento;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    myTrans.Commit();
                    cn.Close();
                    return r;
                }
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        public DataSet CargarDocumentos(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("coopcrea.PK_TARJETAS_CREDITO_MODELO.P_DOCUMENTOS_TC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("c_documentos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //--22/01/2024
        //--TarjetasCredito/TCSociosRecompensas.aspx
        public DataSet buscaRecompensas(string tipoBusqueda, string paraNumber, string paraVarchar, string fechaInicial, string fechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_BUSCA_RECOMPENSAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_param_number", OracleDbType.Decimal)).Value = paraNumber;
            myCMD.Parameters.Add(new OracleParameter("pv_param_varchar", OracleDbType.NVarchar2)).Value = paraVarchar;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_RECOMPENSAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        //--22/01/2024
        //--TarjetasCredito/TCSociosRecompensas.aspx
        public DataSet buscaDatosImpRecompensas(string codigoRecompensa, string codigoEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_DATOS_IMP_RECOMPENSAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_recompensa", OracleDbType.Decimal)).Value = codigoRecompensa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;

            myCMD.Parameters.Add("C_DATOS_IMP_RECOM", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--22/01/2024
        //--TarjetasCredito/TCSociosRecompensas.aspx
        public Boolean guardarRecompensas(string accion, string codigoSocio, string idNumeroTarjeta, string tipoTarjeta, string valorPlan,
                                          string fechaVigencia, string codigoEmpresa, string codigoAgencia, string codigoSucursal,
                                          string codigoUsuario, string nombreMaquina, string estado, string codigoCanal, string inputCodigoRecompensas,

                                          //--DATOS WEB SERVICES
                                          string sURL, string sUsuario, string sContrasena, string sSoapAccion, string sTipoElemento, string sDatosRecompensa,
                                          out string sMensajeErrorWebServices, out string sMensajeWS,
                                          out string outputCodigoRecompensas, out string sPVError, out string sError)
        {
            string sRespuestas = "", sMensajeError, sEtiqueta;

            sMensajeErrorWebServices = "";
            sMensajeWS = "";
            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            outputCodigoRecompensas = "";

            try
            {

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TARJETAS_CREDITO.P_GUARDA_RECOMPENSAS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = accion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_persona", OracleDbType.Decimal)).Value = codigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pv_id_numero_tarjeta", OracleDbType.NVarchar2)).Value = idNumeroTarjeta;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_tarjeta", OracleDbType.NVarchar2)).Value = tipoTarjeta;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_plan", OracleDbType.Decimal)).Value = valorPlan;
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaVigencia).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = nombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = estado;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = codigoCanal;

                OracleParameter paramterCodRecomp = myCMD.Parameters.Add("pn_codigo_recompensa", OracleDbType.Decimal);
                paramterCodRecomp.Direction = ParameterDirection.InputOutput;
                paramterCodRecomp.Value = inputCodigoRecompensas;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                outputCodigoRecompensas = paramterCodRecomp.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodRecomp.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                //---LLAMADA AL WEB SERVICES
                (new clsWSCaptec())._ConsumirWebServices(sURL, sUsuario, sContrasena, sSoapAccion, sTipoElemento, sDatosRecompensa, out sRespuestas, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = sRespuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = sRespuestas.IndexOf("</return>");

                    sRespuestas = sRespuestas.Substring(iposX, iposY - iposX);

                    if (sRespuestas == "AFILIACION EXITOSA")
                    {
                        myTrans.Commit();
                        cn.Close();
                        return r;
                    }
                    else
                    {
                        sMensajeWS = sRespuestas;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensajeErrorWebServices = sEtiqueta + " - " + sMensajeError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError + sRespuestas;

                myTrans.Rollback();
                cn.Close();
                return false;
            }
        }

        public DataSet ObtenerDatosBatch(string codigoProducto, string codigoBatchId, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONFIGURACION_BATCH.P_LISTAR_HORAS_BATCH", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = codigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_batch_id", OracleDbType.Decimal)).Value = codigoBatchId;

            myCMD.Parameters.Add("C_DATOS_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ListarHorasCorteBatch(out string sError)
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"select rownum||' '||'CORTE' SEQ_CORTE, hb.*  from coopcrea.conf_horario_batch hb where hb.estado = 1 order by hb.codigo_horario_batch",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontraron registros de horas de corte, cobros automaticos.";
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

        //--22/02/2024
        //--TarjetasCredito/TCParametrizacionDebitoAutomatico.aspx
        public Boolean EliminarHorarioBatch(int codigoCabcera, int codigoDetalle, int codigoProducto, int codigoBatchId, string sCodigoUsuario, string hora, string minutos, string segundos, out int codigoError, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            codigoError = 0;
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CONFIGURACION_BATCH.P_ELIMINAR_HORARIO_BATCH";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = codigoProducto;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_cabecera", OracleDbType.Decimal)).Value = codigoCabcera;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_detalle", OracleDbType.Decimal)).Value = codigoDetalle;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_batch_id", OracleDbType.Decimal)).Value = codigoBatchId;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_hora", OracleDbType.Decimal)).Value = hora;
                myCMD.Parameters.Add(new OracleParameter("pv_minutos", OracleDbType.Decimal)).Value = minutos;
                myCMD.Parameters.Add(new OracleParameter("pv_segundos", OracleDbType.Decimal)).Value = segundos;


                OracleParameter paramterCodError = myCMD.Parameters.Add("pn_codigo_error", OracleDbType.Decimal);
                paramterCodError.Direction = ParameterDirection.InputOutput;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                string codigoErrorAux = paramterCodError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodError.Value.ToString();
                codigoError = Convert.ToInt32(codigoErrorAux);
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (codigoError != 0)
                {
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        r = false;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return r;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return false;
            }
        }

        //--22/02/2024
        //--TarjetasCredito/TCParametrizacionDebitoAutomatico.aspx
        public Boolean RegistrarHorarioBatch(string cabeceraDetalle, int codigoCabecera, int codigoBatchId, int codigoProducto, string hora, string minutos, string segundos,
                                             out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";
            Boolean insert = false;

            try
            {
                if (cabeceraDetalle.Equals("DETALLE"))
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CONFIGURACION_BATCH.P_REGISTRA_BATCH_DETALLE";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_cabecera", OracleDbType.Decimal)).Value = codigoCabecera;
                    myCMD.Parameters.Add(new OracleParameter("pn_horario_batch_id", OracleDbType.Decimal)).Value = codigoBatchId;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = codigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("pv_hora", OracleDbType.NVarchar2)).Value = hora;
                    myCMD.Parameters.Add(new OracleParameter("pv_minutos", OracleDbType.NVarchar2)).Value = minutos;
                    myCMD.Parameters.Add(new OracleParameter("pv_segundos", OracleDbType.NVarchar2)).Value = segundos;


                    OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    insert = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    log.Info("pverror...:" + paramterError.Value.ToString());
                    sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                    if (!insert || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        insert = false;
                        myTrans.Rollback();
                        cn.Close();
                        return insert;
                    }
                }
                else
                {
                    //--Solo registrar cabecera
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return false;
            }
        }

        //--22/02/2024
        //--TarjetasCredito/TCParametrizacionDebitoAutomatico.aspx
        public Boolean ActualizarHorarioBatch(string cabeceraDetalle, int codigoCabecera, int codigoDetalle, int codigoBatchId, int codigoProducto,
                                              string hora, string minutos, string segundos, string diasMes, string mes, string diaSemana,
                                              string anio, out int codigoError, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            codigoError = 0;
            sPVError = "";
            Boolean update;

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CONFIGURACION_BATCH.P_ACTUALIZAR_CABECERA_DETALLE_BATCH";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2)).Value = cabeceraDetalle; //Indica si actualiza (CABECERA ó DETALLE)
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_cabecera", OracleDbType.Decimal)).Value = codigoCabecera;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_detalle", OracleDbType.Decimal)).Value = codigoDetalle;
                myCMD.Parameters.Add(new OracleParameter("pn_horario_batch_id", OracleDbType.Decimal)).Value = codigoBatchId;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = codigoProducto;
                myCMD.Parameters.Add(new OracleParameter("pv_hora", OracleDbType.NVarchar2)).Value = hora;
                myCMD.Parameters.Add(new OracleParameter("pv_minutos", OracleDbType.NVarchar2)).Value = minutos;
                myCMD.Parameters.Add(new OracleParameter("pv_segundos", OracleDbType.NVarchar2)).Value = segundos;
                myCMD.Parameters.Add(new OracleParameter("pv_diames", OracleDbType.NVarchar2)).Value = diasMes;
                myCMD.Parameters.Add(new OracleParameter("pv_mes", OracleDbType.NVarchar2)).Value = mes;
                myCMD.Parameters.Add(new OracleParameter("pv_diasemana", OracleDbType.NVarchar2)).Value = diaSemana;
                myCMD.Parameters.Add(new OracleParameter("pv_anio", OracleDbType.NVarchar2)).Value = anio;

                OracleParameter paramterCodError = myCMD.Parameters.Add("pn_codigo_error", OracleDbType.Decimal);
                paramterCodError.Direction = ParameterDirection.InputOutput;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                update = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                string codigoErrorAux = paramterCodError.Value.ToString().ToUpper().Equals("NULL") ? "0" : paramterCodError.Value.ToString();
                log.Info("codigo error aux...:" + codigoErrorAux);
                log.Info("codigo error...:" + paramterCodError.Value.ToString());
                log.Info("pverror...:" + paramterError.Value.ToString());
                codigoError = Convert.ToInt32(codigoErrorAux);
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (codigoError != 0)
                {
                    if (!update || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        update = false;
                        myTrans.Rollback();
                        cn.Close();
                        return update;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return update;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError + sPVError;

                myTrans.Rollback();
                cn.Close();
                return false;
            }
        }

        public DataSet ListadoEjecucionPagosBatch(String fechaActual, out string sError)
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT
                                        'OK'     tipo,
                                        COUNT(*) total
                                    FROM
                                        coopcrea.tc_batch_cobros_tc
                                    WHERE
                                            status_pago = 0
                                        AND trunc(fecha_proceso) = TO_DATE(:fecha_consulta, 'dd/mm/yyyy')
                                    UNION
                                    SELECT
                                        'PENDIENTE' tipo,
                                        COUNT(*)    total
                                    FROM
                                        coopcrea.tc_batch_cobros_tc
                                    WHERE
                                            status_pago = 1
                                        AND trunc(fecha_proceso) = TO_DATE(:fecha_consulta, 'dd/mm/yyyy')
                                    UNION
                                    SELECT
                                        'ERROR'  tipo,
                                        COUNT(*) total
                                    FROM
                                        coopcrea.tc_batch_cobros_tc
                                    WHERE
                                        status_pago IN ( 2, 3 )
                                        AND trunc(fecha_proceso) = TO_DATE(:fecha_consulta, 'dd/mm/yyyy')",

                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":fecha_consulta", OracleDbType.NVarchar2, fechaActual, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "No se encontraron registros los cobros automaticos.";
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

        public DataSet ListadoReportePagosBatch(string fechaPago, String fechaProceso, out string sError)
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = @"SELECT
                                    a.identificacion,
                                    a.nombres,
                                    a.hora_corte,
                                    a.valor_total                                                 deuda_total,
                                    a.valor_debitado                                              valor_recaudado,
                                    a.valor_pendiente,
                                    --a.estado_tarjeta                                              AS estado,
                                    JSON_VALUE(tr.json_response, '$.sPayload.estadoPlastico')     AS estado,
                                    a.nro_dias_mora,
                                    a.telefono,
                                    decode(a.status_pago, 0, 'PAGO TOTAL', 1, 'PAGO PARCIAL',
                                           2, 'ERROR PAGO', 3, 'PAGO PENDIENTE')                  AS estado_pago,
                                    upper(coopcrea.f_nombre_sucursal(a.codigo_sucursal))          AS agencia,
                                    a.fecha_pago,
                                    CASE
                                        WHEN status_pago = 0   THEN
                                            a.mensaje_pago
                                        WHEN a.status_pago = 1 THEN
                                            'PAGO PARCIAL: Valor debitado '
                                            || to_char(a.valor_debitado, '$999,999,999.99')
                                            || ', queda pendiente, '
                                            || to_char(a.valor_pendiente, '$999,999,999.99')
                                        ELSE
                                            (
                                                SELECT
                                                    to_char(dbms_lob.substr(descripcion_error, 4000, 1))
                                                FROM
                                                    coopcrea.tc_batch_cobros_errores
                                                WHERE
                                                        identificacion = a.identificacion
                                                    AND id_proceso = a.id_proceso
                                            )
                                    END                                                           mensaje_pago,
                                    JSON_VALUE(tr.json_response, '$.sPayload.saldoMinimo')        saldo_minimo_captec,
                                    JSON_VALUE(tr.json_response, '$.sPayload.valorPendientePago') saldo_total_captec
                                FROM
                                         coopcrea.tc_batch_cobros_tc a
                                    INNER JOIN coopcrea.tc_batch_tramas_in_out tr ON a.id_proceso = tr.id_proceso
                                                                                     AND tr.endpoint = 'ServiciosTCService.svc/ConsultaSaldosTC'
                                WHERE
                                        fecha_pago = to_date(:fecha_pago, 'dd/mm/yyyy')
                                    AND a.valor_total <> 0
                                    AND trunc(a.fecha_proceso) = TO_DATE(:fecha_proceso, 'dd/mm/yyyy')",
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":fecha_pago", OracleDbType.NVarchar2, fechaPago, ParameterDirection.Input);
                myCMD.Parameters.Add(":fecha_proceso", OracleDbType.NVarchar2, fechaProceso, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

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

        public DataSet ObtenerFechaPago(out string sError, string fecha = "")
        {
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,

                    CommandText = clsQuerysTarjetasCredito.SQL_FECHAS_TC,

                    CommandType = CommandType.Text,
                    BindByName = true
                };

                DateTime now = DateTime.Now;

                if (!String.IsNullOrEmpty(fecha))
                {
                    now = DateTime.ParseExact(fecha, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                }

                myCMD.Parameters.Add(":fecha", OracleDbType.Date, now, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "FECHA PAGO: No se encontró la fecha de pago.";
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


        //--30/06/2023
        //--TarjetasCredito/TCConsultasTarjeta.asox
        public DataSet historialTarjetas(string codigoSocio, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TARJETAS_CREDITO.P_HISTORIAL_TARJETAS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("C_HISTORIAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }
    }

}
