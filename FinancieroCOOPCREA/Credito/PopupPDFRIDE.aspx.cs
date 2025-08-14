using CapaDatosObjetos;
using CapaDeDatosCompras;
using CapaDeDatosCredito;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDeValidacion;

public partial class Compras_PopupPDFRIDE : System.Web.UI.Page
{
    string sPV_Error, sError, sNumeroActa, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupPDFRIDE";
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                lblNumeroActa.Text = Request.QueryString["sNumeroActa"].ToString();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("No existe el número de acta por favor verifique la información");
                return;
            }

            CargarRide();
        }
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

        public string sNumActaPDF;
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
           //*************************FIN DATOS CABECERA*********************************************

            r2d2 rRuta = new r2d2();
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            
            //String text = "Pagina " + pageN + " de ";
            String text = "No. ACTA: " + sNumActaPDF + "\n\n\n Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            //cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.SetTextMatrix(pageSize.GetLeft(650), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetLeft(660) + len, pageSize.GetBottom(30));

            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            //---Cuando se coloca toda la cabecera
            head.TotalWidth = page.Width;
            //--cuando se quiere colocar la imagen a la izquierda centro o derecha
            //head.TotalWidth = page.Width / 8;

            //*****PRODUCCION
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\LogoCreaPagare.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            // write (write) table to PDF document;
            // WriteSelectedRows() requires you to specify absolute position!
            //----toda la cabecera--
            head.WriteSelectedRows(0, -1, 0, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //--Centro
            //head.WriteSelectedRows(0, -1, page.Width - 330, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
            //---Derecha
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

    private void CargarRide()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            string sPv_Error = "";

            if (lblNumeroActa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede imprimir el documento debido a que no exite el número de acta.");
                return;
            }

            DataSet ds = null;

            try
            {
                ds = (new clsControlPagares((objGeneral)Session["servidor"])).DatosImpresion(lblNumeroActa.Text, out sPv_Error, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        List<string> L = r.sith2(ds.Tables[0].Rows[0]["numero_acta"].ToString());
                        sNumeroActa = L[0].ToString();
                    }

                    if (sPv_Error.Length != 0)
                    {
                      
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS IMPRIMIR", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            string fic = r.pathTemp + @"temp\ActaPagare_" + sIP + "-" + lblNumeroActa.Text + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4.Rotate());
            Doc.AddAuthor("Juan Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(10.0f, 10.0f, 110f, 40f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 
            PDFFooter pdf = new PDFFooter();
            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            pdf.sNumActaPDF = lblNumeroActa.Text;
            
            writer.PageEvent = pdf;
            

            Doc.Open();

            #region PDF CABECERA
            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                //**************DATOS CABECERA************************
                PdfPTable DatCab = new PdfPTable(4);
                DatCab.WidthPercentage = 100;
                DatCab.TotalWidth = page.Width - 90;
                DatCab.LockedWidth = true;
                DatCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .5f, .1f, .2f };
                DatCab.SetWidths(widthstDatCred);
                DatCab.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("FECHA: ", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_LEFT;
                celd01.Padding = 0.07f;
                DatCab.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_registro"].ToString()).ToString("dd/MM/yyyy"), LetDetalle));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_LEFT;
                celd02.Padding = 0.07f;
                DatCab.AddCell(celd02);

                PdfPCell celd03 = new PdfPCell(new Phrase("ENTREGA: ", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd03.HorizontalAlignment = Element.ALIGN_LEFT;
                celd03.Padding = 0.07f;
                DatCab.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["entregado"].ToString(), LetDetalle));
                celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd04.HorizontalAlignment = Element.ALIGN_LEFT;
                celd04.Padding = 0.07f;
                DatCab.AddCell(celd04);
                //-----

                //-----
                PdfPCell celd05 = new PdfPCell(new Phrase("AGENCIA: ", LetTitulos));
                celd05.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd05.HorizontalAlignment = Element.ALIGN_LEFT;
                celd05.Padding = 0.07f;
                DatCab.AddCell(celd05);

                if ((ds.Tables[1].Rows[0]["INSTITUCION_ENDOSO"].ToString().Length > 0) &&  (ds.Tables[1].Rows[0]["CODIGO_ESTADO"].ToString() !="1"))
                {
                    PdfPCell celd06 = new PdfPCell(new Phrase(ds.Tables[1].Rows[0]["INSTITUCION_ENDOSO"].ToString().Replace("?", "ú"), LetDetalle));
                    celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd06.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd06.Padding = 0.07f;
                    DatCab.AddCell(celd06);
                }
                else
                {
                    PdfPCell celd06 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["descripcion"].ToString().Replace("?", "ú"), LetDetalle));
                    celd06.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd06.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd06.Padding = 0.07f;
                    DatCab.AddCell(celd06);
                }

                PdfPCell celd07 = new PdfPCell(new Phrase("SALIDA: ", LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd07.HorizontalAlignment = Element.ALIGN_LEFT;
                celd07.Padding = 0.07f;
                DatCab.AddCell(celd07);


                PdfPCell celd08 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["salida"].ToString(), LetDetalle));
                celd08.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd08.HorizontalAlignment = Element.ALIGN_LEFT;
                celd08.Padding = 0.07f;
                DatCab.AddCell(celd08);

                //-----

                //-----
                PdfPCell celd09 = new PdfPCell(new Phrase("RESPONSABLE: ", LetTitulos));
                celd09.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd09.HorizontalAlignment = Element.ALIGN_LEFT;
                celd09.Padding = 0.07f;
                DatCab.AddCell(celd09);

                PdfPCell celd010 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["responsable"].ToString(), LetDetalle));
                celd010.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd010.HorizontalAlignment = Element.ALIGN_LEFT;
                celd010.Padding = 0.07f;
                celd010.Colspan = 3;
                DatCab.AddCell(celd010);

                //PdfPCell celd011 = new PdfPCell(new Phrase("No. ACTA: ", LetTitulos));
                //celd011.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd011.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd011.Padding = 0.07f;
                //DatCab.AddCell(celd011);

                //PdfPCell celd012 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["numero_acta"].ToString(), LetDetalle));
                //celd012.BorderColor = iTextSharp.text.BaseColor.WHITE;
                //celd012.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd012.Padding = 0.07f;
                //DatCab.AddCell(celd012);
                //-----

                //-----
                PdfPCell celd013 = new PdfPCell(new Phrase("CARGO: ", LetTitulos));
                celd013.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd013.HorizontalAlignment = Element.ALIGN_LEFT;
                celd013.Padding = 0.07f;
                DatCab.AddCell(celd013);

                PdfPCell celd014 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["cargo"].ToString(), LetDetalle));
                celd014.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd014.HorizontalAlignment = Element.ALIGN_LEFT;
                celd014.Padding = 0.07f;
                DatCab.AddCell(celd014);

                PdfPCell celd015 = new PdfPCell(new Phrase("", LetTitulos));
                celd015.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd015.HorizontalAlignment = Element.ALIGN_LEFT;
                celd015.Padding = 0.07f;
                DatCab.AddCell(celd015);

                PdfPCell celd016 = new PdfPCell(new Phrase("", LetDetalle));
                celd016.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd016.HorizontalAlignment = Element.ALIGN_LEFT;
                celd016.Padding = 0.07f;
                DatCab.AddCell(celd016);

                Doc.Add(DatCab);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la cabecera..." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : IMPRIMIR CABECERA");
                return;
            }
            #endregion

            #region PDF ENCABEZADO DETALLE
            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetTitulos_nombre = FontFactory.GetFont(FontFactory.TIMES, 6, Font.BOLD);
                Font LetTitulos_vertical = FontFactory.GetFont(FontFactory.TIMES, 6, Font.BOLD);
                Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                //**************DATOS CABECERA************************

                PdfPTable DatDetEn0 = new PdfPTable(12);
                DatDetEn0.WidthPercentage = 100;
                DatDetEn0.TotalWidth = page.Width - 90;
                //DatDetEn0.LockedWidth = true;
                DatDetEn0.HorizontalAlignment = 0;
                float[] widthstDatCred0 = new float[] { .05f, .1f, .4f, .12f, .2f, .12f, .07f, .07f, .07f, .07f, .3f, .3f };
                DatDetEn0.SetWidths(widthstDatCred0);
                DatDetEn0.SpacingBefore = 5f;

                PdfPTable DatDetEn = new PdfPTable(12);
                DatDetEn.WidthPercentage = 100;
                DatDetEn.TotalWidth = page.Width - 90;
                //DatDetEn.LockedWidth = true;
                DatDetEn.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .05f, .1f, .4f, .12f, .2f, .12f, .07f, .07f, .07f, .07f, .3f, .3f };
                DatDetEn.SetWidths(widthstDatCred);
                //DatDetEn.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("\n\n\n\nNo", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd01.HorizontalAlignment = Element.ALIGN_CENTER;
                celd01.Rowspan = 2;
                celd01.FixedHeight = 10f;
                DatDetEn0.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase("\n\n\n\nNo. DE CRÉDITO", LetTitulos));
                celd02.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd02.HorizontalAlignment = Element.ALIGN_CENTER;
                celd02.Rowspan = 2;
                DatDetEn0.AddCell(celd02);

                PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\n\nNOMBRES", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                celd03.VerticalAlignment = Element.ALIGN_CENTER;
                celd03.Rowspan = 2;
                DatDetEn0.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase("\n\n\n\nFECHA DEL CRÉDITO", LetTitulos));
                celd04.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd04.HorizontalAlignment = Element.ALIGN_CENTER;
                celd04.VerticalAlignment = Element.ALIGN_CENTER;
                celd04.Rowspan = 2;
                DatDetEn0.AddCell(celd04);

                PdfPCell celd05 = new PdfPCell(new Phrase("\n\n\n\nVALOR DEL CRÉDITO", LetTitulos));
                celd05.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd05.HorizontalAlignment = Element.ALIGN_CENTER;
                celd05.VerticalAlignment = Element.ALIGN_CENTER;
                celd05.Rowspan = 2;
                DatDetEn0.AddCell(celd05);

                PdfPCell celd06 = new PdfPCell(new Phrase("\n\n\n\nEDAD DEL SOCIO\n( AÑOS )", LetTitulos));
                celd06.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd06.HorizontalAlignment = Element.ALIGN_CENTER;
                celd06.VerticalAlignment = Element.ALIGN_CENTER;
                celd06.Rowspan = 2;
                DatDetEn0.AddCell(celd06);

                PdfPCell celd06a = new PdfPCell(new Phrase("DOCUMENTOS", LetTitulos));
                celd06a.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd06a.HorizontalAlignment = Element.ALIGN_CENTER;
                celd06a.VerticalAlignment = Element.ALIGN_CENTER;
                celd06a.Colspan = 4;
                DatDetEn0.AddCell(celd06a);

                PdfPCell celd07 = new PdfPCell(new Phrase("\n\n\n\nDETALLE DEL BIEN\n"
                + "( NOMBRE DEL DUEÑO DEL BIEN )", LetTitulos));
                celd07.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd07.HorizontalAlignment = Element.ALIGN_CENTER;
                celd07.VerticalAlignment = Element.ALIGN_CENTER;
                celd07.Rowspan = 2;
                DatDetEn0.AddCell(celd07);

                PdfPCell celd08 = new PdfPCell(new Phrase("\n\n\n\nOBSERVACIÓN", LetTitulos));
                celd08.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd08.HorizontalAlignment = Element.ALIGN_CENTER;
                celd08.VerticalAlignment = Element.ALIGN_CENTER;
                celd08.Rowspan = 2;
                //celd08.Padding = 2;
                //celd08.FixedHeight = 50f;
                DatDetEn0.AddCell(celd08);

                PdfPCell celd09 = new PdfPCell(new Phrase("PAGARE", LetTitulos_vertical));
                celd09.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd09.HorizontalAlignment = Element.ALIGN_CENTER;
                celd09.VerticalAlignment = Element.ALIGN_CENTER;
                celd09.Rotation = 90;
                //celd09.Rowspan  = 9f;
                //celd09.FixedHeight = 67f;
                celd09.Padding = 12f;

                DatDetEn0.AddCell(celd09);

                PdfPCell celd010 = new PdfPCell(new Phrase("TABLA DE \n AMORTIZACIÓN", LetTitulos_vertical));
                celd010.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd010.HorizontalAlignment = Element.ALIGN_CENTER;
                celd010.Rotation = 90;
                //celd010.Rowspan  = 9f;
                celd010.Padding = 7f;
                celd010.FixedHeight = 67f;
                DatDetEn0.AddCell(celd010);

                PdfPCell celd011 = new PdfPCell(new Phrase("HIPOTECA", LetTitulos_vertical));
                celd011.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd011.HorizontalAlignment = Element.ALIGN_CENTER;
                celd011.Rotation = 90;
                //celd011.Rowspan  = 9f;
                celd011.Padding = 12f;
                celd011.FixedHeight = 67f;
                //celd011.MinimumHeight = 05f;
                DatDetEn0.AddCell(celd011);

                PdfPCell celd012 = new PdfPCell(new Phrase("FORM \n ASEGURABILIDAD", LetTitulos_vertical));
                celd012.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                celd012.HorizontalAlignment = Element.ALIGN_CENTER;
                celd012.VerticalAlignment = Element.ALIGN_CENTER;
                //celd012.UseBorderPadding = true;
                celd012.Rotation = 90;
                //celd012.Rowspan  = 9f;
                celd012.Padding = 7f;                
                //celd012.FixedHeight = 67f;
                DatDetEn0.AddCell(celd012);

                Doc.Add(DatDetEn0);

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    //---------------
                    PdfPCell celd013 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["num_registro"].ToString(), LetDetalle));
                    celd013.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd013.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd013);

                    PdfPCell celd014 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["numero_credito"].ToString(), LetDetalle));
                    celd014.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd014.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd014);

                    PdfPCell celd015 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["nombres_socio"].ToString(), LetTitulos_nombre));
                    celd015.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd015.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd015);

                    PdfPCell celd016 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[1].Rows[i]["fecha_credito"].ToString()).ToString("dd/MM/yyyy"), LetDetalle));
                    celd016.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd016.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd016);

                    PdfPCell celd017 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["cant_soli"].ToString(), LetDetalle));
                    celd017.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd017.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd017);

                    PdfPCell celd018 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["edad_socio"].ToString(), LetDetalle));
                    celd018.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd018.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd018);

                    PdfPCell celd019 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["pagare"].ToString(), LetDetalle));
                    celd019.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd019.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd019);

                    PdfPCell celd020 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["tabla_amortizacion"].ToString(), LetDetalle));
                    celd020.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd020.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd020);

                    PdfPCell celd021 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["tiene_hipoteca"].ToString(), LetDetalle));
                    celd021.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd021.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd021);

                    PdfPCell celd022 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["form_asegurabilidad"].ToString(), LetDetalle));
                    celd022.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd022.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd022);

                    if (sNumeroActa == "MyDev")
                    {
                        PdfPCell celd023 = new PdfPCell(new Phrase(" ", LetDetalle));
                        celd023.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                        celd023.HorizontalAlignment = Element.ALIGN_CENTER;
                        DatDetEn.AddCell(celd023);
                    }
                    else
                    {
                        PdfPCell celd023 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["nombres_duenio_hipoteca"].ToString(), LetDetalle));
                        celd023.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                        celd023.HorizontalAlignment = Element.ALIGN_CENTER;
                        DatDetEn.AddCell(celd023);
                    }

                    PdfPCell celd024 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["descripcion_hipoteca"].ToString(), LetDetalle));
                    celd024.BorderColor = iTextSharp.text.BaseColor.DARK_GRAY;
                    celd024.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatDetEn.AddCell(celd024);
                }

                Doc.Add(DatDetEn);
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir encabezado detalle." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : IMPRIMIR ENCABEZADO DETALLE");
                return;
            }
            #endregion

            #region PDF PIE PAGINA
            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetDetalle = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                //**************DATOS PIE PAGINA************************
                PdfPTable DatPiePagina = new PdfPTable(2);
                DatPiePagina.WidthPercentage = 100;
                DatPiePagina.TotalWidth = page.Width - 90;
                DatPiePagina.LockedWidth = true;
                DatPiePagina.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .3f, .3f };
                DatPiePagina.SetWidths(widthstDatCred);
                DatPiePagina.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("Los documentos antes señalados, son entregados para el custodio y aquellos documentos que se " +
                                                          "encuentran pendientes, me comprometo a la entrega de los mismos a la brevedad posible.", LetDetalle));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                celd01.Colspan = 2;
                DatPiePagina.AddCell(celd01);
                //-----

                //-----
                PdfPCell celd02 = new PdfPCell(new Phrase("\n\n\nENTREGA" + "\n\n\n\n\n" +
                                                          ds.Tables[0].Rows[0]["responsable"].ToString() + "\n" +
                                                          ds.Tables[0].Rows[0]["cargo"].ToString() + "\n" +
                                                          "CREA", LetTitulos));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_CENTER;
                DatPiePagina.AddCell(celd02);

                DataSet dtcodigo_acta = ((new clsInformacion(objGen)).CargarDatosSql("select cp.codigo_ini_act from CRED_PAGARE_CONF_NUM_ACTAS cp " +
                                                                                    " where codigo_rol = 'JEFATURAS' and codigo_estado = 9", out sError)); // 9 devuelto al socio por jefatura
                int sactadev = 0;
                if (dtcodigo_acta.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dtcodigo_acta.Tables[0].Rows.Count; i++)
                    {
                        //if (sNumeroActa == dtcodigo_acta.Tables[0].Rows[0]["codigo_ini_act"].ToString())
                        if (dtcodigo_acta.Tables[0].Rows[i]["codigo_ini_act"].ToString().Equals(sNumeroActa))
                        {
                            sactadev = 1;
                            
                                //dtcodigo_acta.Tables[0].Rows[0]["codigo_ini_act"].ToString().Equals(sNumeroActa)
                        }
                    }
                }
                if (sactadev==1)
                {
                    PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\nRECIBE" + "\n\n\n\n\n" +
                                                              ds.Tables[1].Rows[0]["nombres_socio"].ToString() + "\n\n\n" , LetTitulos));
                    celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                    DatPiePagina.AddCell(celd03);
                }
                else
                {
                    if (sNumeroActa == "TsEnt" || sNumeroActa == "TsEnd" || sNumeroActa == "TsDem")
                    {
                        if (ds.Tables[0].Rows[0]["cod_suc_recibe"].ToString() == "0" )
                        {
                            PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\nRECIBE" + "\n\n\n\n\n" +
                                              ds.Tables[0].Rows[0]["usr_recibe_adm"].ToString().Replace("?", "ú") + "\n" 
                                              +"ASISTENTE DE GERENCIA\n" +
                                              "CREA", LetTitulos));
                            celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                            DatPiePagina.AddCell(celd03);

                        }

                        if (ds.Tables[0].Rows[0]["cod_suc_recibe"].ToString() == "99") //cobranza
                        {
                            PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\nRECIBE" + "\n\n\n\n\n" +
                                              ds.Tables[0].Rows[0]["usr_recibe_cobr"].ToString().Replace("?", "ú") + "\n" 
                                              +"COORDINADOR DE COBRANZAS\n" +
                                              "CREA", LetTitulos));
                            celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                            DatPiePagina.AddCell(celd03);

                        }
                        else
                        {
                            if (ds.Tables[1].Rows[0]["INSTITUCION_ENDOSO"].ToString().Length > 0)
                            {
                                PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\nRECIBE" + "\n\n\n\n\n" +
                                                 ds.Tables[1].Rows[0]["INSTITUCION_ENDOSO"].ToString().Replace("?", "ú") + "\n"
                                                 + "INSTITUCIÓN\n", LetTitulos));
                                                 celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                                 celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                                                 DatPiePagina.AddCell(celd03);

                            }
                            else
                            {
                                PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\nRECIBE" + "\n\n\n\n\n" +
                                                  ds.Tables[0].Rows[0]["usr_recibe_agencia"].ToString().Replace("?", "ú") + "\n"
                                                  + ds.Tables[0].Rows[0]["usr_cargo"].ToString()+"\n" +
                                                  "CREA", LetTitulos));
                                celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                                DatPiePagina.AddCell(celd03);

                            }
                        }
                    }
                    else
                    {

                        PdfPCell celd03 = new PdfPCell(new Phrase("\n\n\nRECIBE" + "\n\n\n\n\n" +
                                        ds.Tables[0].Rows[0]["nombre_recibe"].ToString().Replace("?", "ú") + "\n" +
                                        ds.Tables[0].Rows[0]["cargo_recibe"].ToString() + "\n" +
                                        "CREA", LetTitulos));
                        celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd03.HorizontalAlignment = Element.ALIGN_CENTER;
                        DatPiePagina.AddCell(celd03);
                    }
                }


                Doc.Add(DatPiePagina);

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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir el pie de pagina." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea, "Exception : IMPRIMIR PIE PAGINA");
            }
            #endregion

            Doc.Close();
            string path = fic;

            IframePDF.Attributes["src"] = "../Credito/VisualizarPDF.aspx?RUTA=" + path;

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR RIDE POPUP", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR RIDE POPUP");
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