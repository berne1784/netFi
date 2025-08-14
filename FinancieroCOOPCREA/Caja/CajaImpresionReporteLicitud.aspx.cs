using CapaDatosObjetos;
using CapaDeDatosCaja;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Caja_CajaImpresionReporteLicitud : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CAJA_REP_LICITUD";
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    private void datosLicitud(string tipoBusqueda,out DataSet dsOut, out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError;

        dsOut = null;
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new ClsLicitudFondos((objGeneral)Session["servidor"])).datosImpresionLicitudes(tipoBusqueda, TxtFechaInicial.Text, 
                                                                                 txtFechaFinal.Text, ((objUsario)Session["usuarios"]).SCodSuc, 
                                                                                 ((objUsario)Session["usuarios"]).SCodigoUser, 
                                                                                 out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    dsOut = ds;
                }
                else
                {
                    etiqueta = "MENSAJE_BD: DATOS LICITUD";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR: DATOS LICITUD";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: DATOS LICITUD";
            mensajeError = "" + ex;
        }
    }

    protected void btnVerPantalla_Click(object sender, EventArgs e)
    {
        DataSet ds = new DataSet();
        string mensajeError, etiqueta;

        try
        {
            datosLicitud("TO", out ds, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                grdDatosLicitud.DataSource = ds.Tables[0];
                grdDatosLicitud.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: VER PANTALLA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: VER PANTALLA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnDescargarPDF_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;
        DataSet ds = new DataSet();

        try
        {
            datosLicitud("TO", out ds, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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

            string sIP = DateTime.Now.Ticks.ToString();
            string fic = r.pathTemp + @"temp\ReporteLicitud_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(30.0f, 30.0f, 60f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            //**************DATOS CABECERA************************

            Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
            Font LetNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

            PdfPTable DatCab = new PdfPTable(4);
            DatCab.WidthPercentage = 100;
            DatCab.TotalWidth = page.Width - 90;
            DatCab.LockedWidth = true;
            DatCab.HorizontalAlignment = 0;
            float[] widthstDatCred = new float[] { .07f, .05f, .05f, .1f, };
            DatCab.SetWidths(widthstDatCred);
            DatCab.SpacingBefore = 10f;
            //--

            //--
            PdfPCell celd01 = new PdfPCell(new Phrase("REPORTE LICITUD DE FONDOS", LetTitulos));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_CENTER;
            celd01.Colspan = 4;
            DatCab.AddCell(celd01);
            //--

            //--
            celd01 = new PdfPCell(new Phrase("Fecha de impresión: ", LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            DatCab.AddCell(celd01);

            celd01 = new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            celd01.Colspan = 3;
            DatCab.AddCell(celd01);
            //--

            //--
            celd01 = new PdfPCell(new Phrase("Agencia: ", LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            DatCab.AddCell(celd01);

            celd01 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomSuc, LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            celd01.Colspan = 3;
            DatCab.AddCell(celd01);
            //--

            //--
            celd01 = new PdfPCell(new Phrase("Desde: ", LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            DatCab.AddCell(celd01);
            
            celd01 = new PdfPCell(new Phrase(TxtFechaInicial.Text, LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            DatCab.AddCell(celd01);
            
            celd01 = new PdfPCell(new Phrase(" Hasta: ", LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            DatCab.AddCell(celd01);
            
            celd01 = new PdfPCell(new Phrase(txtFechaFinal.Text, LetNormal));
            celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd01.HorizontalAlignment = Element.ALIGN_LEFT;
            DatCab.AddCell(celd01);

            Doc.Add(DatCab);

            #region DETALLE
            Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
            Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

            PdfPTable tDetCab = new PdfPTable(6);
            tDetCab.WidthPercentage = 100;
            tDetCab.TotalWidth = page.Width - 90;
            tDetCab.HorizontalAlignment = 0;
            float[] widthstDetComp = new float[] { .2f, .2f, .2f, .2f, .2f, .2f, };
            tDetCab.SetWidths(widthstDetComp);
            tDetCab.SpacingBefore = 10f;

            PdfPCell celd1Det = new PdfPCell(new Phrase("Fecha" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Socio" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Valor" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Transacción" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Tipo" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            celd1Det = new PdfPCell(new Phrase("Funcionario" + "\n", SubtitulosCabDet));
            celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
            tDetCab.AddCell(celd1Det);

            Doc.Add(tDetCab);

            Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

            PdfPTable tDetInf = new PdfPTable(6);
            tDetInf.WidthPercentage = 100;
            tDetInf.TotalWidth = page.Width - 90;
            tDetInf.HorizontalAlignment = 0;
            float[] widthstDetInfComp = new float[] { .2f, .2f, .2f, .2f, .2f, .2f };
            tDetInf.SetWidths(widthstDetInfComp);

            PdfPTable tRecuadro = new PdfPTable(1);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f };
            tRecuadro.SetWidths(widthstRecuadro);

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                PdfPCell celd2Det = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[0].Rows[i]["movi_fecha_sistema"].ToString()).ToString("dd/MM/yyyy"), LetraContenido));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInf.AddCell(celd2Det);

                celd2Det = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["nombre_socio"].ToString(), LetraContenido));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInf.AddCell(celd2Det);

                celd2Det = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[i]["valor_transaccion"].ToString()).ToString("######0.00"), LetraContenido));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                tDetInf.AddCell(celd2Det);

                celd2Det = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["descripcion_transaccion"].ToString(), LetraContenido));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInf.AddCell(celd2Det);

                celd2Det = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["tipo"].ToString(), LetraContenido));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInf.AddCell(celd2Det);

                celd2Det = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["nombre_usuario"].ToString(), LetraContenido));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                tDetInf.AddCell(celd2Det);
            }

            PdfPCell celda = new PdfPCell((tDetInf));
            celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celda.HorizontalAlignment = Element.ALIGN_CENTER;
            celda.BorderWidth = 1f;
            tRecuadro.AddCell(celda);

            Doc.Add(tRecuadro);
            #endregion

            #region FIRMA
            Font letraFirma = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

            PdfPTable tFirma = new PdfPTable(1);
            tFirma.WidthPercentage = 100;
            tFirma.TotalWidth = page.Width - 90;
            tFirma.HorizontalAlignment = 0;
            float[] widthstFirma = new float[] { .2f, };
            tFirma.SetWidths(widthstFirma);

            PdfPCell celd3Det = new PdfPCell(new Phrase("\n\n\n\n\n______________________________\nRevisado", letraFirma));
            celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3Det.HorizontalAlignment = Element.ALIGN_LEFT;
            tFirma.AddCell(celd3Det);

            Doc.Add(tFirma);
            #endregion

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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: IMPRIMIR PDF");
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