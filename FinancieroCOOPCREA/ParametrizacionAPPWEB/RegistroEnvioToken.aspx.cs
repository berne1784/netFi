using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosParametrizaciones;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ParametrizacionAPPWEB_RegistroEnvioToken : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PAW_RT";
    r2d2 r = new r2d2();

    private string watermark;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (((objUsario)Session["usuarios"]) == null)
        {
            Response.Redirect("~/Default.aspx");
        }

        if (!IsPostBack)
        {
            pnlNatural.Visible = false;
            pnlJuridico.Visible = false;

            btnImpDocumentpPdf.Enabled = false;
            


        }

    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "../ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();

    }

    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {

        if (txtCodigoSocio.Text.Length != 0)
        {
            Session["dtCtasSocio"] = null;
            Session["dtCtasEISocio"] = null;
            Buttoni_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de Socio...", "ATENCIÓN");
        }




    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {
        try
        {
            string Mensaje;
            if (txtCodigoSocio.Text.Length != 0)
            {
                string sActivos, sPasivos, sPatrimonio, sIngresos, Egresos;
                r2d2 rd = new r2d2();
                List<string> L = rd.sith(txtCodigoSocio.Text);
                txtCodigoSocio.Text = L[0].ToString();
                DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosP_RECUPERA_SOCIOS(txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, out Mensaje, out sError);
                if (sError.Length != 0)
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: RECUPERAR INFORMACIÓN DEL SOCIO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                else
                {
                    btnImpDocumentpPdf.Enabled = true;

                    pnlNatural.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("1") ? true : false;
                    pnlJuridico.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("1") ? false : true;
                    txtNombres.Text = dt.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
                    txtApellidoPat.Text = dt.Tables[0].Rows[0]["mcli_apellido_pat"].ToString();
                    txtApellidoMat.Text = dt.Tables[0].Rows[0]["mcli_apellido_mat"].ToString();
                    txtNumeroId.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();

                    if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2") || dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("3"))
                    {
                        pnlJuridico.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2") ? true : false;
                        pnlNatural.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("2") ? false : true;

                        if (dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("3"))
                        {
                            pnlJuridico.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("3") ? true : false;
                            pnlNatural.Visible = dt.Tables[0].Rows[0]["SING_TIPOPERSONA"].ToString().Equals("3") ? false : true;
                        }

                        txtRazonSocial.Text = dt.Tables[0].Rows[0]["mcli_razon_social"].ToString();

                        try
                        {
                            //PERSONA JURIDICA
                            txtFechaConst.CalendarDate = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_constitucion"].ToString());
                        }
                        catch
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIO", "", out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                    }

                    objGeneral objGen = (objGeneral)Session["servidor"];

                    DataSet dtEnvioSocio = ((new clsInformacion(objGen)).CargarDatosSql(" select CANAL_ENVIO from COOPCREA.CONF_TOKEN_SOCIO WHERE CODIGO_SOCIO = " + txtCodigoSocio.Text + " and ESTADO = 'A'", out sError));

                    if (sError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: CARGAR CODIGO DEL GARANTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR CANAL TOKEN");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                    else
                    {
                        string envio = dtEnvioSocio.Tables[0].Rows[0]["CANAL_ENVIO"].ToString();

                        if (envio.Equals("E"))
                            lblModoEnvio.Text = "EMAIL";
                        else
                            lblModoEnvio.Text = "SMS";
                    }

                }

            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Codigo de Socio...");
            }

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    private void ingresarNaturales(out string sMensajeError)
    {
        sMensajeError = "";
        string sPVError, sError, tipoToken;

        tipoTokenSeleccionar(out tipoToken);

        try
        {
            DataSet ds = (new clsParametrizacionWEBAPP((objGeneral)Session["servidor"])).ingresarSociosNaturales(int.Parse(txtCodigoSocio.Text), tipoToken, txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            if (sError.Length == 0 && sPVError.Length == 0)
            {
                sMensajeError = "";
            }
            else
            {
                sMensajeError = sError + " " + sPVError;
            }
        }
        catch (Exception ex)
        {
            sMensajeError = "Ocurrio un error al hacer la actualizacion de informacion";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, "ERROR");
                return;
            }
        }
    }

    private void tipoTokenSeleccionar(out string tipoToken)
    {
        if (chkSMS.Checked)
            tipoToken = "S";
        else
            tipoToken = "E";
    }

    private void ingresarJuridicas(out string sMensajeError)
    {
        sMensajeError = "";
        string sPVError, sError, tipoToken;

        tipoTokenSeleccionar(out tipoToken);

        try
        {
            DataSet ds = (new clsParametrizacionWEBAPP((objGeneral)Session["servidor"])).ingresarSociosJuridico(int.Parse(txtCodigoSocio.Text), tipoToken, txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);
            if (sError.Length == 0 && sPVError.Length == 0)            
                sMensajeError = "";            
            else            
                sMensajeError = sError + " " + sPVError;
            
        }
        catch (Exception ex)
        {
            sMensajeError = "Ocurrio un error al hacer la actualizacion de informacion";

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, "ERROR");
                return;
            }
        }
    }

    protected void btnCambiar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (chkSMS.Checked == false)
        {
            if (chKEMAIL.Checked == false)
            {
                OKMessageBox1.ShowMessage("Seleccionar modo de envio de TOKEN");
                return;
            }
        }

        if (pnlNatural.Visible == true)
        {
            ingresarNaturales(out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, "ERROR");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Se realizó el cambio solicitado", "EXITOSO");
            }
        }
        else
        if (pnlJuridico.Visible == true)
        {
            ingresarJuridicas(out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    if (sMensajeError.Contains("ERROR GENERAL.. ORA-01403: no data found"))
                        OKMessageBox1.ShowMessage("Datos de persona jurídica no creados correctamente.", "USUARIO CREADO INCORRECTAMENTE");
                    else
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR");

                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, "ERROR");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Se realizó el cambio solicitado", "EXITOSO");
            }
        }
    }



    protected void btnImpDocumentpPdf_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ImpresionPDF(out sMensajeError, out sEtiqueta);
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
    
    private void ImpresionPDF(out string sMensajeError, out string sEtiqueta)
    {
        
        string Respuestas, numeroTarjetaReal, contratoTexto;
        Decimal totalInteres = 0;
        sEtiqueta = "";
        sMensajeError = "";

           
        try
        {
            string sPVError, sError;
            int aux1 = 1, aux = 2;

            DateTime fechaActual = DateTime.Now;
            string nombreMes = ObtenerNombreMes(fechaActual.Month);

            string fechaFormateada = String.Format("Cuenca, a los {0} días del mes de {1} de {2}", fechaActual.Day, nombreMes, fechaActual.Year);

            //string fic = r.pathTemp + @"temp\CambioToken_" + DateTime.Now.Ticks + ".pdf";
            string fic = @"c:\temp\CambioToken3.pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Cooperativa CREA");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(20.0f, 20.0f, 50.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            /////**************INICIO CABECERA*****************************

            


            iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
            ("EXCLUSIÓN DE RESPONSABILIDAD" + "\n" +
            "" + "\n" , iTextSharp.text.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
            p1.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p1.Font.IsBold();
            p1.Add(c1);
            Doc.Add(p1);

            iTextSharp.text.Chunk c4 = new iTextSharp.text.Chunk
            (fechaFormateada, iTextSharp.text.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p4 = new iTextSharp.text.Paragraph();
            p4.Alignment = iTextSharp.text.Element.ALIGN_RIGHT;
            p4.Add(c4);
            Doc.Add(p4);

            iTextSharp.text.Chunk c2 = new iTextSharp.text.Chunk
            ("\n" +
            "\n" + 
            "Yo " + txtApellidoPat.Text + " " + txtApellidoMat.Text + " "+ txtNombres.Text + ", con número de identificación " + txtNumeroId.Text + " autorizo a Cooperativa CREA realizar el envío de códigos de seguridad por uso de CREAmovil y CREAvirtual, " +
            "a mi dirección de correo electrónico registrado en la Cooperativa. " + "\n" + "Además, deslindo de responsabilidad a la entidad en caso de presentarse un uso" +
            " inadecuado con mi correo electrónico.  " + "\n" +
            "" + "\n" +
            "" + "\n", iTextSharp.text.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.NORMAL));
            iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
            p2.Alignment = iTextSharp.text.Element.ALIGN_JUSTIFIED;
            p2.Add(c2);
            Doc.Add(p2);


            iTextSharp.text.Chunk c3 = new iTextSharp.text.Chunk
           ("Atentamente" + "\n" +
           "" + "\n" +
           "" + "\n" +
           "_____________________________" + "\n" +
           txtApellidoPat.Text + " " + txtApellidoMat.Text + " " + txtNombres.Text, iTextSharp.text.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.BOLD));
            iTextSharp.text.Paragraph p3 = new iTextSharp.text.Paragraph();
            p3.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
            p3.Add(c3);
            Doc.Add(p3);




            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
           
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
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

            sEtiqueta = "Exception :  IMPRIMIR COMPROBANTE";
            sError = "Ha ocurrido un error al momento de imprimir el comprobante..." + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea;
        }

    }
    
     
    /*public void ImpresionPDF(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        clsTexto t = new clsTexto();
        string sIP = Request.UserHostAddress;
        // string fic = r.pathTemp + @"temp\Generador_" + sIP + ".pdf";
        string fic = @"c:\temp\CambioToken3.pdf";

        //********INICIO PDF*******
        System.IO.StringWriter sw = new System.IO.StringWriter();
        string html = sw.ToString();

        string pdfpath = Server.MapPath("PDFs");

        Document Doc = new Document(iTextSharp.text.PageSize.A4.Rotate(), 15, 15, 17, 17);
        Doc.AddAuthor("Juancar Barrera");
        Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

        //Doc.SetMargins.(40.0f, 40.0f, 90.0f, 60f);
        iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

        try
        {

            PdfWriter writer = PdfWriter.GetInstance(Doc, new System.IO.FileStream(fic, System.IO.FileMode.Create));

            PdfWriterEvents writerEvent = new PdfWriterEvents(watermark);
            writer.PageEvent = writerEvent;       ///funcion para sello de agua
            writer.PageEvent = new PDFFooter();   ///funcion para numeros de pagina
            Doc.Open();
            PdfContentByte cb = writer.DirectContent;



            //Bottom left coordinates followed by width, height and radius of corners
            //cb.RoundRectangle(30f, 675f, 580f, 50f, 20f);
            //cb.Stroke();

            //cb.Circle(120f, 520f, 20f);
            //cb.Stroke();

            //cb.MoveTo(118f, 520f);
            //cb.LineTo(122f, 520f);
            //cb.Stroke();
            //cb.MoveTo(120f, 518f);
            //cb.LineTo(120f, 522f);
            //cb.Stroke();

            iTextSharp.text.Chunk c1 = new iTextSharp.text.Chunk
    ("PAGO DE SERVICIOS" + "\n\n" +
     "COOPERATIVA DE AHORRO Y CREDITO " + "\n\n", iTextSharp.text.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.BOLD));
                iTextSharp.text.Paragraph p1 = new iTextSharp.text.Paragraph();
                p1.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                p1.Font.IsBold();
                p1.Add(c1);
                Doc.Add(p1);

                iTextSharp.text.Chunk c2 = new iTextSharp.text.Chunk
                ("RUC: ", iTextSharp.text.FontFactory.GetFont("Calibri", 11, iTextSharp.text.Font.NORMAL));
                iTextSharp.text.Paragraph p2 = new iTextSharp.text.Paragraph();
                p2.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                p2.Add(c2);


        }
        catch (Exception ex)
        {

        }

        System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new System.IO.StringReader(html));
        Doc.Close();
        string path = fic;
        System.Net.WebClient client = new System.Net.WebClient();
        Byte[] buffer = client.DownloadData(path);

        if (buffer != null)
        {
            Response.ContentType = "application/pdf";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + path);
            Response.TransmitFile(path);
        }

    }
    */

    public class PDFFooter : PdfPageEventHelper
     {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }
        #endregion
        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {
            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
            }
        }

        // write on end of each page
        int cont, suma;
        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            //******************NUMERACION  DE PAGINAS*************************
            r2d2 rRuta = new r2d2();
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            //********************FIN NUMERACION DE PAGINA************************************

 
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();
        }
    }

    // Función para obtener el nombre del mes a partir del número del mes
    private string ObtenerNombreMes(int numeroMes)
    {
        switch (numeroMes)
        {
            case 1:
                return "Enero";
            case 2:
                return "Febrero";
            case 3:
                return "Marzo";
            case 4:
                return "Abril";
            case 5:
                return "Mayo";
            case 6:
                return "Junio";
            case 7:
                return "Julio";
            case 8:
                return "Agosto";
            case 9:
                return "Septiembre";
            case 10:
                return "Octubre";
            case 11:
                return "Noviembre";
            case 12:
                return "Diciembre";
            default:
                return "Mes Desconocido";
        }
    }
}