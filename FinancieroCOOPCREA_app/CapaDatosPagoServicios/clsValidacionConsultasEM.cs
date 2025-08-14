using CapaDatosObjetos;
using CapaWebService;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosPagoServicios
{
    public class clsValidacionConsultasEM
    {
        public void getDataContabilidadDebito(string entidad,
            out string outCodigoProductoTN, out string outCodigoTransaccionTN, out string outCodigoConceptoTN,
            out string outCodigoProductoCMS, out string outCodigoTransaccionCMS, out string outCodigoConceptoCMS,
            out string outCodigoProductoDT, out string outCodigoTransaccionDT, out string outCodigoConceptoDT,
            out string outCuentaDeposito, out string outValorComision, 
            out string sMensajeError, out string sEtiqueta, objGeneral objGen)
        {
            // Nota de debito Socio 17
            outCodigoProductoDT = "";
            outCodigoTransaccionDT = "";
            outCodigoConceptoDT = "";
            // data de credito Entidad 23
            outCodigoProductoTN = "";
            outCodigoTransaccionTN = "";
            outCodigoConceptoTN = "";
            // data comision 19
            outCodigoProductoCMS = "";
            outCodigoTransaccionCMS = "";
            outCodigoConceptoCMS = "";

            //datos Comision
            outCuentaDeposito = "";
            outValorComision = "";

            sEtiqueta = "";
            sMensajeError = "";
            string sPVError, sError;

            try
            {
                DataSet ds = (new clsConsultaPagoServicios(objGen)).ContabilidadWeb(entidad, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                // Valores Debito al Socio
                                if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "17")
                                {
                                    outCodigoProductoTN = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                    outCodigoTransaccionTN = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                    outCodigoConceptoTN = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                                }
                                // valores comision Cliente
                                if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "19")
                                {
                                    outCodigoProductoCMS = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                    outCodigoTransaccionCMS = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                    outCodigoConceptoCMS = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                                }
                                // Valores Acreditacion Macas
                                if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "23")
                                {
                                    outCodigoProductoDT = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                    outCodigoTransaccionDT = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                    outCodigoConceptoDT = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                                }
                            }
                        }
                        else
                        {
                            sEtiqueta = "MENSAJE";
                            sMensajeError = "No existe configurado las transacciones para realizar el pago.";
                        }
                    }
                    else
                    {
                        sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                        sMensajeError = sError;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : DATOS CONTABILIDAD";
                    sMensajeError = sPVError;
                }

                DataSet dsCuentas = (new clsConsultaPagoServicios(objGen)).Cuentas("4", entidad, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        if (dsCuentas.Tables[0].Rows.Count != 0)
                        {
                            if (!entidad.Equals("105"))
                            {
                                outCuentaDeposito = dsCuentas.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                                outValorComision = dsCuentas.Tables[0].Rows[0]["VALOR_COMISION"].ToString();
                            }
                            else 
                            { //comision pago agil
                                outCuentaDeposito = "0";
                                outValorComision = "0";
                            }
                        }
                        else
                        {
                            sEtiqueta = "MENSAJE";
                            sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";
                        }
                    }
                    else
                    {
                        sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                        sMensajeError = sError;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS CONTABILIDAD";
                    sMensajeError = sPVError;
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                string fileName = frame.GetFileName();
                int linea = frame.GetFileLineNumber();

                sEtiqueta = "ERROR OBTENER DATOS CONTABILIDAD";
                sMensajeError = "Ha ocurrido un error al momento de recuperar los Productos." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName;
            }
        }

        public void getDataContabilidadEfectivo(string entidad,
            out string outCodigoProductoTN, out string outCodigoTransaccionTN, out string outCodigoConceptoTN,
            out string outCodigoTransaccionOT, out string outCodigoConceptoOT,
            out string outCodigoTransaccionOTSI, out string outCodigoConceptoOTSI,
            out string outCuentaDeposito, out string outValorComision,
            out string sMensajeError, out string sEtiqueta, objGeneral objGen)
        {
            // Comision del socio
            outCodigoTransaccionOT = "";
            outCodigoConceptoOT = "";
            // Acreditacion a la cuenta del producto
            outCodigoProductoTN = "";
            outCodigoTransaccionTN = "";
            outCodigoConceptoTN = "";
            // Comision del socio sin IVA cooperativa
            outCodigoTransaccionOTSI = "";
            outCodigoConceptoOTSI = "";

            //cuenta y comision
            outCuentaDeposito = "";
            outValorComision = "";

            sEtiqueta = "";
            sMensajeError = "";
            string sPVError, sError;
            try
            {
               // DataSet ds = (new clsConsultaPagoServicios((objGeneral)Session["servidor"])).Contable(sCodigoIP, out sPVError, out sError);
                DataSet ds = (new clsConsultaPagoServicios(objGen)).Contable(entidad, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        if (ds.Tables[0].Rows.Count != 0)
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "1")
                                {
                                    outCodigoProductoTN = ds.Tables[0].Rows[i]["CODIGO_PRODUCTO"].ToString();
                                    outCodigoTransaccionTN = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                    outCodigoConceptoTN = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                                }

                                if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "6")
                                {
                                    outCodigoTransaccionOT = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                    outCodigoConceptoOT = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                                }

                                if (ds.Tables[0].Rows[i]["COD_CONFIGURACION"].ToString() == "7")
                                {
                                    outCodigoTransaccionOTSI = ds.Tables[0].Rows[i]["CODIGO_TRANSACCION"].ToString();
                                    outCodigoConceptoOTSI = ds.Tables[0].Rows[i]["CODIGO_CONCEPTO"].ToString();
                                }
                            }
                        }
                        else
                        {
                            sEtiqueta = "MENSAJE";
                            sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";

                        }
                    }
                    else
                    {
                        sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                        sMensajeError = sError;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS CONTABILIDAD";
                    sMensajeError = sPVError;
                }

                DataSet dsCuentas = (new clsConsultaPagoServicios(objGen)).Cuentas("2", entidad, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        if (dsCuentas.Tables[0].Rows.Count != 0)
                        {
                            outCuentaDeposito = dsCuentas.Tables[0].Rows[0]["CUEN_NUMERO_CUENTA"].ToString();
                            outValorComision = dsCuentas.Tables[0].Rows[0]["VALOR_COMISION"].ToString();
                        }
                        else
                        {
                            sEtiqueta = "MENSAJE";
                            sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";
                        }
                    }
                    else
                    {
                        sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                        sMensajeError = sError;
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS CONTABILIDAD";
                    sMensajeError = sPVError;
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                int linea = frame.GetFileLineNumber();
                string fileName = frame.GetFileName();

                sEtiqueta = "ERROR OBTENER DATOS CONTABILIDAD";
                sMensajeError = "Ha ocurrido un error al momento de recuperar los Productos." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName;
            }
        }

        public void sSucursalSocio(string sNumeroCedulaSocio, out string sCodigoSucursal, out string sCodigoIdentificacion, out string sCodigoAgencia,
                                    out string sEtiqueta,  out string sMensajeError, out string sTipoError, objGeneral objGen)
        {
            string sError;

            sCodigoSucursal = "";
            sCodigoIdentificacion = "";
            sCodigoAgencia = "";
            sEtiqueta = "";
            sMensajeError = "";
            sTipoError = "";

            try
            {                
                DataSet ds = (new clsCoopFunciones(objGen)).CargarDatosSql("SELECT (SELECT ss.CODIGO_AGENCIA " +
                                                                            "FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO (pp.CODIGO_PERSONA)) ss) as codigo_sucursal,  " +
                                                                            "sti.abreviado as codigo_identificacion,  " +
                                                                            "(SELECT ss.CODIGO_AGENCIA " +
                                                                            "FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO (pp.CODIGO_PERSONA)) ss) as codigo_agencia " +
                                                                            "FROM VIMACOOP.PERS_PERSONAS pp " +
                                                                            "INNER JOIN VIMACOOP.sifv_tipos_identificaciones sti on sti.codigo_tipo_identificacion = pp.codigo_tipo_identificacion " +
                                                                            "WHERE pp.numero_identificacion = '" + sNumeroCedulaSocio + "'", out sError);

                if (sError.Length == 0)
                {
                    sCodigoSucursal = ds.Tables[0].Rows[0]["codigo_sucursal"].ToString();
                    sCodigoIdentificacion = ds.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                    sCodigoAgencia = ds.Tables[0].Rows[0]["codigo_agencia"].ToString();
                }
                else
                {
                    sMensajeError = sError;
                    sTipoError = "ERROR : SUCURSAL SOCIO";
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                int linea = frame.GetFileLineNumber();
                string fileName = frame.GetFileName();

                sEtiqueta = "ERROR OBTENER DATOS SOCIO";
                sMensajeError = "Ha ocurrido un error al momento de recuperar los Productos." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName;
            }
        }
        public void getInfoEntidad(string entidad, out string nombre, out string identifificacion, out string sMensajeError, out string sEtiqueta, objGeneral objGen)
        {
            string sPVError, sError;

            nombre = "";
            identifificacion = "";
            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                DataSet ds = (new clsConsultaPagoServicios(objGen)).InfoEntidad(entidad, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        nombre = ds.Tables[0].Rows[0]["NOMBRE_ENTIDAD"].ToString();
                        identifificacion = ds.Tables[0].Rows[0]["IDENTIFICACION"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE BD : DATOS ENTIDAD";
                        sMensajeError = sPVError;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS ENTIDAD";
                    sMensajeError = sError;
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

                sEtiqueta = "Exception : DATOS ENTIDAD";
                sMensajeError = "Ha ocurrido un error al momento de recuperar la infomación de la entidad." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName;
            }
        }

        public void cosultaComisiones(string entidad, string canal, out string outValorComision,
                                        out string sMensajeError, out string sEtiqueta, objGeneral objGen)
        {
            //datos Comision
            outValorComision = "";

            sEtiqueta = "";
            sMensajeError = "";
            string sPVError, sError;

            DataSet dsCuentas = (new clsConsultaPagoDirecto(objGen)).Comisiones(canal, entidad, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (dsCuentas.Tables[0].Rows.Count != 0)
                    {
                        outValorComision = dsCuentas.Tables[0].Rows[0]["VALOR_COMISION"].ToString();
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "No existe configurado la información para el pago. Informar a Sistemas";
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : DATOS CONTABILIDAD";
                    sMensajeError = sError;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : DATOS CONTABILIDAD";
                sMensajeError = sPVError;
            }
        }

        public void sTipoCuentaSocio(string sNumeroCedulaSocio, out string sCodigoSucursal, out string sCodigoIdentificacion, out string sCodigoAgencia,
                                    out string sEtiqueta, out string sMensajeError, out string sTipoError, objGeneral objGen, out string sTipoCuenta)

        {
            string sError;

            sCodigoSucursal = "";
            sCodigoIdentificacion = "";
            sCodigoAgencia = "";
            sEtiqueta = "";
            sMensajeError = "";
            sTipoError = "";
            sTipoCuenta = "";

            try
            {
                                
                DataSet ds = (new clsCoopFunciones(objGen)).CargarDatosSql("SELECT (SELECT ss.CODIGO_AGENCIA " +
                                                            "FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO (pp.CODIGO_PERSONA)) ss) as codigo_sucursal,  " +
                                                            "sti.abreviado as codigo_identificacion,  " +
                                                            "(SELECT ss.CODIGO_AGENCIA " +
                                                            "FROM table(VIMACOOP.PK_HELPERS_NUEVO_CORE.F_OBTENER_AGENCIA_SOCIO (pp.CODIGO_PERSONA)) ss) as codigo_agencia " +
                                                            "FROM VIMACOOP.PERS_PERSONAS pp " +
                                                            "INNER JOIN VIMACOOP.sifv_tipos_identificaciones sti on sti.codigo_tipo_identificacion = pp.codigo_tipo_identificacion " +
                                                            "WHERE pp.numero_identificacion = '" + sNumeroCedulaSocio + "'", out sError);

                if (sError.Length == 0)
                {
                    sCodigoSucursal = ds.Tables[0].Rows[0]["codigo_sucursal"].ToString();
                    sCodigoIdentificacion = ds.Tables[0].Rows[0]["codigo_identificacion"].ToString();
                    sCodigoAgencia = ds.Tables[0].Rows[0]["codigo_agencia"].ToString();
                    sTipoCuenta = ds.Tables[0].Rows[0]["canal"].ToString();
                }
                else
                {
                    sMensajeError = sError;
                    sTipoError = "ERROR : SUCURSAL SOCIO";
                }
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                int linea = frame.GetFileLineNumber();
                string fileName = frame.GetFileName();

                sEtiqueta = "ERROR OBTENER DATOS SOCIO";
                sMensajeError = "Ha ocurrido un error al momento de recuperar los Productos." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName;
            }
        }
    }
}
