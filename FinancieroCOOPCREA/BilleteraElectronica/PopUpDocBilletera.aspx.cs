using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCompras;
using CapaDeDatosCredito;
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

public partial class Billetera_PopUpDocBilletera : System.Web.UI.Page
{
    string sPV_Error, sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    
    string sDiasVista = "";
    const string CODIGO_OPCION = "PopUpDocBilletera";
    string sQrBase64 = "";
    string sNombreInstitucion = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                sQrBase64 = Request.QueryString["sQRbase64"].ToString();
                lblCodigoSocio.Text = Request.QueryString["sCodigoSocio"].ToString();
                sNombreInstitucion = Request.QueryString["sNombreInsti"].ToString();
                sQrBase64 = (string)HttpContext.Current.Session["base64"];

                ImprimeQRPDF();
            }

            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
                return;
            }
            finally
            {
                HttpContext.Current.Session.Remove("base64");
            }
        }
    }


    r2d2 r = new r2d2();
    private byte[] bits;
    private static Phrase FormatHeaderPhrase(string value)
    {
        return new Phrase(value, FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD));
    }
    private void ImprimeQRPDF()
    {
        try
        {
            byte[] qrBytes = Convert.FromBase64String(sQrBase64);
            iTextSharp.text.Image qrImage = iTextSharp.text.Image.GetInstance(qrBytes);

            // Ajustar tamaño de la imagen a 4.5cm x 4.5cm
            float sizeInPoints = 4.5f * 28.35f;  // Convertir cm a puntos
            qrImage.ScaleAbsolute(sizeInPoints, sizeInPoints); 

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\BilleteraQR_" + sIP + ".pdf";
            lblRutasArchivos.Text = fic;
            string qr = base64.Text;

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Esteban Novillo Quinde");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            Doc.SetMargins(45, 40, 30, 18);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;

            Doc.Add(new Paragraph(" "));
            Doc.Add(new Paragraph(" "));
            Doc.Add(new Paragraph(" "));

            //*****************DATOS EMPRESA**********************
            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                PdfPTable tcab = new PdfPTable(1);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase("QR Generado", letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("Código Socio: "+ lblCodigoSocio.Text, TituloNomEmpresa));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_CENTER;
                tcab.AddCell(celd3);

                Doc.Add(tcab);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //*****************FIN DATOS EMPRESA**********************

            //************************INICIO QR *******************
            try
            {
                // Agregar saltos de línea
                for (int i = 0; i < 7; i++)
                {
                    Doc.Add(new Paragraph(" "));
                }

                // Insertar la imagen del QR en el centro del documento
                qrImage.Alignment = iTextSharp.text.Image.ALIGN_CENTER;
                Doc.Add(qrImage);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SUBTITULO 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SUBTITULO 1");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN QR *******************

            //************************INICIO DATOS COMERCIO *******************
            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                PdfPTable tCom = new PdfPTable(1);
                tCom.WidthPercentage = 100;
                tCom.TotalWidth = page.Width - 120;
                tCom.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f };
                tCom.SetWidths(widthstcab);
                tCom.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase(sNombreInstitucion, TituloNomEmpresa));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                tCom.AddCell(celd1);

                Doc.Add(tCom);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN DATOS COMERCIO *******************

            Doc.Close();
            string path = fic;

            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            IframePDF.Attributes["src"] = "../Credito/VisualizaPdfCred.aspx?RUTA=" + path;

        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF QR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF QR");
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