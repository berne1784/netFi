using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Neodynamic.SDK.Web;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using System.Net;
using CapaDeDatosCaja;
using System.Diagnostics;
using ClosedXML.Excel;
using Ionic.Zip;
using CapaDeValidacion;

public partial class Caja_ConciliacionCertificados : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CONCILIACION_CERTIFICADOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];

            }
            catch (Exception ex)
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGA");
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
    r2d2 r = new r2d2();
    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb;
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
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(20), pageSize.GetTop(30), cb);
            }
        }

        // write on end of each page
        int cont, suma;

        public override void OnEndPage(PdfWriter writer, Document Doc)
        {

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

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            // add header image; PdfPCell() overload sizes image to fit cell
            //  PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\vimasistem\COOP_CREA_VERSION2\financiero\imagenes\LogoCrea.jpg"), true);
            //PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(@"C:\server\financieroAlterno\imagenes\LogoCrea.jpg"), true);
            //imghead.HorizontalAlignment = Element.ALIGN_RIGHT;
            //imghead.Border = Rectangle.NO_BORDER;
            //head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);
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
    private void ShowPdf(string strS)
    {
        Response.ClearContent();
        Response.ClearHeaders();
        Response.ContentType = "application/pdf";
        Response.AddHeader
        ("Content-Disposition", "attachment; filename=" + strS);
        Response.TransmitFile(strS);
        Response.End();
        Response.WriteFile(strS);
        Response.Flush();
        Response.Clear();

    }
    protected void btnGenerarPDF_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError;
            string sValidaFecha = (new clsValidacion()).ValidaFecha("1", txtFechaInicial.Text, "", out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHAS");
                return;
            }

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\CertAportacion_" + sIP + ".pdf";

            DataSet ds;

            try
            {
                ds = (new clsCaja((objGeneral)Session["servidor"])).CargarDatos_ReconciliacionCertificados(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, txtFechaInicial.Text, txtFechaInicial.Text, out sError);

                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR CONCILIACION CERTIFICADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR CONCILIACION CERTIFICADOS");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR CONCILIACION CERTIFICADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR CONCILIACION CERTIFICADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            clsTexto t = new clsTexto();
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(40f, 30f, 55f, 45f); //derecha
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font letravalor2 = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(1);
            tcab.WidthPercentage = 90;
            tcab.TotalWidth = page.Width - 80;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .2f };
            tcab.SetWidths(widthsCab);



            PdfPCell celd3 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp.ToUpper(), letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_CENTER;
            //celd3.Colspan = 2;
            tcab.AddCell(celd3);

            PdfPCell celd5 = new PdfPCell(new Phrase("CERTIFICADOS DE APORTACION\nCONCILIACION DIARIA", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd5);

            //--------
            PdfPCell celd4 = new PdfPCell(new Phrase("OFICINA: " + ((objUsario)Session["usuarios"]).SNomAge.ToUpper(), letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd4);

            PdfPCell celd6 = new PdfPCell(new Phrase("FECHA: " + txtFechaInicial.Text, letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            tcab.AddCell(celd6);



            Doc.Add(tcab);

            //---------------
            Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
            Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

            PdfPTable tDetTran = new PdfPTable(4);
            tDetTran.WidthPercentage = 90;
            tDetTran.TotalWidth = page.Width - 90;
            tDetTran.HorizontalAlignment = 0;
            float[] widthstDetTran = new float[] { .07f, .4f, .07f, .2f };
            tDetTran.SetWidths(widthstDetTran);
            tDetTran.SpacingBefore = 10f;

            PdfPCell celd1Det = new PdfPCell(new Phrase("Condicion" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            //celd1Det.Colspan = 2;
            tDetTran.AddCell(celd1Det);

            PdfPCell celd2Det = new PdfPCell(new Phrase("Descripción" + "\n", SubtitulosCabDet));
            celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
            //celd2Det.Colspan = 2;
            tDetTran.AddCell(celd2Det);

            PdfPCell celd3Det = new PdfPCell(new Phrase("Numero" + "\n", SubtitulosCabDet));
            celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetTran.AddCell(celd3Det);

            PdfPCell celd3DetB = new PdfPCell(new Phrase("Monto" + "\n", SubtitulosCabDet));
            celd3DetB.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd3DetB.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetTran.AddCell(celd3DetB);

            Doc.Add(tDetTran);

            //----------------------------------------------------




            Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

            PdfPTable tDetConciliacioningre = new PdfPTable(4);
            tDetConciliacioningre.WidthPercentage = 90;
            tDetConciliacioningre.TotalWidth = page.Width - 90;
            tDetConciliacioningre.HorizontalAlignment = 0;
            float[] widthstDetConciliacioningre = new float[] { .07f, .4f, .07f, .2f };
            tDetConciliacioningre.SetWidths(widthstDetConciliacioningre);         
          

            decimal v1 = 0, v2 = 0, ningre = 0, negre = 0, vingre = 0, vegre = 0;
            string signo;
            int aux1 = 0, aux2 = 0, aux4 = 0;
            int sUltReg = ds.Tables[0].Rows.Count;
            string var = "";

            var = ds.Tables[0].Rows[0]["CONDICION"].ToString().Trim();
            Font letracontenido = null;
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                signo = "";
                if (ds.Tables[0].Rows[i]["CONDICION"].ToString().Trim().Length > 0)
                {
                    if (ds.Tables[0].Rows[i]["CONDICION"].ToString().Trim().Substring(0, 6) == "INGRES")//&& (ds.Tables[0].Rows[i]["ORD"].ToString().Trim() == "1"))
                    {
                        signo = "+";
                        letracontenido = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                    }
                    if (ds.Tables[0].Rows[i]["CONDICION"].ToString().Trim().Substring(0, 6) == "EGRESO")// && (ds.Tables[0].Rows[i]["ORD"].ToString().Trim() == "1"))
                    {
                        signo = "-";
                        letracontenido = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    }
                }
                else
                {
                    signo = "";
                    letracontenido = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                }

                if (ds.Tables[0].Rows[i]["CONDICION"].ToString().Trim().Length != 0)
                {
                    if (var == ds.Tables[0].Rows[i]["CONDICION"].ToString().Trim())
                    {
                        if (i > 0)
                        {
                            v1 = v1 + Convert.ToDecimal(ds.Tables[0].Rows[i]["NRO"].ToString().Trim());
                        }
                        v2 = v2 + Convert.ToDecimal(ds.Tables[0].Rows[i]["TRANSA"].ToString().Trim());
                    }
                    else
                    {
                        var = ds.Tables[0].Rows[i]["CONDICION"].ToString().Trim();
                        aux2 = 1;
                    }
                }

                string stipoetiqueta = "";
               
                if (i == 0)
                {
                    stipoetiqueta = "AGENCIA";
                    PdfPCell celBasCreDet = new PdfPCell(new Phrase(stipoetiqueta, letracontenido));
                    celBasCreDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreDet.HorizontalAlignment = Element.ALIGN_LEFT;
                    celBasCreDet.UseVariableBorders = true;
                    celBasCreDet.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celBasCreDet.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celBasCreDet.Colspan = 4;
                    tDetConciliacioningre.AddCell(celBasCreDet);
                    aux4 = 0;
                }


                if (aux2 == 0)
                {

                    PdfPCell celBasCreDet = new PdfPCell(new Phrase(signo, letracontenido));
                    celBasCreDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreDet.HorizontalAlignment = Element.ALIGN_CENTER;
                    celBasCreDet.UseVariableBorders = true;
                    celBasCreDet.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celBasCreDet.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tDetConciliacioningre.AddCell(celBasCreDet);

                    PdfPCell celBasCreDet1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["DESCRIPCION"].ToString().Trim(), letracontenido));
                    celBasCreDet1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreDet1.HorizontalAlignment = Element.ALIGN_LEFT;
                    celBasCreDet1.UseVariableBorders = true;
                    celBasCreDet1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tDetConciliacioningre.AddCell(celBasCreDet1);

                    PdfPCell celBasCreDet2 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[i]["NRO"].ToString().Trim()).ToString("###,##0"), letracontenido));
                    celBasCreDet2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreDet2.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celBasCreDet2.UseVariableBorders = true;
                    celBasCreDet2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tDetConciliacioningre.AddCell(celBasCreDet2);

                    PdfPCell celBasCreDet3 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[i]["TRANSA"].ToString().Trim()).ToString("###,##0.00"), letracontenido));
                    celBasCreDet3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreDet3.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celBasCreDet3.UseVariableBorders = true;
                    celBasCreDet3.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    tDetConciliacioningre.AddCell(celBasCreDet3);
                }
                else
                {
                    PdfPCell celBasCreTot = new PdfPCell(new Phrase("=", letravalor));
                    celBasCreTot.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot.UseVariableBorders = true;
                    celBasCreTot.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetConciliacioningre.AddCell(celBasCreTot);

                    PdfPCell celBasCreTotb = new PdfPCell(new Phrase("", letravalor));
                    celBasCreTotb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTotb.UseVariableBorders = true;
                    celBasCreTotb.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTotb.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTotb.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTotb.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetConciliacioningre.AddCell(celBasCreTotb);

                    PdfPCell celBasCreTota = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0"), letravalor));
                    celBasCreTota.BorderColorTop = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTota.UseVariableBorders = true;
                    celBasCreTota.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTota.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTota.BorderColorBottom = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTota.BorderColorTop = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTota.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetConciliacioningre.AddCell(celBasCreTota);

                    PdfPCell celBasCreTot1 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalor));
                    celBasCreTot1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTot1.UseVariableBorders = true;
                    celBasCreTot1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot1.BorderColorBottom = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTot1.BorderColorTop = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTot1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetConciliacioningre.AddCell(celBasCreTot1);

                    PdfPCell celBasCreTot2 = new PdfPCell(new Phrase("\n", letravalor));
                    celBasCreTot2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot2.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celBasCreTot2.Colspan = 4;
                    celBasCreTot2.UseVariableBorders = true;
                    celBasCreTot2.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;

                    tDetConciliacioningre.AddCell(celBasCreTot2);
                    tDetConciliacioningre.AddCell(celBasCreTot2);

                    if (ds.Tables[0].Rows[i]["CONDICION"].ToString().Trim().Length != 0)
                    {
                        if (Convert.ToInt16(ds.Tables[0].Rows[i]["ORD"].ToString().Trim()) == 0 ||
                            Convert.ToInt16(ds.Tables[0].Rows[i]["ORD"].ToString().Trim()) == 2 ||
                            Convert.ToInt16(ds.Tables[0].Rows[i]["ORD"].ToString().Trim()) == 3)
                        {
                            stipoetiqueta = "AGENCIA";
                        }
                        if (Convert.ToInt16(ds.Tables[0].Rows[i]["ORD"].ToString().Trim()) == 4 ||
                            Convert.ToInt16(ds.Tables[0].Rows[i]["ORD"].ToString().Trim()) == 5)
                        {
                            stipoetiqueta = "OT AGENCIA";
                        }
                        if (Convert.ToInt16(ds.Tables[0].Rows[i]["ORD"].ToString().Trim()) == 6 ||
                            Convert.ToInt16(ds.Tables[0].Rows[i]["ORD"].ToString().Trim()) == 7)
                        {
                            stipoetiqueta = "CAMBIO AGENCIA";
                        }

                        PdfPCell celBasCreDet = new PdfPCell(new Phrase(stipoetiqueta, letracontenido));
                        celBasCreDet.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celBasCreDet.HorizontalAlignment = Element.ALIGN_LEFT;
                        celBasCreDet.UseVariableBorders = true;
                        celBasCreDet.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                        celBasCreDet.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                        celBasCreDet.Colspan = 4;
                        tDetConciliacioningre.AddCell(celBasCreDet);
                    }

                    aux1 = 1;
                    aux2 = 0;
                    v1 = 0;
                    v2 = 0;
                    i--;
                }

                if (ds.Tables[0].Rows.Count - 1 == i)//******SE HACE LA COMPARACION CON EL TOTAL DE LOS REGISTROS PARA ESCRIBIR EL FINAL DEL REPORTE
                {
                    PdfPCell celBasCreTot = new PdfPCell(new Phrase("=", letravalor));
                    celBasCreTot.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot.UseVariableBorders = true;
                    celBasCreTot.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetConciliacioningre.AddCell(celBasCreTot);

                    PdfPCell celBasCreTotb = new PdfPCell(new Phrase("", letravalor));
                    celBasCreTotb.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTotb.UseVariableBorders = true;
                    celBasCreTotb.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTotb.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTotb.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTotb.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetConciliacioningre.AddCell(celBasCreTotb);

                    PdfPCell celBasCreTota = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0"), letravalor));
                    celBasCreTota.BorderColorTop = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTota.UseVariableBorders = true;
                    celBasCreTota.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTota.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTota.BorderColorBottom = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTota.BorderColorTop = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTota.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetConciliacioningre.AddCell(celBasCreTota);

                    PdfPCell celBasCreTot1 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalor));
                    celBasCreTot1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTot1.UseVariableBorders = true;
                    celBasCreTot1.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot1.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot1.BorderColorBottom = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTot1.BorderColorTop = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celBasCreTot1.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetConciliacioningre.AddCell(celBasCreTot1);

                    PdfPCell celBasCreTot2 = new PdfPCell(new Phrase("\n", letravalor));
                    celBasCreTot2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot2.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celBasCreTot2.Colspan = 4;
                    celBasCreTot2.UseVariableBorders = true;
                    celBasCreTot2.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
                    celBasCreTot2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;

                    tDetConciliacioningre.AddCell(celBasCreTot2);
                    tDetConciliacioningre.AddCell(celBasCreTot2);
                }
            }

            decimal resultado = 0;
            for (int p = 0; p < ds.Tables[0].Rows.Count; p++)
            {
                if (ds.Tables[0].Rows[p]["CONDICION"].ToString().Trim().Length > 0)
                {
                    resultado = Convert.ToInt16(ds.Tables[0].Rows[p]["ORD"].ToString().Trim()) % 2;
                    if (resultado == 0)
                    {
                        if (p > 0)
                        {
                            ningre = ningre + Convert.ToDecimal(ds.Tables[0].Rows[p]["NRO"].ToString().Trim());
                        }
                        vingre = vingre + Convert.ToDecimal(ds.Tables[0].Rows[p]["TRANSA"].ToString().Trim());
                    }
                    else
                    {
                        negre = negre + Convert.ToDecimal(ds.Tables[0].Rows[p]["NRO"].ToString().Trim());
                        vegre = vegre + Convert.ToDecimal(ds.Tables[0].Rows[p]["TRANSA"].ToString().Trim());
                    }
                }
            }

            PdfPCell celBasCreFINAL1 = new PdfPCell(new Phrase("", letravalor));
            celBasCreFINAL1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL1.UseVariableBorders = true;
            celBasCreFINAL1.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL1.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL1.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetConciliacioningre.AddCell(celBasCreFINAL1);

            PdfPCell celBasCreFINAL2 = new PdfPCell(new Phrase("SALDO FINAL", letravalor));
            celBasCreFINAL2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL2.UseVariableBorders = true;
            celBasCreFINAL2.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL2.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL2.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL2.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDetConciliacioningre.AddCell(celBasCreFINAL2);

            decimal nresultadototal = 0, vresultadototal = 0;
            nresultadototal = ningre - negre;
            vresultadototal = vingre - vegre;

            PdfPCell celBasCreFINAL3 = new PdfPCell(new Phrase(Convert.ToDecimal(nresultadototal).ToString("###,##0"), letravalor));
            celBasCreFINAL3.BorderColorTop = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celBasCreFINAL3.UseVariableBorders = true;
            celBasCreFINAL3.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL3.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL3.BorderColorBottom = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celBasCreFINAL3.BorderColorTop = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celBasCreFINAL3.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDetConciliacioningre.AddCell(celBasCreFINAL3);

            PdfPCell celBasCreFINAL4 = new PdfPCell(new Phrase(Convert.ToDecimal(vresultadototal).ToString("###,##0.00"), letravalor));
            celBasCreFINAL4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celBasCreFINAL4.UseVariableBorders = true;
            celBasCreFINAL4.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL4.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL4.BorderColorBottom = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celBasCreFINAL4.BorderColorTop = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celBasCreFINAL4.HorizontalAlignment = Element.ALIGN_RIGHT;
            tDetConciliacioningre.AddCell(celBasCreFINAL4);

            PdfPCell celBasCreFINAL5 = new PdfPCell(new Phrase("\n", letravalor));
            celBasCreFINAL5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL5.HorizontalAlignment = Element.ALIGN_RIGHT;
            celBasCreFINAL5.Colspan = 4;
            celBasCreFINAL5.UseVariableBorders = true;
            celBasCreFINAL5.BorderColorTop = iTextSharp.text.BaseColor.WHITE;
            celBasCreFINAL5.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;

            tDetConciliacioningre.AddCell(celBasCreFINAL5);
            tDetConciliacioningre.AddCell(celBasCreFINAL5);


            Doc.Add(tDetConciliacioningre);

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EJECUTAR IMPRESION CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : EJECUTAR IMPRESION CREDITO "+ex.Message);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGenExcel_Click(object sender, EventArgs e)
    {

        string SMS;
        DateTime date;

        // if (txtFechaFinal.Text.Length != 0 && txtFechaInicial.Text.Length != 0)
        if (txtFechaInicial.Text.Length != 0)
        {
            //if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            //System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            //System.Globalization.DateTimeStyles.None, out date))
            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {
                GenerarExcelCertificadosAportacion();

            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial...");
        }

    }


    protected void txtcodsucursal_TextChanged(object sender, EventArgs e)
    {

    }

    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    txtcodsucursal.Text = ddlSucursales.SelectedValue.ToString();
        //}
        //catch (Exception ex)
        //{
        //    OKMessageBox1.ShowMessage("" + ex);
        //}
    }
    void GenerarExcelCertificadosAportacion()
    {
        DataSet ds;
        try
        {
            try
            {
                ds = (new clsCaja((objGeneral)Session["servidor"])).CargarDatos_ReconciliacionCertificados(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, txtFechaInicial.Text, txtFechaInicial.Text, out sError);

                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR CONCILIACION CERTIFICADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR CONCILIACION CERTIFICADOS");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR CONCILIACION CERTIFICADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR CONCILIACION CERTIFICADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }



            try
            {
                /////dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * from temp_s01_v_2", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONCILIACION CERTIFICADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONCILIACION CERTIFICADOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                if (ds.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS EXCEL CONCILIACION CERTIFICADOS");
                    return;
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONCILIACION CERTIFICADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONCILIACION CERTIFICADOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string rutaPrin, archivo;
            rutaPrin = @"C:\ReporteConciliacionCertifcados";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(ds.Tables[0]);
            archivo = subruta + "\\ReporteConciliacionCertifcados.xlsx";
            wbCabecera.SaveAs(subruta + "\\ReporteConciliacionCertifcados.xlsx");

            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\ReporteConciliacionCertifcados.xlsx");
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENRAR ARCHIVO EXCEL CONCILIACION CERTIFICADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENRAR ARCHIVO EXCEL CONCILIACION CERTIFICADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {

    }


}