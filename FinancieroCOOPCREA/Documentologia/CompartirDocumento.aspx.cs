using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using System.IO;
using System.Data;
using System.Net;
using CapaDeDatosDocumentologia;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;
using CapaDeValidacion;
using iTextSharp.text.pdf;
using iTextSharp.text;
using CapaDatosWhatsApp;

public partial class Documentologia_CompartirDocumento : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "DocumentacionSeguro";
    r2d2 r = new r2d2();

    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            string NombreArchivo = Request.QueryString["ARCHIVO"];
            string RutaArchivo = Request.QueryString["RUTA"];
            string GuardarPDF = Request.QueryString["GUARDAR"];
            string UsarBase = Request.QueryString["USARBASE"];
            string compartir = Request.QueryString["COMPARTIR"];
            lblcodigoDocumento.Text = Request.QueryString["CODIGODOC"];
            string cedula = Request.QueryString["CEDULA"];

            lblcodigoSocio.Text = Request.QueryString["CODIGOSOCIO"];
            // Llamar a tu servicio web para obtener el PDF en formato base64 (sDocumento)


            if (compartir.Equals("SI"))
                divCompartir.Visible = true;
            else
                divCompartir.Visible = false;


            byte[] pdfBytes = getObtienePdfDigitalizacion(NombreArchivo, RutaArchivo, GuardarPDF, UsarBase, lblcodigoDocumento.Text, cedula); // Debes implementar esta función


            // string fic = r.pathTemp + @"C:\temp\SeguroDesgravament.pdf";
            string fic = @"C:\temp\SeguroDesgravament.pdf";
            lblRutaArchivo.Text = fic;

            //if (File.Exists(fic))            
            //    File.Delete(fic);


            // Guardar los bytes del PDF en el archivo
            try
            {
                File.WriteAllBytes(fic, pdfBytes);
            }
            catch (Exception ex)
            {
                // Manejar cualquier error que pueda ocurrir al guardar el PDF
                Response.Write("Error al guardar el PDF: " + ex.Message);
            }


            if (pdfBytes != null)
            {
                // Mostrar el PDF en el iframe
                string base64String = Convert.ToBase64String(pdfBytes);
                IframePDF.Attributes["src"] = "data:application/pdf;base64," + base64String;
            }
            else
            {
                // Manejar el caso en el que no se pudo obtener el PDF
                Response.Write("No se pudo obtener el PDF.");
            }

            /* string NombreArchivo = Request.QueryString["ARCHIVO"];
             string RutaArchivo = Request.QueryString["RUTA"];
             string GuardarPDF = Request.QueryString["GUARDAR"];

             byte[] sDocumento = getObtienePdfDigitalizacion(NombreArchivo, RutaArchivo, GuardarPDF);
             MemoryStream pdfStream = new MemoryStream(sDocumento);

             PdfReader pdfReader = new PdfReader(pdfStream);

             Document doc = new Document();
             MemoryStream outputStream = new MemoryStream();
             PdfWriter writer = PdfWriter.GetInstance(doc, outputStream);
             doc.Open();

             int numberOfPages = pdfReader.NumberOfPages;
             for (int page = 1; page <= numberOfPages; page++)
             {
                 doc.NewPage();
                 PdfImportedPage pdfImportedPage = writer.GetImportedPage(pdfReader, page);
                 writer.DirectContent.AddTemplate(pdfImportedPage, 0, 0);
             }

             doc.Close();
             pdfReader.Close();

             Response.Clear();
             Response.ContentType = "application/pdf";
             Response.BinaryWrite(outputStream.ToArray());
             Response.End();*/

        }
    }

    private byte[] getObtienePdfDigitalizacion(string nombreArchivo, string directorio, string guardarPDF, string usarBase, string codigoDoc, string cedula)
    {
        Byte[] byteArray = null;
        clsCallApiCrea callApi = new clsCallApiCrea();
        clsRespuestasMicroJSON respuestaSalida = null;

        string sMensajeError, sEtiqueta;

        try
        {
            //cedula = "0100744150";
            string parametros = "";
            if (codigoDoc.Equals("notificacion_segurosdesgravamen2"))
            {
                parametros = "{\"header\":" +
                                    "{\"NOMBRE_REPORTE\":" + "\"" + nombreArchivo + "\"" +
                                     ",\"NOMBRE_PDF\":" + "\"" + nombreArchivo + "\"" +
                                     ",\"DIRECTORIO_REPORTE\":" + "\"" + directorio + "\"" +
                                     ",\"GUARDAR_PDF\":" + "\"" + guardarPDF + "\"" +
                                     ",\"DIRECTORIO_GUARDAR_PDF\":" + "\"/home/marcaciones-relojes/reporte/modeloTC/\"" +
                                     ",\"RETORNAR_BASE64\": \"SI\"" +
                                     ",\"USAR_BASE\":" + "\"" + usarBase + "\"" +
                                    "}," +
                                  "\"body\":{" +
                                  "}" +
                               "}";
            }
            if (codigoDoc.Equals("2"))
            {
                parametros = "{\"header\":" +
                                    "{\"NOMBRE_REPORTE\":" + "\"" + nombreArchivo + "\"" +
                                     ",\"NOMBRE_PDF\":" + "\"" + nombreArchivo + "\"" +
                                     ",\"DIRECTORIO_REPORTE\":" + "\"" + directorio + "\"" +
                                     ",\"GUARDAR_PDF\":" + "\"" + guardarPDF + "\"" +
                                     ",\"DIRECTORIO_GUARDAR_PDF\":" + "\"/home/marcaciones-relojes/reporte/modeloTC/\"" +
                                     ",\"RETORNAR_BASE64\": \"SI\"" +
                                     ",\"USAR_BASE\":" + "\"" + usarBase + "\"" +
                                    "}," +
                                  "\"body\":{" +
                                  "\"IDENTIFICACION\":" + "\"" + cedula + "\"" +
                                   "}" +
                               "}";
            }

            string extremeUrl = callApi.getURLMicroServicios("pdfgeneration/generation");

            clsRespuestasMicroJSON movimiento = callApi.ConsultMethodPostMicro(extremeUrl, parametros, out respuestaSalida);

            string valor = movimiento.data.PDF_BASE64;
            byteArray = System.Convert.FromBase64String(valor);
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

            sEtiqueta = "Exception : CONSUMIR REPORTE DE TC PREAPROBADAS";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;

        }
        return byteArray;
    }

    protected void btnEnviar_Click(object sender, EventArgs e)
    {
        try
        {
            string mensajeError, etiqueta;
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql(String.Format(@"SELECT  ( select correo_electronico from vimacoop.pers_correos_electronicos
                                                                                  where codigo_persona = pn.codigo_persona
                                                                                  and numero_registro  = (select max(numero_registro) from vimacoop.pers_correos_electronicos
                                                                                                          where codigo_persona = pn.codigo_persona)) as email 
                                                                        FROM VIMACOOP.pers_personas p
                                                                            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                                                                            left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona 
                                                                        WHERE p.codigo_persona  = {0}", lblcodigoSocio.Text), out sError));
            string email = Convert.ToString(ds.Tables[0].Rows[0][0]);

            DataSet dsN = ((new clsInformacion(objGen)).CargarDatosSql(String.Format(@"select coopcrea.f_nombre_socio(p.codigo_persona) socio
                                                                                        FROM VIMACOOP.pers_personas p
                                                                                            left join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                                                                                            left join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona 
                                                                                        WHERE p.codigo_persona = {0}", lblcodigoSocio.Text), out sError));
            string name = Convert.ToString(dsN.Tables[0].Rows[0][0]);

            (new clsValidacion()).envioCorreo((objGeneral)Session["servidor"], "16", "CREA MASTERCARD notifica que para solicitar una Tarjeta de Crédito debe mantener activo el Seguro de Desgravamen.",
                name, email, "CREA LTDA.", "true", lblRutaArchivo.Text, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR_ENVIO_CORREO", mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            else
                OKMessageBox1.ShowMessage("Correo enviado con éxito", "EXITOSO");
        }
        catch (Exception ex)
        {
            //OKMessageBox1.ShowMessage("Ha ocurrido un error al enviar el correo", "Información");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ENVIAR CORREO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: ENVIAR CORREO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void cmdCerrar_Click(object sender, EventArgs e)
    {
        try
        {
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:cerrarVentana();</script>", false);
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  LISTA CRÉDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  LISTA CRÉDITOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    protected void btnEnviarWhats_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dtInfoSocio = null;
            DataSet dtInfoTemplate = null;
            String sMsgError, sEtiqueta, sMensajeError;
            string codSocioMari = lblcodigoSocio.Text.ToString();
            /// Variables para el proveedor
            List<clsVariablesWh> sVariablesProvee = new List<clsVariablesWh>();
            clsEjecutaProcedimientosMari ejecutaProcedimientosMari = new clsEjecutaProcedimientosMari();

            //Obtiene Datos del Socio
            dtInfoSocio = ejecutaProcedimientosMari.getDataSociosMari("CODIGO_SOCIO", codSocioMari, out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]);


            if (sMensajeError.Length == 0)
            {
                //Se envía Notificación MARI
                // new clsEnviaMensajeWhatsApp().sendNotificationMari("4", "notificacion_segurosdesgravamen2", codSocioMari, "COMPARTIR-DOCUMENTOS - "+ lblcodigoDocumento.Text, sVariablesProvee, out sEtiqueta, out sMensajeError);

                if (dtInfoSocio.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No se pudo obtener la información para enviar el WhatsApp", "Información");
                    return;
                }

                //Envio el mensaje WhatsApp
                string template = lblcodigoDocumento.Text;
                string numCelular = dtInfoSocio.Tables[0].Rows[0]["celular"].ToString();
                string sRequest = "";
                string sResponse = "";
                clsRespuestaAPI respApi = new clsRespuestaAPI();
                (new clsEnviaMensajeWhatsApp()).enviaMensaje(template, numCelular, sVariablesProvee, out sMsgError, out sRequest, out sResponse, out respApi);

                if (sMsgError.Length != 0)
                {
                    log.Info("Error al enviar el mensaje WhatsApp >>> " + sMsgError);
                }

                if (respApi.contacts == null)
                {
                    if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), numCelular, sRequest, sResponse, template, "TC", "NE", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                    {
                        log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                    }
                    else
                    {
                        log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                        OKMessageBox1.ShowMessage("Error al guardar los datos de la auditoria por notificaciones Mari", "Auditoria Mari");

                    }
                }
                else
                {
                    if (ejecutaProcedimientosMari.InsertAuditMari("I", 4, int.Parse(codSocioMari), numCelular, sRequest, sResponse, template, "TC", "EN", out sEtiqueta, out sMensajeError, (objGeneral)Session["servidor"]))
                    {
                        OKMessageBox1.ShowMessage("Mensaje enviado con éxito", "EXITOSO");
                        log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                    }
                    else
                    {
                        log.Info("Auditoria Notificaciones MARI: " + sEtiqueta + " >>> " + sMensajeError);
                        OKMessageBox1.ShowMessage("Error al guardar los datos de la auditoria por notificaciones Mari", "Auditoria Mari");

                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR OBTENER DATOS SOCIO WHATSAPP", "" + sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "OBTENER DATOS SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ENVIAR WHATSAPP", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: ENVIAR WHATSAPP");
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