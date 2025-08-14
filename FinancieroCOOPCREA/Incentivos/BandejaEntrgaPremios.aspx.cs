using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosIncentivos;
using CapaDeValidacion;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using System.Net;


public partial class Incentivos_BandejaEntrgaPremios : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BANDEJA_ENTREGA_PREMIOS";
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb2_OkButtonPressed);

        if (!IsPostBack)
        {
            lblNumRegistroGRD.Text = "0";
            rblTipoBusqueda_SelectedIndexChanged(null, null);

            //Se oculta div del boton para actualizar los premios. Para el Jefe de Agencia.
            //Control myControl1 = UpdatePanel1.FindControl("divBtnActualizar");
            //string codRol = ((objUsario)Session["usuarios"]).SCodigoRol;
            //if (codRol == "JEF_AGEN")
            //{
            //    myControl1.Visible = false;
            //}
        }
    }

    private void GuardarDatos(string estado, string sCodigoMovimiento, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsIncentivos((objGeneral)Session["servidor"])).ActualizarBandeja(estado, sCodigoMovimiento, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ACTUALIZAR BANDEJA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ACTUALIZAR BANDEJA";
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

            sEtiqueta = "Exception ACTUALIZAR BANDEJA";
            sMensajeError = "Ha ocurrido un error al momento de actualizar la bandeja" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "  " + sPVError + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    //Realiza la entrega del premio
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        if (lblCodigoMovimiento.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se puede realizar la entrega del premio debido a que no existe el código del Movimiento...");
            return;
        }

        GuardarDatos("D",lblCodigoMovimiento.Text, out sMensajeError, out sEtiqueta);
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
        else
        {
            OKMessageBox2.ShowMessage("Los datos se actalizaron exitosamente...");
            btnBuscar_Click(null, null);
        }
    }

    void omb2_OkButtonPressed(object sender, EventArgs args)
    {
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

            //*****PRODUCCION
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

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

    public void Imprimir()
    {
        DataSet ds = null;
        try
        {
            if (lblCodigoMovimiento.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede realizar la impresión debido a que no existe el código de movimiento.");
                return;
            }

            try
            {
                ds = (new clsIncentivos((objGeneral)Session["servidor"])).DatosImpresionObsequios(lblCodigoMovimiento.Text, out sPVError, out sError);
                if (sError.Length == 0)
                {
                    if (sPVError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS IMPRIMIR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS IMPRIMIR");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS IMPRIMIR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS IMPRIMIR");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS IMPRIMIR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS IMPRIMIR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            //---INICIO PDF
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ComprobateEntrega_" + sIP + "-" + lblCodigoMovimiento.Text + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(30.0f, 30.0f, 60f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            Chunk Titulo = new Chunk("COMPROBANTE DE ENTREGA DE PREMIO", FontFactory.GetFont("Verdana", 14, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);


            Chunk NroRecepcion = new Chunk("Número: " + ds.Tables[0].Rows[0]["codigo_movimiento"].ToString(), FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pRecep3 = new Paragraph();
            pRecep3.Alignment = Element.ALIGN_CENTER;
            pRecep3.Add(NroRecepcion);
            Doc.Add(pRecep3);


            PdfPTable tRecuadro = new PdfPTable(3);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .1f, .3f, .1f };
            tRecuadro.SetWidths(widthstRecuadro);
            tRecuadro.SpacingBefore = 10f;

            try
            {
                Font LetraSubtitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tDetInf = new PdfPTable(2);
                tDetInf.WidthPercentage = 100;
                tDetInf.TotalWidth = page.Width - 90;
                tDetInf.HorizontalAlignment = 0;
                float[] widthstDetInfComp = new float[] { .2f, .3f };
                tDetInf.SetWidths(widthstDetInfComp);


                PdfPCell celd1Det = new PdfPCell(new Phrase("Socio:" + "\n\n", LetraSubtitulo));
                celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celd1Det);

                PdfPCell celd2Det = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["codigo_socio"].ToString() + " " + ds.Tables[0].Rows[0]["nombres_socio"].ToString(), LetraContenido));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInf.AddCell(celd2Det);

                //-----------------

                PdfPCell celd3Det = new PdfPCell(new Phrase("Premio:", LetraSubtitulo));
                celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celd3Det);

                PdfPCell celd4Det = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion_obsequio"].ToString() + "\n\n", LetraContenido));
                celd4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInf.AddCell(celd4Det);

                //-----------------

                PdfPCell celd5Det = new PdfPCell(new Phrase("Usuario Entrega:", LetraSubtitulo));
                celd5Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celd5Det);

                PdfPCell celd6Det = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_usuario_entrega"].ToString() + "\n\n", LetraContenido));
                celd6Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInf.AddCell(celd6Det);

                //-----------------

                PdfPCell celd7Det = new PdfPCell(new Phrase("Sucursal Entrega:", LetraSubtitulo));
                celd7Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celd7Det);

                PdfPCell celd8Det = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["nombre_suc_entrega"].ToString() + "\n\n", LetraContenido));
                celd8Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInf.AddCell(celd8Det);

                //-----------------

                PdfPCell celd9Det = new PdfPCell(new Phrase("Fecha Entrega:" , LetraSubtitulo));
                celd9Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celd9Det);

                PdfPCell celd10Det = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_entrega"].ToString() + "\n\n", LetraContenido));
                celd10Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInf.AddCell(celd10Det);


                PdfPCell celda = new PdfPCell(new Phrase(""));
                celda.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                tRecuadro.AddCell(celda);

                PdfPCell celda1 = new PdfPCell((tDetInf));
                celda1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda1.HorizontalAlignment = Element.ALIGN_CENTER;
                celda1.BorderWidth = 1f;
                tRecuadro.AddCell(celda1);

                PdfPCell celda2 = new PdfPCell(new Phrase(""));
                celda2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celda2.HorizontalAlignment = Element.ALIGN_CENTER;
                celda2.BorderWidth = 1f;
                tRecuadro.AddCell(celda2);

                Doc.Add(tRecuadro);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //---FIRMAS---
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tFirmas = new PdfPTable(2);
                tFirmas.WidthPercentage = 100;
                tFirmas.TotalWidth = page.Width - 120;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirmasComp = new float[] { .2f, .2f };
                tFirmas.SetWidths(widthstFirmasComp);
                tFirmas.SpacingBefore = 10f;

                PdfPCell celd1Fir1 = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n"
                                                                       + "ENTREGA" + "\n"
                                                                       + ds.Tables[0].Rows[0]["nombre_usuario_entrega"].ToString(), LetraFirmas));
                celd1Fir1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Fir1.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celd1Fir1);

                PdfPCell celd1Fir2 = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n"
                                                                       + "RECIBE" + "\n"
                                                                       + ds.Tables[0].Rows[0]["nombres_socio"].ToString(), LetraFirmas));
                celd1Fir2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Fir2.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celd1Fir2);

                Doc.Add(tFirmas);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR FIRMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoSocio.Text = null;
        lblNombreSocio.Text = null;
        txtCodigoSocio.Enabled = false;
        pnlFechas.Enabled = false;
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "S")
            txtCodigoSocio.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "F")
            pnlFechas.Enabled = true;
    }

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        string sEtiqueta = "";
        string sMensajeError = "";

        try
        {
            string codRol = ((objUsario)Session["usuarios"]).SCodigoRol;
            string codUser = ((objUsario)Session["usuarios"]).SCodigoUser;
            string codSuc = ((objUsario)Session["usuarios"]).SCodSuc;
            DataTable dt = new DataTable();
            dt.Columns.Add("ESTADO", typeof(string));
            dt.Columns.Add ("CODIGO_MOVIMIENTO", typeof(string));
            dt.Columns.Add("CODIGO_SOCIO", typeof(string));
            dt.Columns.Add("CODIGO_INCENTIVO", typeof(string));
            dt.Columns.Add("NUMERO_COMPROB", typeof(string));
            dt.Columns.Add("TOTAL_TRANSACCION", typeof(string));
            dt.Columns.Add("OBSERVACIONES", typeof(string));
            dt.Columns.Add("CODIGO_OBSEQUIO", typeof(string));
            dt.Columns.Add("USUARIO_ENTREGA", typeof(string));
            dt.Columns.Add("CODIGO_SUC_RETIRA", typeof(string));
            dt.Columns.Add("CODIGO_SUC_ENTREGA", typeof(string));
            dt.Columns.Add("PROD_CODIGO", typeof(string));
            dt.Columns.Add("DETALLE_PREMIO", typeof(string));
            dt.Columns.Add("CANTIDAD", typeof(string));
            dt.Columns.Add("GESTION_PROVEEDOR", typeof(string));
            dt.Columns.Add("ENVIO_AGENCIA", typeof(string));
            dt.Columns.Add("CODIGO_SUCURSAL", typeof(string));
            dt.Columns.Add("CODIGO_USUARIO", typeof(string));
            dt.Columns.Add("RECIBE_AGENCIA", typeof(string));

            CheckBox cbxProveedor;
            CheckBox cbxEnvioAgencia;
            CheckBox cbxRecibeAgencia;

            int contCbxGP = 0;
            int contCbxEA = 0;
            int contCbxRA = 0;

            DataTable dtBandejaTemp = (DataTable)Session["BandejaTemp"];
            for (int i = 0; i < grdObsequio.Rows.Count; i++)
            {
                int contRowsBandeja = 0;
                foreach(DataRow row in dtBandejaTemp.Rows)
                {
                    if (i == contRowsBandeja)
                    {
                        if (int.Parse(row["GESTION_PROVEEDOR"].ToString()) == 0)
                        {
                            cbxProveedor = (CheckBox)grdObsequio.Rows[i].FindControl("cbxGestionarProveedorGRDOBS");
                            if (cbxProveedor.Checked == true)
                            {
                                DataRow rowDT = dt.NewRow();
                                rowDT["ESTADO"] = "G";
                                rowDT["CODIGO_MOVIMIENTO"] = row["CODIGO_MOVIMIENTO"].ToString();
                                rowDT["CODIGO_SOCIO"] = row["CODIGO_SOCIO"].ToString();
                                rowDT["CODIGO_INCENTIVO"] = row["CODIGO_INCENTIVO"].ToString();
                                rowDT["NUMERO_COMPROB"] = row["NUMERO_COMPROB"].ToString();
                                rowDT["TOTAL_TRANSACCION"] = row["TOTAL_TRANSACCION"].ToString();
                                rowDT["OBSERVACIONES"] = row["OBSERVACIONES"].ToString();
                                rowDT["CODIGO_OBSEQUIO"] = row["CODIGO_OBSEQUIO"].ToString();
                                rowDT["USUARIO_ENTREGA"] = row["USUARIO_ENTREGA"].ToString();
                                rowDT["CODIGO_SUC_RETIRA"] = row["CODIGO_SUC_RETIRA"].ToString();
                                rowDT["CODIGO_SUC_ENTREGA"] = row["CODIGO_SUC_ENTREGA"].ToString();
                                rowDT["PROD_CODIGO"] = row["PROD_CODIGO"].ToString();
                                rowDT["DETALLE_PREMIO"] = row["DETALLE_PREMIO"].ToString();
                                rowDT["CANTIDAD"] = row["CANTIDAD"].ToString();
                                rowDT["GESTION_PROVEEDOR"] = "1";
                                rowDT["ENVIO_AGENCIA"] = row["ENVIO_AGENCIA"].ToString();
                                rowDT["CODIGO_SUCURSAL"] = codSuc;
                                rowDT["CODIGO_USUARIO"] = codUser;
                                rowDT["RECIBE_AGENCIA"] = row["RECIBE_AGENCIA"].ToString();
                                dt.Rows.Add(rowDT);
                                contCbxGP++;
                            }
                        }

                        if (int.Parse(row["ENVIO_AGENCIA"].ToString()) == 0)
                        {
                            cbxEnvioAgencia = (CheckBox)grdObsequio.Rows[i].FindControl("cbxEnviarAgenciaGRDOBS");
                            if (cbxEnvioAgencia.Checked == true)
                            {
                                DataRow rowDT = dt.NewRow();
                                rowDT["ESTADO"] = "E";
                                rowDT["CODIGO_MOVIMIENTO"] = row["CODIGO_MOVIMIENTO"].ToString();
                                rowDT["CODIGO_SOCIO"] = row["CODIGO_SOCIO"].ToString();
                                rowDT["CODIGO_INCENTIVO"] = row["CODIGO_INCENTIVO"].ToString();
                                rowDT["NUMERO_COMPROB"] = row["NUMERO_COMPROB"].ToString();
                                rowDT["TOTAL_TRANSACCION"] = row["TOTAL_TRANSACCION"].ToString();
                                rowDT["OBSERVACIONES"] = row["OBSERVACIONES"].ToString();
                                rowDT["CODIGO_OBSEQUIO"] = row["CODIGO_OBSEQUIO"].ToString();
                                rowDT["USUARIO_ENTREGA"] = row["USUARIO_ENTREGA"].ToString();
                                rowDT["CODIGO_SUC_RETIRA"] = row["CODIGO_SUC_RETIRA"].ToString();
                                rowDT["CODIGO_SUC_ENTREGA"] = row["CODIGO_SUC_ENTREGA"].ToString();
                                rowDT["PROD_CODIGO"] = row["PROD_CODIGO"].ToString();
                                rowDT["DETALLE_PREMIO"] = row["DETALLE_PREMIO"].ToString();
                                rowDT["CANTIDAD"] = row["CANTIDAD"].ToString();
                                rowDT["GESTION_PROVEEDOR"] = row["GESTION_PROVEEDOR"].ToString();
                                rowDT["ENVIO_AGENCIA"] = "1";
                                rowDT["CODIGO_SUCURSAL"] = codSuc;
                                rowDT["CODIGO_USUARIO"] = codUser;
                                rowDT["RECIBE_AGENCIA"] = row["RECIBE_AGENCIA"].ToString();
                                dt.Rows.Add(rowDT);
                                contCbxEA++;
                            }
                        }

                        if (int.Parse(row["RECIBE_AGENCIA"].ToString()) == 0)
                        {
                            cbxRecibeAgencia = (CheckBox)grdObsequio.Rows[i].FindControl("cbxRecibeAgenciaGRDOBS");
                            if (cbxRecibeAgencia.Checked == true)
                            {
                                DataRow rowDT = dt.NewRow();
                                rowDT["ESTADO"] = "R";
                                rowDT["CODIGO_MOVIMIENTO"] = row["CODIGO_MOVIMIENTO"].ToString();
                                rowDT["CODIGO_SOCIO"] = row["CODIGO_SOCIO"].ToString();
                                rowDT["CODIGO_INCENTIVO"] = row["CODIGO_INCENTIVO"].ToString();
                                rowDT["NUMERO_COMPROB"] = row["NUMERO_COMPROB"].ToString();
                                rowDT["TOTAL_TRANSACCION"] = row["TOTAL_TRANSACCION"].ToString();
                                rowDT["OBSERVACIONES"] = row["OBSERVACIONES"].ToString();
                                rowDT["CODIGO_OBSEQUIO"] = row["CODIGO_OBSEQUIO"].ToString();
                                rowDT["USUARIO_ENTREGA"] = row["USUARIO_ENTREGA"].ToString();
                                rowDT["CODIGO_SUC_RETIRA"] = row["CODIGO_SUC_RETIRA"].ToString();
                                rowDT["CODIGO_SUC_ENTREGA"] = row["CODIGO_SUC_ENTREGA"].ToString();
                                rowDT["PROD_CODIGO"] = row["PROD_CODIGO"].ToString();
                                rowDT["DETALLE_PREMIO"] = row["DETALLE_PREMIO"].ToString();
                                rowDT["CANTIDAD"] = row["CANTIDAD"].ToString();
                                rowDT["GESTION_PROVEEDOR"] = row["GESTION_PROVEEDOR"].ToString();
                                rowDT["ENVIO_AGENCIA"] = row["ENVIO_AGENCIA"].ToString();
                                rowDT["CODIGO_SUCURSAL"] = codSuc;
                                rowDT["CODIGO_USUARIO"] = codUser;
                                rowDT["RECIBE_AGENCIA"] = "1";
                                dt.Rows.Add(rowDT);
                                contCbxRA++;
                            }                           
                        }
                    }
                    contRowsBandeja++;
                }                         
            }

            if (codRol == "JEF_AGEN" || codRol == "SUP_VENT" || codRol == "JEF_AGENT")
            {
                //Valida que tenga seleccionado un registro para actualizar (Recibe Agencia).
                if (contCbxRA == 0) 
                {
                    OKMessageBox1.ShowMessage("Debe seleccionar al menos un registro para continuar.", "ACTUALIZAR BANDEJA CONTROL");
                    return;
                }
            } 
            else if(codRol == "ASIS_COM" || codRol == "COOR_COM")
            {
                //Valida que tenga seleccionado un registro para actualizar (Gestion Proveedor y Envio Agencia).
                if (contCbxGP == 0 && contCbxEA == 0)
                {
                    OKMessageBox1.ShowMessage("Debe seleccionar al menos un registro para continuar.", "ACTUALIZAR BANDEJA CONTROL");
                    return;
                }
            } 
            else
            {
                OKMessageBox1.ShowMessage("Oops....No puedes actualizar la bandeja de entrega de premios. Comunicarse con sistemas.!", "ACTUALIZAR BANDEJA CONTROL");
                return;
            }

            if ((new clsIncentivos((objGeneral)Session["servidor"])).ActualizarBandejaControl(dt, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : ACTUALIZAR BANDEJA CONTROL";
                    sMensajeError = sPVError;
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
                else
                {
                    OKMessageBox1.ShowMessage("La Bandeja ha sido actualizada correctamente.!", "ACTUALIZAR BANDEJA CONTROL");
                    btnBuscar_Click(null, null);
                }
            }
            else
            {
                sEtiqueta = "ERROR : ACTUALIZAR BANDEJA CONTROL";
                sMensajeError = sError;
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception ACTUALIZAR BANDEJA CONTROL";
            sMensajeError = "Ha ocurrido un error al momento de actualizar el control de la bandeja" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "  " + sPVError + "<br>" +
                            "Número Línea: " + linea;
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError = "";
        string roleUser = ((objUsario)Session["usuarios"]).SCodigoRol;
        try
        {
            if (rblTipoBusqueda.SelectedValue == "S")
            {
                if (txtCodigoSocio.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el código del socio...");
                    return;
                }
            }

            if (rblTipoBusqueda.SelectedValue == "F")
            {
                string sValidaFechas = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
                    return;
                }
            }

            DataSet ds = (new clsIncentivos((objGeneral)Session["servidor"])).ListaObsequiosEntrega(roleUser, txtCodigoSocio.Text, ((objUsario)Session["usuarios"]).SCodSuc, TxtFechaInicial.Text, txtFechaFinal.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdObsequio.DataSource = ds.Tables[0];
                    grdObsequio.DataBind();
                    lblNumRegistroGRD.Text = "0";

                    #region Agrego los datos consultados en un DataTable temporal
                    DataTable dtemp = new DataTable();
                    dtemp = ds.Tables[0];
                    Session.Add("BandejaTemp", dtemp);
                    #endregion

                    for (int j = 0; j < ds.Tables[0].Rows.Count; j++)
                    {
                        string valueGestion = ds.Tables[0].Rows[j]["GESTION_PROVEEDOR"].ToString();
                        string valueEnvio = ds.Tables[0].Rows[j]["ENVIO_AGENCIA"].ToString();
                        string valueRecibido = ds.Tables[0].Rows[j]["RECIBE_AGENCIA"].ToString();
                        for (int i = 0; i < grdObsequio.Rows.Count; i++)
                        {
                            
                            if (j == i)
                            {
                                CheckBox chkProveedor = (CheckBox)grdObsequio.Rows[i].FindControl("cbxGestionarProveedorGRDOBS");
                                CheckBox chkAgencia = (CheckBox)grdObsequio.Rows[i].FindControl("cbxEnviarAgenciaGRDOBS");
                                CheckBox chkRecAgencia = (CheckBox)grdObsequio.Rows[i].FindControl("cbxRecibeAgenciaGRDOBS");
                                LinkButton lnkbtnDownloadPhoto = (LinkButton)grdObsequio.Rows[i].FindControl("lnkDownload");
                                LinkButton lnkEntregar = (LinkButton)grdObsequio.Rows[i].FindControl("lnkEntregar");

                                //Gestion Proveedor
                                if (int.Parse(valueGestion) == 1)
                                {
                                    chkProveedor.Checked = true;
                                    chkProveedor.Enabled = false;
                                    chkProveedor.BackColor = System.Drawing.ColorTranslator.FromHtml("#336699");

                                } else
                                {
                                    chkAgencia.Enabled = false;
                                }

                                //Envio Agencia
                                if (int.Parse(valueEnvio) == 1)
                                {
                                    chkAgencia.Checked = true;
                                    chkAgencia.Enabled = false;
                                    chkAgencia.BackColor = System.Drawing.ColorTranslator.FromHtml("#336699");
                                }

                                //Recibe Agencia
                                if (int.Parse(valueRecibido) == 1)
                                {
                                    chkRecAgencia.Checked = true;
                                    chkRecAgencia.Enabled = false;
                                    chkRecAgencia.BackColor = System.Drawing.ColorTranslator.FromHtml("#336699");
                                }

                                //Deshabilita link Entregar si aun no esta Chequeado Recibe Agencia (Jefe de Agencia)
                                if (int.Parse(ds.Tables[0].Rows[j]["RECIBE_AGENCIA"].ToString()) == 0)
                                {
                                    lnkEntregar.Enabled = false;
                                    lnkEntregar.ForeColor = System.Drawing.Color.Gray;
                                }
                                else
                                {
                                    lnkEntregar.Enabled = true;
                                }

                                //Para mostrar el enlace de descarga de la foto
                                if (ds.Tables[0].Rows[j]["ESTADO"].ToString() == "D" && ds.Tables[0].Rows[j]["OBSERVACIONES_SOCIO"].ToString() != "" && ds.Tables[0].Rows[j]["CODIGO_CALIFICACION"].ToString() !="")
                                {
                                    lnkbtnDownloadPhoto.Visible = true;
                                } else
                                {
                                    lnkbtnDownloadPhoto.Visible = false;
                                }

                                //Se deshabilita check Recibe Agencia para Marketing
                                if (roleUser == "ASIS_COM" || roleUser == "COOR_COM")
                                {
                                    chkRecAgencia.Enabled = false;
                                }
                                else if(roleUser == "SUP_VENT")
                                {
                                    chkRecAgencia.Enabled = true;
                                    if (int.Parse(valueRecibido) == 1)
                                    {
                                        chkRecAgencia.Enabled = false;
                                    }
                                }
                                else
                                {
                                    if(roleUser != "JEF_AGEN")
                                    {
                                        chkProveedor.Enabled = false;
                                        chkAgencia.Enabled = false;
                                        chkRecAgencia.Enabled = false;

                                    }
                                }
                            }
                        }
                    }
                    //Oculto columnas al Jefe de Agencia y Supervisor de Ventanilla
                    if (roleUser == "JEF_AGEN" || roleUser == "SUP_VENT")
                    {
                        this.grdObsequio.Columns[11].Visible = false; //Gestionar Proveedor
                        this.grdObsequio.Columns[12].Visible = false; //Enviar Agencia
                        this.grdObsequio.Columns[13].Visible = true;  //Check Recibe Agencia
                        this.grdObsequio.Columns[14].Visible = false; //Foto
                    }
                    //Oculto columnas al Personal de Marketing
                    else if (roleUser == "ASIS_COM" || roleUser == "COOR_COM")
                    {
                        this.grdObsequio.Columns[13].Visible = true; //Check Recibe Agencia
                        this.grdObsequio.Columns[15].Visible = false; //Link Entregar
                    }
                    //Para los demas roles que tengan acceso a la BANDEJA DE PREMIOS se oculta los campos del flujo
                    else
                    {
                        this.grdObsequio.Columns[11].Visible = true; //Gestionar Proveedor
                        this.grdObsequio.Columns[12].Visible = true; //Enviar Agencia
                        this.grdObsequio.Columns[13].Visible = true; //Check Recibe Agencia
                        this.grdObsequio.Columns[14].Visible = true; //Foto
                        this.grdObsequio.Columns[15].Visible = false; //Link Entregar
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR OBSEQUIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR OBSEQUIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR OBSEQUIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR OBSEQUIOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR OBSEQUIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR OBSEQUIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnEntregarPremio_Click(object sender, EventArgs e)
    {

        try
        {
            String codMovimiento = (sender as LinkButton).CommandArgument;

            lblCodigoMovimiento.Text = codMovimiento;

            SINOMessageBox1.ShowMessage("¿Esta seguro de realizar la entrega del premio?");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OBSEQUIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OBSEQUIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btbBuscaDatosSocio_Click(object sender, EventArgs e)
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            DataSet ds = ((new clsIncentivos(objGen)).CargarDatosSocio(txtCodigoSocio.Text, out sError, out sPVError));
            if (sError.Length == 0)
            {
                lblNombreSocio.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DATOS");
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exceprion : CARGAR DATOS");
            return;
        }
    }

    protected void ImgBtnImprimirPDF_Click(object sender, ImageClickEventArgs e)
    {
        Imprimir();
    }

    protected void ViewDataPremioEntregado(object sender, EventArgs e)
    {
        string sEtiqueta = "";
        string sMensajeError = "";
        DataSet ds = null;

        txtComentario.Text = "";
        txtCalificacion.Text = "";
        lblNombreSocioEntrega.Text = "";

        try
        {
            
            string codigoMovimiento = (sender as LinkButton).CommandArgument;
            ds = (new clsIncentivos((objGeneral)Session["servidor"])).ListaFotoPremio(codigoMovimiento, out sPVError, out sError);

            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE BD : RECUPERAR FOTO";
                    sMensajeError = sPVError;
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                }
                else
                {
                    string stringBase64 = ds.Tables[0].Rows[0]["FOTO"].ToString();
                    string convert = stringBase64.Replace("data:image/*;base64,", String.Empty);
                    //ImgFoto.ImageUrl = stringBase64;
                    ImgFoto.ImageUrl = "data:image/png;base64," + convert;

                    lblTitleEntregado.ForeColor = System.Drawing.ColorTranslator.FromHtml("#000066");
  
                    lblNombreSocioEntrega.Text = ds.Tables[0].Rows[0]["SOCIO"].ToString();
                    txtComentario.Text = ds.Tables[0].Rows[0]["OBSERVACIONES_SOCIO"].ToString();
                    txtCalificacion.Text = ds.Tables[0].Rows[0]["CALIFICACION"].ToString();
                    txtComentario.ReadOnly = true;
                    txtCalificacion.ReadOnly = true;
                    ModalPopupExtenderPhoto.Show();
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR FOTO";
                sMensajeError = sError;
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception : RECUPERAR FOTO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la Imagen..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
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

    public static System.Drawing.Image ConvertBase64ToImage (string base64)
    {
        byte[] bytes = Convert.FromBase64String(base64);
        System.Drawing.Image image;
        using (MemoryStream ms = new MemoryStream(bytes))
        {
            image = System.Drawing.Image.FromStream(ms);
        }
        return image;
    }

}