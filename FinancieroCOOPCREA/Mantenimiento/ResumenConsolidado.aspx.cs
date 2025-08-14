using AjaxControlToolkit;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosCommons.Models;
using CapaDeDatosCommons;
using CapaDeDatosScoringCrediticio.Models.ResumenConsolidado;
using CapaDeDatosScoringCrediticio;
using System.Web.Script.Serialization;
using CapaDatosVentanillasCompartidas.WSBCE;
using CapaDeDatosWSMunicipioCuenca;
using CapaDeDatosTarjetasCredito;
using System.Diagnostics;
using System.Globalization;
using Oracle.DataAccess.Client;

public partial class Credito_ResumenConsolidado : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "RESUMEN_CONSOLIDADO";
    r2d2 r = new r2d2();
    private static readonly int ambienteApi = 1; //1:Producción. 0:Desarrollo

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            btnGenerarPdf.Enabled = false;

            string sMensajeError, sEtiqueta;
            CargarCredenciales(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
    }

    protected void cmdBuscarSocio_Click(object sender, EventArgs e)
    {
        BuscarSocio();
    }

    protected void txtNroSocio_TextChanged(object sender, EventArgs e)
    {
        BuscarSocio();
    }

    protected void BuscarSocio()
    {
        if (txtNroSocio.Text.Trim().Length == 0) { }
        else
        {
            string sqlSocio = @"SELECT  p.codigo_tipo_persona as sing_tipopersona, 
                                    case when p.codigo_tipo_persona = 1 then 
                                       pn.apellido_paterno|| ' ' || pn.apellido_materno || ' ' || pn.nombres
                                    else pnn.razon_social
                                    end  nombres,
                                    p.numero_identificacion as mcli_numero_id,
                                    p.codigo_persona as codigo_socio
                                FROM VIMACOOP.pers_personas p
                                 left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                 left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona 
                                WHERE p.codigo_persona = :CodigoSocio";

            ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);
            // Se crea el parametro
            OracleParameter[] parameters = new OracleParameter[]
            {
                new OracleParameter(":CodigoSocio", OracleDbType.Int64) { Value = Convert.ToInt64(txtNroSocio.Text) }
            };
            DataSet dt = procCommons.CargarDatosSql(sqlSocio, parameters, out sError);

            //lblTipoPersona.Text = dt.Tables[1].Rows[0]["SING_TIPOPERSONA"].ToString();
            txtNorIdentificacion.Text = dt.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
            txtNombreSocio.Text = dt.Tables[0].Rows[0]["NOMBRES"].ToString();

            if (sError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR DATOS DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR DATOS DEL SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            btnGenerarPdf.Enabled = true;
        }
    }

    protected void GenerarYDescargarPDF_Click(object sender, EventArgs e)
    {
        GenerarYDescargarPDF();
    }

    private void GenerarYDescargarPDF()
    {
        try
        {
            string sError, titulo;
            byte[] pdfBytes = GenerarPDF(out sError, out titulo);

            if (pdfBytes == null)
            {
                OKMessageBox1.ShowMessage(sError, titulo);
                return;
            }

            string fileName = String.Format("ResumenConsolidado_{0}.pdf", txtNorIdentificacion.Text);

            // Configurar la respuesta HTTP para descargar el archivo
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", String.Format("attachment; filename={0}", fileName));
            Response.BinaryWrite(pdfBytes);
            Response.Flush();

            // Finalizar la solicitud correctamente
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
        catch (Exception ex)
        {
            // Manejar la excepción
            // Puedes registrar el error o mostrar un mensaje
        }
    }

    private byte[] GenerarPDF(out string sError, out string titulo)
    {
        string Respuestas;
        string sMensajeError, sEtiqueta;
        clsSaldosTarjetCredito saldos = null;
        bool tieneTC = false;

        byte[] pdfBytes = null;
        sError = ""; titulo = "";
        log.Info(String.Format("DEBUG>>>>> Ingresa a generar PDF RESUMEN_CONSOLIDADO. >>>SOCIO: {0} \n", txtNorIdentificacion.Text));

        #region Consulta saldos de TC
        try
        {
            //---Obtiene id tarjeta de Crédito
            string sqlTarjetas = @"SELECT
                                        ta.*,
                                        tcs.email,
                                        tcs.numero_telefono_1            celular,
                                        f_nombre_socio(tcs.codigo_socio) nombresocio,
                                        tcs.primer_nombre
                                        || ' '
                                        || tcs.primer_apellido           nomnotificacionmari,
                                        tcs.numero_identificacion        cedula
                                    FROM
                                        coopcrea.tc_tarjetas_activas ta
                                        LEFT JOIN coopcrea.tc_solicitud        tcs ON tcs.codigo_socio = ta.codigo_socio
                                    WHERE
                                        ta.estado_tarjeta IN ( 0, 4, 5, 6, 99 )
                                        AND ta.codigo_empresa = 1
                                        AND ta.codigo_socio = :CodigoSocio
                                        AND ta.secuencia_tarjeta_coop = (
                                            SELECT
                                                MAX(secuencia_tarjeta_coop)
                                            FROM
                                                coopcrea.tc_tarjetas_activas
                                            WHERE
                                                    codigo_socio = ta.codigo_socio
                                                AND codigo_empresa = 1
                                        )";
            String idTarjeta = "";
            string sErrorTC;
            ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);
            log.Info(String.Format("DEBUG>>>>> Ingresa a verificar si existe datos de Tarjeta de Credito. >>>SOCIO: {0} \n", txtNorIdentificacion.Text));

            // Se crea el parametro
            OracleParameter[] parameters = new OracleParameter[]
            {
                new OracleParameter(":CodigoSocio", OracleDbType.Int64) { Value = Convert.ToInt64(txtNroSocio.Text) }
            };

            DataSet ds = procCommons.CargarDatosSql(sqlTarjetas, parameters, out sErrorTC);

            if (sErrorTC.Length != 0)
            {
                sError = sErrorTC;
                titulo = "Información TC Socio";
                return null;
            }

            if (ds.Tables[0].Rows.Count > 0)
            {
                tieneTC = true;
                idTarjeta = ds.Tables[0].Rows[0]["ID_NUMERO_TARJETA"].ToString();

                //---Consume WS
                (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaSaldo", "tarjeta", idTarjeta,
                                                     out Respuestas, out sMensajeError, out sEtiqueta);

                log.Info(String.Format("DEBUG>>>>> Ingresa a obtener saldos de Tarjeta de Credito. >>>SOCIO: {0} \n", txtNorIdentificacion.Text));

                if (sMensajeError.Length == 0)
                {
                    int iposY = 0;
                    int iposX = 0;

                    iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                    iposY = Respuestas.IndexOf("</return>");

                    Respuestas = Respuestas.Substring(iposX, iposY - iposX);
                    //log.Info(String.Format("WS_ConsultaSaldo: {0}\n", Respuestas));
                    char[] delimiterChars = { '|' };
                    string[] words = Respuestas.Split(delimiterChars);

                    if (words.Length != 1)
                    {
                        NumberFormatInfo provider = new NumberFormatInfo();
                        provider.NumberDecimalSeparator = ".";

                        //words[11]: Saldo anterior
                        //words[12]: Pagos
                        //words[13]: Créditos

                        double valorPendientePagoAux = Convert.ToDouble(words[11], provider) - (Convert.ToDouble(words[12], provider) + Convert.ToDouble(words[13], provider));
                        double valorPendientePago;

                        //--Se valida si el Saldo pendiente a pagar es negativo se iguala a 0. 
                        if (valorPendientePagoAux < 0)
                            valorPendientePago = 0.0;
                        else
                            valorPendientePago = valorPendientePagoAux;

                        saldos = new clsSaldosTarjetCredito()
                        {
                            idTarjeta = words[0],
                            nombreSocio = words[1],
                            saldoTotalCuota = words[2],
                            saldoMinimo = words[3],
                            estadoPlastico = words[4],
                            saldoTotal = words[5],
                            fechaTopePago = Convert.ToDateTime(words[6]).ToString("dd/MM/yyyy"),
                            cupoAsignado = words[7],
                            saldoDiferido = words[8],
                            autorizaciones = words[9],
                            cupoDisponible = words[10],
                            cupoUtilizado = (Convert.ToDouble(words[5], provider) + Convert.ToDouble(words[9], provider)).ToString().Replace(",", "."),
                            fechaCorte = "",
                            numTarjetaEnmascarada = "",
                            saldoAnterior = words[11],
                            pagos = words[12],
                            creditos = words[13],
                            valorPendientePago = Convert.ToString(valorPendientePago).Replace(",", "."),
                            pagosVencidos = words[14],
                            diasMora = words[15]
                        };
                        log.Info(String.Format("CLASS SALDOS TC: {0}\n", saldos.ToString()));
                    }
                    else
                    {
                        titulo = "MENSAJE_WS";
                        sError = words[0];
                        return null;
                    }
                }
                else
                {
                    sError = sMensajeError;
                    titulo = "ERROR_WS";
                    return null;
                }
            }
            else
            {
                log.Info(String.Format("DEBUG>>>>> CONSULTA_SALDOS_TC: NO TIENE TARJETA DE CREDITO. >>>SOCIO: {0} \n", txtNorIdentificacion.Text));
            }
        }
        catch (Exception ex)
        {
            log.Error(String.Format("EXCEPTION CONSULTA_SALDOS_TC: {0} >>>SOCIO: {1}\n", ex, txtNorIdentificacion.Text));
            titulo = "EXCEPTION SALDOS TC";
            sError = "Ha ocurrido un error en el proceso de obtener saldos de la Tarjeta de Crédito.";
            return null;
        }
        #endregion

        #region//--Consume WS para obtener documento Resumen Consolidado
        try
        {
            log.Info(String.Format("DEBUG>>>>> Ingresa a obtener PDF RESUMEN_CONSOLIDADO por WS. >>>SOCIO: {0} \n", txtNorIdentificacion.Text));
            string endPoint = "pdfgeneration/generation";
            string errorCred;
            ProcedimientosCommons procCommons = new ProcedimientosCommons((objGeneral)Session["servidor"]);
            CredencialesProducto credencialesDocsApi = procCommons.GetCredencialesProducto(ambienteApi, 6, out errorCred);

            if (errorCred.Length != 0)
            {
                log.Error(String.Format("ERROR CREDENCIALES DOCUMENTS: {0} >>>SOCIO: {1}\n", errorCred, txtNorIdentificacion.Text));

                titulo = "CREDENCIALES DOCUMENTS";
                sError = "Ha ocurrido un error al extraer credenciales para consumir Api Generar PDF.";
                return null;
            }

            //--Saldos Tarjeta
            string cupoAprobado = "0";
            string cupoUtilizado = "0";
            string cupoDisponible = "0";
            string valorVencido = "0";
            string diasMora = "0";
            string diferidos = "0";
            string idTarjeta = "0";

            if (tieneTC)
            {
                cupoAprobado = saldos.cupoAsignado.Replace(",", "");
                cupoUtilizado = saldos.cupoUtilizado.Replace(",", "");
                cupoDisponible = saldos.cupoDisponible.Replace(",", "");
                valorVencido = saldos.pagosVencidos.Replace(",", "");
                diasMora = saldos.diasMora;
                diferidos = saldos.saldoDiferido.Replace(",", "");
                idTarjeta = saldos.idTarjeta;
            }

            //--Consume API Genera Documento
            RequestGenerationPDF requestPDF = new RequestGenerationPDF()
            {
                header = new CapaDeDatosScoringCrediticio.Models.ResumenConsolidado.Header()
                {
                    NOMBRE_REPORTE = "RESUMEN_CONSOLIDADO",
                    NOMBRE_PDF = "RESUMEN_CONSOLIDADO",
                    DIRECTORIO_REPORTE = "/home/marcaciones-relojes/reporte/resumenConsolidado/",
                    GUARDAR_PDF = "NO",
                    DIRECTORIO_GUARDAR_PDF = "/home/marcaciones-relojes/reporte/resumenConsolidado/",
                    RETORNAR_BASE64 = "SI",
                    USAR_BASE = "SI"
                },
                body = new CapaDeDatosScoringCrediticio.Models.ResumenConsolidado.Body()
                {
                    IDENTIFICACION = txtNorIdentificacion.Text,
                    CODIGO_SOCIO = txtNroSocio.Text,
                    SUBREPORT_DIR = "/home/marcaciones-relojes/reporte/resumenConsolidado/",
                    CUPO_APROBADO = cupoAprobado,
                    CUPO_UTILIZADO = cupoUtilizado,
                    CUPO_DISPONIBLE = cupoDisponible,
                    VALOR_VENCIDO = valorVencido,
                    DIAS_MORA = diasMora,
                    DIFERIDOS = diferidos,
                    ID_TARJETA = idTarjeta
                }
            };

            string requestJSON = new JavaScriptSerializer().Serialize(requestPDF);
            //log.Info($"{requestJSON} \n");
            string msgError, etiqueta;
            var responseDocumentPDF = new WsGenerationPDF().ConsumeWSGetPDFBase64(credencialesDocsApi.Url + endPoint, requestJSON, out msgError, out etiqueta);

            if (msgError.Length != 0)
            {
                titulo = "WS GENERAR PDF";
                sError = msgError;
                return null;
            }

            //log.Info(String.Format("{0} \n", responseDocumentPDF));

            var respPDF = new JavaScriptSerializer().Deserialize<ResponseGenerationPDF>(responseDocumentPDF);

            if (respPDF.code == 0)
            {
                // Convertir la cadena Base64 a un arreglo de bytes
                pdfBytes = Convert.FromBase64String(respPDF.data.PDF_BASE64);
            }
            else
            {
                sError = respPDF.data.ToString();
                return null;
            }
        }
        catch (Exception e)
        {
            log.Error(String.Format("EXCEPTION GET_DOCUMENT_PDF: {0} >>>SOCIO: {1}\n", e, txtNorIdentificacion.Text));
            titulo = "EXCEPTION DOCUMENTO PDF";
            sError = "Ha ocurrido un error en el proceso de obtener el documento PDF de Resumen Consolidado.";
            return null;
        }
        #endregion

        return pdfBytes;
    }

    private void CargarCredenciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarCredenciales("1", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblURL.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                    lblUsuario.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    lblContrasena.Text = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CREDENCIALES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CREDENCIALES";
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

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public class clsSaldosTarjetCredito
    {
        public string idTarjeta { get; set; }
        public string numTarjetaEnmascarada { get; set; }
        public string nombreSocio { get; set; }
        public string saldoTotalCuota { get; set; }
        public string saldoMinimo { get; set; }
        public string estadoPlastico { get; set; }
        public string saldoTotal { get; set; }
        public string fechaTopePago { get; set; }
        public string cupoAsignado { get; set; }
        public string saldoDiferido { get; set; }
        public string autorizaciones { get; set; }
        public string cupoDisponible { get; set; }
        public string cupoUtilizado { get; set; }
        public string fechaCorte { get; set; }
        public string saldoAnterior { get; set; }
        public string valorPendientePago { get; set; }
        public string pagos { get; set; }
        public string creditos { get; set; }
        public string pagosVencidos { get; set; }
        public string diasMora { get; set; }

        public override string ToString()
        {
            return "clsSaldosTarjetCredito: [idTarjeta=" + idTarjeta +
                   ", numTarjetaEnmascarada=" + numTarjetaEnmascarada +
                   ", nombreSocio=" + nombreSocio +
                   ", saldoTotalCuota=" + saldoTotalCuota +
                   ", saldoMinimo=" + saldoMinimo +
                   ", estadoPlastico=" + estadoPlastico +
                   ", saldoTotal=" + saldoTotal +
                   ", fechaTopePago=" + fechaTopePago +
                   ", cupoAsignado=" + cupoAsignado +
                   ", saldoDiferido=" + saldoDiferido +
                   ", autorizaciones=" + autorizaciones +
                   ", cupoDisponible=" + cupoDisponible +
                   ", cupoUtilizado=" + cupoUtilizado +
                   ", fechaCorte=" + fechaCorte +
                   ", saldoAnterior=" + saldoAnterior +
                   ", valorPendientePago=" + valorPendientePago +
                   ", pagos=" + pagos +
                   ", creditos=" + creditos +
                   ", pagosVencidos=" + pagosVencidos +
                   ", diasMora=" + diasMora + "]";
        }
    }
}