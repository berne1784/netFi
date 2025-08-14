using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosCaja;
using System.Diagnostics;
using Ionic.Zip;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using CapaDeValidacion;

public partial class Caja_CajaFondoSmart : System.Web.UI.Page
{
    r2d2 r = new r2d2();
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
        const string CODIGO_OPCION = "CAJA_FONDO_SMART";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            btnImprimir.Enabled = false;
        }
    }

    private void CuentasSocio(out string sMensajeError, out string sEtiqueta)
    {
        string  sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsFondoSmart((objGeneral)Session["servidor"])).CuentasSocio(txtCodigoSocio.Text, out sError);
            if (sError.Length == 0)
            {
                grdCuentasSocio.DataSource = ds.Tables[0];
                grdCuentasSocio.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR CUENTAS";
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

            sEtiqueta = "Exception : CUENTAS SOCIO";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ListaContratos(out string sMensajeError, out string sEtiqueta)
    {
        string sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsFondoSmart((objGeneral)Session["servidor"])).ListaContratos(((objUsario)Session["usuarios"]).SCodigoEmp,txtCodigoSocio.Text, out sError);
            if (sError.Length == 0)
            {
                grdContratos.DataSource = ds.Tables[0];
                grdContratos.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR CUENTAS";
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

            sEtiqueta = "Exception : CUENTAS SOCIO";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void Parametros(string sPlazoMeses,string sMonto, out string sMensajeError,out string sEtiqueta)
    {
        string sPV_Error, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds =  (new clsFondoSmart((objGeneral)Session["servidor"])).ParametrosFondoSmart(sPlazoMeses, sMonto, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows[0]["codigo_producto"].ToString().Length != 0 && ds.Tables[0].Rows[0]["tasa_interes"].ToString().Length != 0)
                    {
                        lblCodigoProducto.Text = ds.Tables[0].Rows[0]["codigo_producto"].ToString();
                        lblTasaInteres.Text = ds.Tables[0].Rows[0]["tasa_interes"].ToString();

                        if (txtPlazo.Text.Length != 0)
                        {
                            lblFechaVencimiento.Text = System.DateTime.Now.AddMonths(int.Parse(txtPlazo.Text)).ToString("dd/MM/yyyy");

                            lblFechaVencimientoDescrip.Text = System.DateTime.Now.AddMonths(int.Parse(txtPlazo.Text)).ToString("dd") + " de " +
                                                              System.DateTime.Now.AddMonths(int.Parse(txtPlazo.Text)).ToString("MMMM") + " de " +
                                                              System.DateTime.Now.AddMonths(int.Parse(txtPlazo.Text)).ToString("yyyy");
                        }
                    }
                    else
                    {
                        sMensajeError = "No existe la configuración del Ahorro Smart.";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : PARAMETROS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : PARAMETROS";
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

            sEtiqueta = "Exception : PARAMETROS";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }


    private void DatosSocio()
    {
        string sError = "";
        try
        {
            //DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select case when sing_tipopersona = 1 then s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat || ' ' || mcli_nombres else mcli_razon_social end nombres_socio, mcli_numero_id from socios s where codigo_socio = " + txtCodigoSocio.Text, out sError));
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("SELECT nombres_socio, mcli_numero_id FROM v_datos_socios WHERE codigo_socio = " + txtCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                lblNombreSocio.Text = ds.Tables[0].Rows[0]["nombres_socio"].ToString();
                txtCedulaRUC.Text = ds.Tables[0].Rows[0]["mcli_numero_id"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void GuardarInformacion()
    {
        string sPV_Error = "", sError = "", sOUTCodigoAhorroMovil;
        
        try
        {
            if (txtCodigoSocio.Text.Length == 0 || lblNombreSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la información del socio.");
                return;
            }

            if (txtPlazo.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el plazo en meses.");
                return;
            }

            if (lblTasaInteres.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la tasa de interes.");
                return;
            }

            if (lblNumeroCuentaAhorroVista.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que selecionar una cuenta.");
                return;
            }

            if (txtMonto.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el monto.");
                return;
            }

            if ((new clsFondoSmart((objGeneral)Session["servidor"])).GuardarAhorroSmart(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, 
                                                                    ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,"1","1","1",
                                                                    txtCodigoSocio.Text,lblCodigoProducto.Text,lblNumeroCuentaAhorroVista.Text,
                                                                    txtPlazo.Text, txtMonto.Text,lblTasaInteres.Text,System.DateTime.Now.ToString("dd/MM/yyyy"),
                                                                    lblFechaVencimiento.Text, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                    "VENTANILLA",txtObservaciones.Text, lblNumeroAhorroSmart.Text.Length==0 ? "0": lblNumeroAhorroSmart.Text, 
                                                                    out sOUTCodigoAhorroMovil, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    btnImprimir.Enabled = true;
                    lblNumeroAhorroSmart.Text = sOUTCodigoAhorroMovil;
                    OKMessageBox1.ShowMessage("El ahorro de guardo exitosamente");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        GuardarInformacion();
    }

    protected void bnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("CajaFondoSmart.aspx");
    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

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
            //base.OnOpenDocument(writer, document);
            /*PdfPTable tabFot = new PdfPTable(new float[] { 1F });
            tabFot.SpacingAfter = 10F;
            PdfPCell cell;
            tabFot.TotalWidth = 300F;
            cell = new PdfPCell(new Phrase("Header"));
            tabFot.AddCell(cell);
            tabFot.WriteSelectedRows(0, -1, 150, document.Top, writer.DirectContent);*/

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

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;


            // add header image; PdfPCell() overload sizes image to fit cell

            //*****PRODUCCION

            // PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_NET\financiero\imagenes\CreaLogo.png"), true);
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //head.WriteSelectedRows(0, -1,page.Width / 2 + 200, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************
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

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        string sError = "";

        try
        {
            if (lblNumeroAhorroSmart.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la secuencia del Fondo Smart.");
                return;
            }

            DataSet ds = ((new clsFondoSmart((objGeneral)Session["servidor"])).DatosImpresion(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumeroAhorroSmart.Text, out sError));
            if (sError.Length != 0)
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS IMPRESION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS IMPRESION");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\FondoSmart1_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(35f, 35f, 50f, 50f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();
            Doc.Open();

            Chunk c = new Chunk
            ("CONTRATO DE TÉRMINOS Y CONDICIONES DE USO DE FONDO SMART.", FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph p = new Paragraph();
            p.Alignment = Element.ALIGN_CENTER;
            p.Add(c);
            Doc.Add(p);


            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);
            Font letraTablaTit = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.BOLD);

            PdfPTable tabContenido = new PdfPTable(1);
            tabContenido.WidthPercentage = 100;
            tabContenido.TotalWidth = page.Width - 100;
            float[] widthTabCon = new float[] { .3f };
            tabContenido.SetWidths(widthTabCon);
            tabContenido.SpacingBefore = 5;

            //-----
            PdfPCell celdCC1 = new PdfPCell(new Phrase("En la ciudad de Cuenca, a los "+System.DateTime.Now.ToString("dd")+" días del mes de "+ System.DateTime.Now.ToString("MMMM") + " del año "+ System.DateTime.Now.ToString("yyyy") + " comparece por una parte la Cooperativa de Ahorro y Crédito CREA en adelante CREA; " +
             "y por otra parte comparece el señor(a) " + ds.Tables[0].Rows[0]["nombres"].ToString() + " con cédula de ciudadanía número " + ds.Tables[0].Rows[0]["identificacion"].ToString() + " en adelante El SOCIO." + "\n" +
             "El presente instrumento regula los términos y condiciones para el manejo y responsabilidad del producto denominado fondo smart;  al continuar y aceptar el presente " +
             "instrumento habrá confirmado que revisó y aprobó los términos y condiciones de este acuerdo íntegramente.  " +
             "El socio autoriza a CREA a que pueda utilizar  y guardar sus datos personales y consiente para que en caso de ser necesario sean consultados o verificados; " +
             "de igual manera autoriza a realizar cualquier llamada o enviar mensajes en orden de consultarle cualquier información adicional en caso de ser necesario.", letraTabla));
            celdCC1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC1);
            //---

            //---
            PdfPCell celdCC2 = new PdfPCell(new Phrase("\nPRIMERA: ANTECEDENTES", letraTablaTit));
            celdCC2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC2);
            //---

            //---
            PdfPCell celdCC3 = new PdfPCell(new Phrase("CREA con el fin de ampliar sus servicios ha decidido brindar a los socios la oportunidad de ahorrar por medio de sus plataformas virtuales  " +
            "CREA MOVIL Y CREA EN LINEA que en adelante se denominarán como servicios electrónicos. Para dicho fin CREA declara que es una entidad financiera que cuenta con las " +
            "certificaciones de seguridad requeridas por la Superintendencia de Economía Popular y Solidaria. ", letraTabla));
            celdCC3.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC3);
            //---

            //---
            PdfPCell celdCC4 = new PdfPCell(new Phrase("\nSEGUNDA: COMUNICACIONES ELECTRÓNICAS ENTRE CREA Y EL SOCIO", letraTablaTit));
            celdCC4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC4);
            //---

            //---
            PdfPCell celdCC5 = new PdfPCell(new Phrase("El socio acepta que todas las notificaciones y comunicaciones relacionadas con los servicios electrónicos " +
            "así como movimientos y transacciones que realice utilizando dichas plataformas lo hará de forma electrónica, considerando que entiende que los términos y condiciones de este " +
            "acuerdo son en su totalidad de manera electrónica.", letraTabla));
            celdCC5.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC5);
            //---

            //---
            PdfPCell celdCC6 = new PdfPCell(new Phrase("\nTERCERA: CONDICIONES", letraTablaTit));
            celdCC6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC6);
            //---

            //---
            PdfPCell celdCC7 = new PdfPCell(new Phrase("Al iniciar el fondo smart el socio necesita depositar el valor de DIEZ DÓLARES con 00/100 por primera vez, desde ese momento en adelante podrá realizar " +
           "los depósitos que requiera sin limitación alguna en monto y periodicidad.  El socio declara que conoce que el plazo mínimo de ahorro es de 12 meses y despúes de este plazo " +
           "el socio podrá retirar los ahorros los cuales serán transferidos automáticamente a su cuenta de ahorros.\n" +
           "El socio conoce y acepta que el interés que se generará de 12 a 48 meses será del 8% y de 48 meses en adelante será del 9%\n" +
           "El socio conoce y acepta que en caso de no depositar valor alguno durante 180 días la cuenta será inactiva.", letraTabla));
            celdCC7.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC7);
            //---

            //---
            PdfPCell celdCC8 = new PdfPCell(new Phrase("\nCUARTA: OBJETO Y CONDICIONES", letraTablaTit));
            celdCC8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC8);
            //---

            //---
            PdfPCell celdCC9 = new PdfPCell(new Phrase("EL socio inicia el presente fondo smart  y una vez finalizado solicita que sea transferido a su cuenta de ahorros número " + ds.Tables[0].Rows[0]["cuen_numero_cuenta_av"].ToString() + ".", letraTabla));
            celdCC9.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC9);
            //---

            //---
            PdfPCell celdCC10 = new PdfPCell(new Phrase("\nQUINTA: AUTORIZACIÓN DEL SOCIO", letraTablaTit));
            celdCC10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC10);
            //---

            //---
            PdfPCell celdCC11 = new PdfPCell(new Phrase("Autorizo expresamente a CREA para que obtenga de cualquier fuente de información autorizado para operar en el país, mi referencia personal y / o patrimonial, anterior, actual y / o posterior a la  aceptación de esta autorización.\n" +
            "AUTORIZO expresamente a CREA que envíe a mi celular o correo electrónico registrado, todas las notificaciones que sean pertinentes.\n" +
            "AUTORIZO  a CREA conservar durante el tiempo que sea necesario  el registro electrónico de las transacciones que sean efectuadas.\n" +
            "AUTORIZO a CREA para que en caso de ser necesario materialice y desmaterialice todo dato que permita determinar el origen , el destino del mensaje, la fecha y la hora en que fue creado, generado, procesado, enviado , recibido y archivado." +
            "AUTORIZO a CREA para que en caso de ser requerido obtenga toda la información de la transferencia realizada a mi cuenta de ahorros en razón de verificación o justificación de los fondos." +
            "DECLARO  que conozco que la aceptación electrónica tiene igual validez y se le reconocen los mismos efectos  juridicos que a una firma manuscrita.", letraTabla));
            celdCC11.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCC11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tabContenido.AddCell(celdCC11);

            Doc.Add(tabContenido);

            PdfPTable tab1 = new PdfPTable(2);
            tab1.WidthPercentage = 100;
            tab1.TotalWidth = page.Width - 100;
            //tab1.HorizontalAlignment = 1;
            float[] widthTab1 = new float[] { .01f, .3f };
            tab1.SetWidths(widthTab1);
            tab1.SpacingBefore = 5;
            //---

            //---
            PdfPCell celdCC01 = new PdfPCell(new Phrase("\nSEXTA: OBLIGACIONES DEL SOCIO", letraTablaTit));
            celdCC01.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCC01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCC01.Colspan = 2;
            tab1.AddCell(celdCC01);
            //---

            //---
            PdfPCell celdC1 = new PdfPCell(new Phrase("1", letraTabla));
            celdC1.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC1);

            PdfPCell celdC2 = new PdfPCell(new Phrase("Es obligación del socio tener el equipo tecnológico necesario para poder acceder por medio del internet a los servicios electrónicos que brinda CREA.", letraTabla));
            celdC2.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC2);
            //---

            //---
            PdfPCell celdC3 = new PdfPCell(new Phrase("2", letraTabla));
            celdC3.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC3);

            PdfPCell celdC4 = new PdfPCell(new Phrase("Cumplir las instrucciones y recomendaciones en cuanto a la forma de manipular los servicios electrónicos y las seguridades del mismo.", letraTabla));
            celdC4.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC4);
            //---

            //---
            PdfPCell celdC5 = new PdfPCell(new Phrase("3", letraTabla));
            celdC5.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC5);

            PdfPCell celdC6 = new PdfPCell(new Phrase("El socio deberá tener una identificación de usuario (ID) y una contraseña que serán verificados y aceptados por el sistema web o app "+
                                                      "cada vez que el socio desee acceder al servicio electrónico respectivo. La contraseña será la que fue registrada previamente, misma que podrá ser modificada tantas veces como el socio lo requiera", letraTabla));
            celdC6.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC6);
            //---

            //---
            PdfPCell celdC7 = new PdfPCell(new Phrase("4", letraTabla));
            celdC7.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC7.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC7);

            PdfPCell celdC8 = new PdfPCell(new Phrase("Custodiar y mantener en absoluta reserva el usuario, contraseña, clave y /o código de seguridad o Token, que permitan el acceso y uso de los servicios electrónicos; siendo de exclusiva "+
                                                      "responsabilidad del socio los efectos que puedan ocasionar el acceso a su usuario, contraseña, clave y o código de seguridad por parte de terceros.", letraTabla));
            celdC8.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC8.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC8);
            //---

            //---
            PdfPCell celdC9 = new PdfPCell(new Phrase("5", letraTabla));
            celdC9.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC9.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC9);

            PdfPCell celdC10 = new PdfPCell(new Phrase("Confirmar que acepta el fondo SMART así como sus condiciones mediante el ingreso de su clave de seguridad confidencial.", letraTabla));
            celdC10.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC10.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC10);
            //---

            //---
            PdfPCell celdC11 = new PdfPCell(new Phrase("6", letraTabla));
            celdC11.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC11.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC11);

            PdfPCell celdC12 = new PdfPCell(new Phrase("Informar a CREA tan pronto tenga conocimiento que los medios de seguridad proporcionados fueron o pudieran estar comprometidos, "+
                                                       "extraviados, sustraidos o vulnerados. De la misma manera en caso de pérdida o hurto de la contraseña el socio tiene la obligación "+
                                                       "de informar a la brevedad posible a CREA de forma escrita o por medio de un mensaje por los canales electrónicos  que su ID y o "+
                                                       "contraseña ha sido usada indebidamente, hurtada o vulnerada. En el momento en que CREA confirme el recibo de dicha comunicación suspenderá, "+
                                                       "sin respondabilidad de ningún tipo, cualquier instrucción o transacción que haya recibido con el usuario del ID y contraseñas reportados.", letraTabla));
            celdC12.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC12.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC12);
            //---

            //---
            PdfPCell celdC13 = new PdfPCell(new Phrase("7", letraTabla));
            celdC13.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC13.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC13);

            PdfPCell celdC14 = new PdfPCell(new Phrase("A cumplir con las obligaciones que  se generen de este instrumento.", letraTabla));
            celdC14.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC14.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab1.AddCell(celdC14);

            Doc.Add(tab1);
            //*********

            //*********
            PdfPTable tab2 = new PdfPTable(2);
            tab2.WidthPercentage = 100;
            tab2.TotalWidth = page.Width - 100;
            //tab1.HorizontalAlignment = 1;
            float[] widthTab2 = new float[] { .01f, .3f };
            tab2.SetWidths(widthTab2);
            tab2.SpacingBefore = 5;
            //---

            //---
            PdfPCell celdCC15 = new PdfPCell(new Phrase("\nSÉPTIMA: ACEPTACIÓN DE CONDICIONES POR PARTE DEL SOCIO", letraTablaTit));
            celdCC15.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCC15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCC15.Colspan = 2;
            tab2.AddCell(celdCC15);
            //---

            //---
            PdfPCell celdC15 = new PdfPCell(new Phrase("1", letraTabla));
            celdC15.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC15.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC15);

            PdfPCell celdC16 = new PdfPCell(new Phrase("El socio acepta que las notificaciones enviadas en el futuro se enviarán electrónicamente a la "+
                                                       "dirección de correo electrónico y /o al dispositivo móvil registrado con el número de teléfono "+
                                                       "celular y correo electrónico  otorgado durante el proceso de configuración y registro.", letraTabla));
            celdC16.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC16.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC16);
            //---

            //---
            PdfPCell celdC17 = new PdfPCell(new Phrase("2", letraTabla));
            celdC17.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC17.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC17);

            PdfPCell celdC18 = new PdfPCell(new Phrase("En caso de cambios de correo electrónico, número de teléfono celular o algún otro dato de "+
                                                       "contacto el socio acepta que tiene la obligación de notificar a CREA inmediatamente. "+
                                                       "En caso de que no actualice sus datos o registre cambios  el socio entiende y acepta que las "+
                                                       "comunicaciones y notificaciones enviadas por CREA serán consideradas como enviadas directamente al socio.", letraTabla));
            celdC18.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC18.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC18);
            //---

            //---
            PdfPCell celdC19 = new PdfPCell(new Phrase("3", letraTabla));
            celdC19.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC19.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC19);

            PdfPCell celdC20 = new PdfPCell(new Phrase("El socio acepta que todo acceso y /o cualquier operación y/o transacción "+
                                                       "efectuados con el ID y la contraseña verificada y aceptada por el sistema, será "+
                                                       "considerada válida, auténtica y con la misma fueza legal que si hubiese sido "+
                                                       "realizada y firmada física y personalmente por él.", letraTabla));
            celdC20.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC20.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC20);
            //---

            //---
            PdfPCell celdC21 = new PdfPCell(new Phrase("4", letraTabla));
            celdC21.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC21.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC21);

            PdfPCell celdC22 = new PdfPCell(new Phrase("El socio acepta que fue instruido y conoce que la contraseña es personal e "+
                                                       "intransferible, por lo que tendrá la obligación y responsabilidad exclusiva "+
                                                       "de custodiar la información manteniendo confidencialidad y sigilo; por tal "+
                                                       "razón el socio asume todas las consecuencias de su divulgación a terceros "+
                                                       "y el uso indebido de la misma, liberando a CREA los perjuicios que se deriven del incumplimiento de esta obligación. ", letraTabla));
            celdC22.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC22.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC22);
            //---

            //---
            PdfPCell celdC23 = new PdfPCell(new Phrase("5", letraTabla));
            celdC23.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC23.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC23);

            PdfPCell celdC24 = new PdfPCell(new Phrase("Al utilizar  los servicios electrónicos de CREA el socio conoce que las interacciones por "+
                                                       "internet nunca serán totalmente privadas ni seguras, y que el nivel de seguridad de su "+
                                                       "dispositivo es de su responsabilidad. Aunque CREA interponga todas las medidas de seguridad "+
                                                       "necesarias para proteger el contenido de las transacciones o comunicaciones, "+
                                                       "CREA no se hace responsable por cualquier virus o daño informatico o tecnológico que se pudiera "+
                                                       "presentarse en el transcurso de la manipulación de los servicios electrónicos.", letraTabla));
            celdC24.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC24.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC24);
            //---

            //---
            PdfPCell celdC25 = new PdfPCell(new Phrase("6", letraTabla));
            celdC25.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC25.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC25);

            PdfPCell celdC26 = new PdfPCell(new Phrase("CREA no será responsable directa ni indirectamente por la información, "+
                                                       "las instrucciones, configuraciones y registros incorrectos que el socio entregue. ", letraTabla));
            celdC26.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC26);
            //---

            //---
            PdfPCell celdC27 = new PdfPCell(new Phrase("7", letraTabla));
            celdC27.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC27);

            PdfPCell celdC28 = new PdfPCell(new Phrase("El socio acepta y comprende que  CREA depende de la información que el socio de a "+
                                                       "conocer, por lo que autoriza a tomar acción a partir de toda instrucción que provenga "+
                                                       "del usuario y contraseña registrado.", letraTabla));
            celdC28.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab2.AddCell(celdC28);

            Doc.Add(tab2);

            PdfPTable tab3 = new PdfPTable(2);
            tab3.WidthPercentage = 100;
            tab3.TotalWidth = page.Width - 100;
            //tab1.HorizontalAlignment = 1;
            float[] widthTab3 = new float[] { .01f, .3f };
            tab3.SetWidths(widthTab3);
            tab3.SpacingBefore = 5;
            //---

            //---
            PdfPCell celdCC29 = new PdfPCell(new Phrase("\nOCTAVA: RESPONSABILIDADES DEL SOCIO", letraTablaTit));
            celdCC29.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCC29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCC29.Colspan = 2;
            tab3.AddCell(celdCC29);
            //---

            //----
            PdfPCell celdC29 = new PdfPCell(new Phrase("1", letraTabla));
            celdC29.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC29.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab3.AddCell(celdC29);

            PdfPCell celdC30 = new PdfPCell(new Phrase("Usar los servicios electrónicos para lo que estan diseñados "+
                                                       "siguiendo los parámetros e instrucciones establecidos.", letraTabla));
            celdC30.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC30.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab3.AddCell(celdC30);
            //---

            //---
            PdfPCell celdC31 = new PdfPCell(new Phrase("2", letraTabla));
            celdC31.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC31.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab3.AddCell(celdC31);

            PdfPCell celdC32 = new PdfPCell(new Phrase("CREA no se responsabiliza de las acciones ejecutadas en los servicios electrónicos "+
                                                       "por los menores de edad sin la autorización de los padres, representantes, tutores "+
                                                       "legales o quien ejerza la patria potestad o custodia del menor , pues el socio "+
                                                       "acepta que es su responsabilidad velar por los intereses de los menores de edad.", letraTabla));
            celdC32.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC32.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab3.AddCell(celdC32);
            //---

            Doc.Add(tab3);

            PdfPTable tab4 = new PdfPTable(2);
            tab4.WidthPercentage = 100;
            tab4.TotalWidth = page.Width - 100;
            //tab1.HorizontalAlignment = 1;
            float[] widthTab4 = new float[] { .01f, .3f };
            tab4.SetWidths(widthTab4);
            tab4.SpacingBefore = 5;
            //---

            //---
            PdfPCell celdCC33 = new PdfPCell(new Phrase("\nNOVENA: DERECHOS DE CREA", letraTablaTit));
            celdCC33.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCC33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCC33.Colspan = 2;
            tab4.AddCell(celdCC33);
            //---

            //---
            PdfPCell celdCC033 = new PdfPCell(new Phrase("Son considerados como derechos de CREA, sin limitarse a éstos:", letraTablaTit));
            celdCC033.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCC033.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCC033.Colspan = 2;
            tab4.AddCell(celdCC033);
            //---

            //---
            PdfPCell celdC33 = new PdfPCell(new Phrase("1", letraTabla));
            celdC33.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC33.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab4.AddCell(celdC33);

            PdfPCell celdC34 = new PdfPCell(new Phrase("El derecho de ampliar o incluir nuevas operaciones a las disponibles en los servicios electrónicos, "+
                                                       "suspender temporal o indefinidamente, limitar, eliminar y/ o restringir, a su discreción, cualquiera "+
                                                       "de los servicios habilitados . ", letraTabla));
            celdC34.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC34.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab4.AddCell(celdC34);
            //---

            //---
            PdfPCell celdC35 = new PdfPCell(new Phrase("2", letraTabla));
            celdC35.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC35.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab4.AddCell(celdC35);

            PdfPCell celdC36 = new PdfPCell(new Phrase("Determinar a su criterio qué transacciones no deben ser autorizadas. ", letraTabla));
            celdC36.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab4.AddCell(celdC36);
            //---

            //---
            PdfPCell celdC37 = new PdfPCell(new Phrase("3", letraTabla));
            celdC37.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab4.AddCell(celdC37);

            PdfPCell celdC38 = new PdfPCell(new Phrase("Limitar los montos o número de transacciones que el socio pueda realizar por día. ", letraTabla));
            celdC38.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab4.AddCell(celdC38);
            //---

            //---
            PdfPCell celdC39 = new PdfPCell(new Phrase("4", letraTabla));
            celdC39.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC39.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab4.AddCell(celdC39);

            PdfPCell celdC40 = new PdfPCell(new Phrase("Las demás establecidas en la ley y en este instrumento.", letraTabla));
            celdC40.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC40.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab4.AddCell(celdC40);

            Doc.Add(tab4);

            PdfPTable tab5 = new PdfPTable(2);
            tab5.WidthPercentage = 100;
            tab5.TotalWidth = page.Width - 100;
            //tab1.HorizontalAlignment = 1;
            float[] widthTab5 = new float[] { .01f, .3f };
            tab5.SetWidths(widthTab5);
            tab5.SpacingBefore = 5;
            //---

            //---
            PdfPCell celdCC41 = new PdfPCell(new Phrase("\nDÉCIMA: OBLIGACIONES DE CREA", letraTablaTit));
            celdCC41.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCC41.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCC41.Colspan = 2;
            tab5.AddCell(celdCC41);
            //---

            //---
            PdfPCell celdC41 = new PdfPCell(new Phrase("1", letraTabla));
            celdC41.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC41.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab5.AddCell(celdC41);

            PdfPCell celdC42 = new PdfPCell(new Phrase("Dentro del término pactado, tiene la obligación de ejecutar y confirmar la ejecución "+
                                                       "de aquellas instrucciones que el socio efectúe con el cumplimiento de los requerimientos "+
                                                       "establecidos en el sistema, salvo que por razones de seguridad y causas ajenas de CREA no "+
                                                       "puedan realizarse. ", letraTabla));
            celdC42.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC42.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab5.AddCell(celdC42);
            //---

            //---
            PdfPCell celdC43 = new PdfPCell(new Phrase("2", letraTabla));
            celdC43.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC43.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab5.AddCell(celdC43);

            PdfPCell celdC44 = new PdfPCell(new Phrase("CREA mantendrá en estricta confidencialidad la información relacionada con el socio, "+
                                                       "las operaciones que éste realice y el listado de las direcciones de correo electrónico y "+
                                                       "números de celular que han registrado, tomando todas las medidas necesarias para evitar "+
                                                       "que terceras personas accedan a cualquier información del socio. Sin embargo, "+
                                                       "por este medio, el socio autoriza a CREA para que solicite y obtenga cualquier información "+
                                                       "que sea necesaria para la Entidad Financiera.", letraTabla));
            celdC44.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC44.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab5.AddCell(celdC44);
            //---

            //---
            PdfPCell celdC45 = new PdfPCell(new Phrase("3", letraTabla));
            celdC45.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC45.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab5.AddCell(celdC45);

            PdfPCell celdC46 = new PdfPCell(new Phrase("CREA expondrá la información confidencial del socio cuando sea por petición de la autoridad "+
                                                       "judicial competente, cuando sea necesario para completar las transferencias.", letraTabla));
            celdC46.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC46.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab5.AddCell(celdC46);

            Doc.Add(tab5);

            PdfPTable tab6 = new PdfPTable(2);
            tab6.WidthPercentage = 100;
            tab6.TotalWidth = page.Width - 100;
            //tab1.HorizontalAlignment = 1;
            float[] widthTab6 = new float[] { .01f, .3f };
            tab6.SetWidths(widthTab6);
            tab6.SpacingBefore = 5;
            //---

            //---
            PdfPCell celdCC47 = new PdfPCell(new Phrase("\nDÉCIMA PRIMERA: CREA NO SERA RESPONSABLE", letraTablaTit));
            celdCC47.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCC47.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCC47.Colspan = 2;
            tab6.AddCell(celdCC47);
            //---

            //---
            PdfPCell celdC47 = new PdfPCell(new Phrase("1", letraTabla));
            celdC47.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC47.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab6.AddCell(celdC47);

            PdfPCell celdC48 = new PdfPCell(new Phrase("Por daños o perjuicios que sufra el socio, si éstos son el resultado de interrupciones de los "+
                                                       "servicios financieros, de electricidad, mala manipulación, uso indebido y las demas que se "+
                                                       "establezcan en este acuerdo. ", letraTabla));
            celdC48.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC48.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab6.AddCell(celdC48);
            //---

            //---
            PdfPCell celdC49 = new PdfPCell(new Phrase("2", letraTabla));
            celdC49.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC49.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab6.AddCell(celdC49);

            PdfPCell celdC50 = new PdfPCell(new Phrase("Por razón de caso fortuito o fuerza mayor.", letraTabla));
            celdC50.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC50.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab6.AddCell(celdC50);
            //---

            //---
            PdfPCell celdC51 = new PdfPCell(new Phrase("3", letraTabla));
            celdC51.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC51.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab6.AddCell(celdC51);

            PdfPCell celdC52 = new PdfPCell(new Phrase("Por ejecución de las órdenes o instrucciones "+
                                                       "del socio que hayan sido procesadas basadas en datos incorrectos incompletos, "+
                                                       "errados o que de alguna forma resulten equivocos. ", letraTabla));
            celdC52.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC52.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab6.AddCell(celdC52);
            //---

            //---
            PdfPCell celdC53 = new PdfPCell(new Phrase("4", letraTabla));
            celdC53.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC53.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab6.AddCell(celdC53);

            PdfPCell celdC54 = new PdfPCell(new Phrase("Por las acciones realizadas, uso indebido , pérdida o robo de la ID y/o contraseñas "+
                                                       "de personas no autorizadas. ", letraTabla));
            celdC54.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC54.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab6.AddCell(celdC54);
            //---

            //---
            PdfPCell celdC55 = new PdfPCell(new Phrase("5", letraTabla));
            celdC55.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC55.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab6.AddCell(celdC55);

            PdfPCell celdC56 = new PdfPCell(new Phrase("Por pérdida o daño por mala manipulación de los servicios electrónicos.", letraTabla));
            celdC56.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC56.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab6.AddCell(celdC56);

            Doc.Add(tab6);

            PdfPTable tab7 = new PdfPTable(2);
            tab7.WidthPercentage = 100;
            tab7.TotalWidth = page.Width - 100;
            //tab1.HorizontalAlignment = 1;
            float[] widthTab7 = new float[] { .01f, .3f };
            tab7.SetWidths(widthTab7);
            tab7.SpacingBefore = 5;
            //---

            //---
            PdfPCell celdCC57 = new PdfPCell(new Phrase("\nDECIMA SEGUNDA: ACUERDO DE LAS PARTES", letraTablaTit));
            celdCC57.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCC57.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCC57.Colspan = 2;
            tab7.AddCell(celdCC57);
            //---

            //---
            PdfPCell celdC57 = new PdfPCell(new Phrase("1", letraTabla));
            celdC57.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC57.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab7.AddCell(celdC57);

            PdfPCell celdC58 = new PdfPCell(new Phrase("El socio se compromete a hacer uso correcto del sistema de  web transaccional y App, "+
                                                       "para así disminuir los riesgos de interacciones ilegítima, ilegales o fraudulentas.", letraTabla));
            celdC58.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC58.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab7.AddCell(celdC58);
            //---

            //---
            PdfPCell celdC59 = new PdfPCell(new Phrase("2", letraTabla));
            celdC59.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC59.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab7.AddCell(celdC59);

            PdfPCell celdC60 = new PdfPCell(new Phrase("El socio  reconoce que CREA no tiene la obligación de investigar sobre la manipulación "+
                                                       "de contraseñas o usuarios realizados con la id o contraseña del el /ella, tampoco sobre "+
                                                       "transacciones u operaciones realizadas.", letraTabla));
            celdC60.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC60.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab7.AddCell(celdC60);
            //---

            //---
            PdfPCell celdC61 = new PdfPCell(new Phrase("3", letraTabla));
            celdC61.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC61.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab7.AddCell(celdC61);

            PdfPCell celdC62 = new PdfPCell(new Phrase("CREA se reserva el derecho a asistirse de los recursos legales pertinentes "+
                                                       "en caso de que el socio incumpla el presente acuerdo o vulnere los derechos de CREA.", letraTabla));
            celdC62.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC62.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab7.AddCell(celdC62);

            Doc.Add(tab7);

            PdfPTable tab8 = new PdfPTable(2);
            tab8.WidthPercentage = 100;
            tab8.TotalWidth = page.Width - 100;
            //tab1.HorizontalAlignment = 1;
            float[] widthTab8 = new float[] { .01f, .3f };
            tab8.SetWidths(widthTab8);
            tab8.SpacingBefore = 5;
            //---

            //---
            PdfPCell celdCC63 = new PdfPCell(new Phrase("\nDECIMA TERCERA: DECLARACIÓN DEL SOCIO", letraTablaTit));
            celdCC63.HorizontalAlignment = Element.ALIGN_LEFT;
            celdCC63.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celdCC63.Colspan = 2;
            tab8.AddCell(celdCC63);
            //---

            //---
            PdfPCell celdC63 = new PdfPCell(new Phrase("1", letraTabla));
            celdC63.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC63.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab8.AddCell(celdC63);

            PdfPCell celdC64 = new PdfPCell(new Phrase("Declara que ha sido instruido sobre el manejo de los servicios electrónicos que se encuentran a su disposición. ", letraTabla));
            celdC64.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC64.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab8.AddCell(celdC64);
            //---

            //---
            PdfPCell celdC65 = new PdfPCell(new Phrase("2", letraTabla));
            celdC65.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC65.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab8.AddCell(celdC65);

            PdfPCell celdC66 = new PdfPCell(new Phrase("El socio reconoce que entiende todas las seguridades que ofrece CREA al manipular dichos servicios electrónicos. ", letraTabla));
            celdC66.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC66.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab8.AddCell(celdC66);
            //---

            //---
            PdfPCell celdC67 = new PdfPCell(new Phrase("2", letraTabla));
            celdC67.HorizontalAlignment = Element.ALIGN_RIGHT;
            celdC67.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab8.AddCell(celdC67);

            PdfPCell celdC68 = new PdfPCell(new Phrase("El socio (a), acepta irrevocablemente que todas las instrucciones impartidas a través de los medios "+
                                                       "electrónicos y físicos, bajo su identificación y clave proporcionada por CREA, son emitidos por él y de su exclusiva responsabilidad.", letraTabla));
            celdC68.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC68.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab8.AddCell(celdC68);

            Doc.Add(tab8);


            PdfPTable tab9 = new PdfPTable(1);
            tab9.WidthPercentage = 100;
            tab9.TotalWidth = page.Width - 100;
            float[] widthTab9 = new float[] { .3f };
            tab9.SetWidths(widthTab9);
            tab9.SpacingBefore = 5;
            //---

            //---
            PdfPCell celdC69 = new PdfPCell(new Phrase("\nDÉCIMA CUARTA. - LAVADO DE ACTIVOS", letraTablaTit));
            celdC69.HorizontalAlignment = Element.ALIGN_LEFT;
            celdC69.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab9.AddCell(celdC69);

            PdfPCell celdC70 = new PdfPCell(new Phrase("El socio declara que todas las operaciones y trasferencias enviadas y recibidas proviene de origen " +
               "lícito y de ninguna manera serán utilizadas en el cultivo, producción, fabricación, almacenamiento, transporte o tráfico ilícito de " +
               "sustancias estupefacientes psicotrópicas o delitos tipificados en la ley para reprimir el Lavado de Activos o delitos que estuvieran " +
               "tipificados en el Código Orgánico Integral Penal. El socio declara que tiene pleno y claro conocimiento de la normativa vigente que " +
               "regula el sigilo y las responsabilidades civiles y penales que se deriven del Lavado de Activos. ", letraTabla));
            celdC70.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC70.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab9.AddCell(celdC70);
            //---

            //---
            PdfPCell celdC71 = new PdfPCell(new Phrase("\nDÉCIMA QUINTA CONTROVERSIAS", letraTablaTit));
            celdC71.HorizontalAlignment = Element.ALIGN_LEFT;
            celdC71.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab9.AddCell(celdC71);

            PdfPCell celdC72 = new PdfPCell(new Phrase("Las controversias o diferencias derivadas de la ejecución de este convenio, que no puedan ser resueltas " +
              "por mutuo acuerdo, serán sometidas en los cendtros de mediación o arbitraje de la Cámara de Producción del Azuay", letraTabla));
            celdC72.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC72.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab9.AddCell(celdC72);
            //---

            //---
            PdfPCell celdC73 = new PdfPCell(new Phrase("\nDÉCIMA SEXTA.- RATIFICACIÓN", letraTablaTit));
            celdC73.HorizontalAlignment = Element.ALIGN_LEFT;
            celdC73.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab9.AddCell(celdC73);

            PdfPCell celdC74 = new PdfPCell(new Phrase("Las partes aceptan y se ratifican en el contenido de este contrato por convenir a " +
               "sus intereses y suscriben el presente instrumento.", letraTabla));
            celdC74.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdC74.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab9.AddCell(celdC74);
            //---

            //---
            PdfPCell celdCN76 = new PdfPCell(new Phrase("\n\n\nEl socio declara que ha sido informado y conoce claramente las condiciones del producto solicitado, las mismas que de manera  " +
                                                       "libre y voluntaria acepta y autoriza en su totalidad." + "\n\n\n\n\n", letraTabla));
            celdCN76.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            celdCN76.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab9.AddCell(celdCN76);

            Doc.Add(tab9);

            PdfPTable tab10 = new PdfPTable(2);
            tab10.WidthPercentage = 100;
            tab10.TotalWidth = page.Width - 100;
            //tab1.HorizontalAlignment = 1;
            float[] widthTab10 = new float[] { .3f, .3f };
            tab10.SetWidths(widthTab10);
            tab10.SpacingBefore = 5;
            //---

            //---
            PdfPCell celdC75 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["jefe_agencia"].ToString() + "\n" +
                                                       "Jefe de Agencia " + ds.Tables[0].Rows[0]["descripcion_sucursal"].ToString(), letraTabla));
            celdC75.HorizontalAlignment = Element.ALIGN_CENTER;
            celdC75.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab10.AddCell(celdC75);

            PdfPCell celdC76 = new PdfPCell(new Phrase("Sr(a) " + ds.Tables[0].Rows[0]["nombres"].ToString() + "\n" +
                                                       "c.c. " + ds.Tables[0].Rows[0]["identificacion"].ToString(), letraTabla));
            celdC76.HorizontalAlignment = Element.ALIGN_CENTER;
            celdC76.BorderColor = iTextSharp.text.BaseColor.WHITE;
            tab10.AddCell(celdC76);
            //---

            Doc.Add(tab10);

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnDatosSocio_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtCodigoSocio.Text);
        txtCodigoSocio.Text = L[0].ToString();

        DatosSocio();

        CuentasSocio(out sMensajeError, out sEtiqueta);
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

        ListaContratos(out sMensajeError, out sEtiqueta);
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

    protected void btnConsutaParametros_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        btnGuardar.Enabled = true;

        Parametros(txtPlazo.Text.Length == 0 ? "-1" : txtPlazo.Text, txtMonto.Text.Length == 0 ? "-1" : txtMonto.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            btnGuardar.Enabled = false;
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

    protected void grdCuentasSocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdCuentasSocio.Rows.Count; i++)
                    grdCuentasSocio.Rows[i].BackColor = System.Drawing.Color.White;

                int sROWNUM = int.Parse(e.CommandArgument.ToString());

                grdCuentasSocio.Rows[sROWNUM].BackColor = System.Drawing.Color.Yellow;

                lblNumeroCuentaAhorroVista.Text = ((Label)grdCuentasSocio.Rows[sROWNUM].FindControl("lblCuentaGRDSOC")).Text;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CUENTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CUENTA");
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

    protected void grdContratos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdContratos.Rows.Count; i++)
                    grdContratos.Rows[i].BackColor = System.Drawing.Color.White;

                int sROWNUM = int.Parse(e.CommandArgument.ToString());

                grdContratos.Rows[sROWNUM].BackColor = System.Drawing.Color.Yellow;

                lblNumeroAhorroSmart.Text = ((Label)grdContratos.Rows[sROWNUM].FindControl("lblCodigoSecuenciaGRDCON")).Text;
                lblNumeroCuentaAhorroVista.Text = ((Label)grdContratos.Rows[sROWNUM].FindControl("lblCuentaGRDCON")).Text;
                txtPlazo.Text = ((Label)grdContratos.Rows[sROWNUM].FindControl("lblPazoMesesGRDCON")).Text;
                txtMonto.Text = ((Label)grdContratos.Rows[sROWNUM].FindControl("lblMontoGRDCON")).Text;
                lblFechaVencimientoDescrip.Text = Convert.ToDateTime(((Label)grdContratos.Rows[sROWNUM].FindControl("lblFechaVencimientoGRDCON")).Text).ToString("dd") + " de " +
                                           Convert.ToDateTime(((Label)grdContratos.Rows[sROWNUM].FindControl("lblFechaVencimientoGRDCON")).Text).ToString("MMMM") + " de " +
                                           Convert.ToDateTime(((Label)grdContratos.Rows[sROWNUM].FindControl("lblFechaVencimientoGRDCON")).Text).ToString("yyyy");

                btnGuardar.Enabled = false;
                btnImprimir.Enabled = true;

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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CUENTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CUENTA");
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
}