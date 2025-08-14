using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosCompras;
using CapaDatosObjetos;
using CapaDeValidacion;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;

public partial class Compras_KardexProveedor : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "M2_KARD_PROV";
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    protected void cmdBuscarProveedor_Click(object sender, EventArgs e)
    {
        if (txtCodigoProveedor.Text.Trim().Length == 0)
            return;
        try
        {
            lblProveedor.Text = null;
            lblCedulaRuc.Text = null;
            lblDireccion.Text = null;
            lblTelefono.Text = null;

            DataSet dti = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProveedor.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                if (dti.Tables[0].Rows.Count != 0)
                {
                    lblProveedor.Text = dti.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
                    lblCedulaRuc.Text = dti.Tables[0].Rows[0]["PROV_NUMERO_IDENTIFICA"].ToString();
                    lblDireccion.Text = dti.Tables[0].Rows[0]["PROV_CALLE_PRINCIPAL"].ToString() + " " + dti.Tables[0].Rows[0]["PROV_CALLE_SECUNDARIA"].ToString();
                    lblTelefono.Text = dti.Tables[0].Rows[0]["PROV_TELEFONOS"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No se ha encontrado ningun proveedor con el Código Ingresado...");
                }
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS DEL PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS DEL PROVEEDOR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch
        {
            lblProveedor.Text = "No Existe el Proveedor";
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("KardexProveedor.aspx");
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtCodigoProveedor.Text.Length == 0 || lblProveedor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que recuperar la información de un Proveedor para Generar el Kardex...");
                return;
            }

            if (grdkardexProveedor.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe el detalle del Kardex...");
                return;
            }


            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\KardexProveedor_" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");


            Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;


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

                Doc.Add(tcab);
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS EMPRESA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

            //*****************DATOS CABECERA**********************
            try
            {
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font letras = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);
                Font letrasSalNumFac = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);

                PdfPTable tcab1 = new PdfPTable(4);
                tcab1.WidthPercentage = 100;
                tcab1.TotalWidth = page.Width - 120;
                tcab1.HorizontalAlignment = 0;
                float[] widthstcab1 = new float[] { .1f, .3f, .2f, .2f };
                tcab1.SetWidths(widthstcab1);
                tcab1.SpacingBefore = 10f;

                PdfPCell celd1 = new PdfPCell(new Phrase("Proveedor: ", Subtitulos));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd1);

                PdfPCell celd2 = new PdfPCell(new Phrase(txtCodigoProveedor.Text + " " + lblProveedor.Text, letras));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd2);

                PdfPCell celd3 = new PdfPCell(new Phrase("C.I./RUC:  ", Subtitulos));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd3);

                PdfPCell celd4 = new PdfPCell(new Phrase(lblCedulaRuc.Text, letras));
                celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd4);

                //------------------------------------------------

                PdfPCell celd5 = new PdfPCell(new Phrase("Dirección: ", Subtitulos));
                celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd5);

                PdfPCell celd6 = new PdfPCell(new Phrase(lblDireccion.Text, letras));
                celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd6);

                PdfPCell celd7 = new PdfPCell(new Phrase("Teléfono: ", Subtitulos));
                celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd7);

                PdfPCell celd8 = new PdfPCell(new Phrase(lblTelefono.Text, letras));
                celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd8);

                //-----------------------------------------------------------------------

                PdfPCell celd9 = new PdfPCell(new Phrase("Fecha Incial: ", Subtitulos));
                celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd9);

                PdfPCell celd10 = new PdfPCell(new Phrase(txtFechaInicial.Text, letras));
                celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd10);

                PdfPCell celd11 = new PdfPCell(new Phrase("Fecha Final: ", Subtitulos));
                celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd11);

                PdfPCell celd12 = new PdfPCell(new Phrase(txtFechaFinal.Text + "\n\n", letras));
                celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd12);

                //-----------------------------------------------------------------------

                PdfPCell celd13 = new PdfPCell(new Phrase("SALDO ANTERIOR: ", Subtitulos));
                celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd13);

                PdfPCell celd14 = new PdfPCell(new Phrase(lblSaldoAnterior.Text, letrasSalNumFac));
                celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd14);

                PdfPCell celd15 = new PdfPCell(new Phrase("Número de Facturas: ", Subtitulos));
                celd15.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd15.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd15);

                PdfPCell celd16 = new PdfPCell(new Phrase(lblNumeroFacturas.Text + "\n\n", letrasSalNumFac));
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_LEFT;
                tcab1.AddCell(celd16);

                Doc.Add(tcab1);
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
            //*****************FIN DATOS CABECERA**********************



            //************************DETALLE ENCABEZADO********************
            try
            {
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tDetPago = new PdfPTable(9);
                tDetPago.WidthPercentage = 100;
                tDetPago.TotalWidth = page.Width - 90;
                tDetPago.HorizontalAlignment = 0;
                float[] widthstDetPago = new float[] { .05f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                tDetPago.SetWidths(widthstDetPago);

                PdfPCell celdDet0 = new PdfPCell(new Phrase("Detalle del Kardex" + "\n", SubtitulosCabDet));
                celdDet0.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet0.HorizontalAlignment = Element.ALIGN_CENTER;
                celdDet0.Colspan = 9;
                tDetPago.AddCell(celdDet0);

                //---------------------------------------------------------

                PdfPCell celdDet00 = new PdfPCell(new Phrase("Suc." + "\n", SubtitulosCabDet));
                celdDet00.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet00.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet00);

                PdfPCell celdDet1 = new PdfPCell(new Phrase("Factura" + "\n", SubtitulosCabDet));
                celdDet1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet1.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet1);

                PdfPCell celdDet2 = new PdfPCell(new Phrase("Comprobante" + "\n", SubtitulosCabDet));
                celdDet2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet2.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet2);

                PdfPCell celdDet3 = new PdfPCell(new Phrase("Fecha" + "\n", SubtitulosCabDet));
                celdDet3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet3.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet3);

                PdfPCell celdDet4 = new PdfPCell(new Phrase("Motivo" + "\n", SubtitulosCabDet));
                celdDet4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet4.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet4);

                PdfPCell celdDet5 = new PdfPCell(new Phrase("Documento" + "\n", SubtitulosCabDet));
                celdDet5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet5.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet5);

                PdfPCell celdDet6 = new PdfPCell(new Phrase("Débito" + "\n", SubtitulosCabDet));
                celdDet6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet6.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet6);

                PdfPCell celdDet7 = new PdfPCell(new Phrase("Crédito" + "\n", SubtitulosCabDet));
                celdDet7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet7.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet7);

                PdfPCell celdDet8 = new PdfPCell(new Phrase("Saldo" + "\n", SubtitulosCabDet));
                celdDet8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celdDet8.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetPago.AddCell(celdDet8);

                Doc.Add(tDetPago);
            }
            catch (Exception ex)
            {
           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE ETIQUETA PAGO PROVEEDORES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE ETIQUETA PAGO PROVEEDORES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************FIN DETALLE ENCABEZADO********************

            PdfPTable tRecuadro = new PdfPTable(1);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, };
            tRecuadro.SetWidths(widthstRecuadro);


            //**********************************INFORMACION DETALLE KARDEX****************************
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);

                PdfPTable tDetInfo = new PdfPTable(9);
                tDetInfo.WidthPercentage = 100;
                tDetInfo.TotalWidth = page.Width - 90;
                tDetInfo.HorizontalAlignment = 0;
                float[] widthstDetInfo = new float[] { .05f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                tDetInfo.SetWidths(widthstDetInfo);

                for (int i = 0; i < grdkardexProveedor.Rows.Count; i++)
                {
                    PdfPCell celd0Det = new PdfPCell(new Phrase(((Label)grdkardexProveedor.Rows[i].FindControl("lblCodigoSucursalGRDDETKARDEX")).Text, LetraContenido));
                    celd0Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd0Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd0Det);

                    PdfPCell celd1Det = new PdfPCell(new Phrase(((Label)grdkardexProveedor.Rows[i].FindControl("lblFacturaGRDDETKARDEX")).Text, LetraContenido));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase(((LinkButton)grdkardexProveedor.Rows[i].FindControl("lnkBtnComprobante")).Text, LetraContenido));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase(((Label)grdkardexProveedor.Rows[i].FindControl("lblFechaGRDDETKARDEX")).Text, LetraContenido));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd3Det);

                    PdfPCell celd4Det = new PdfPCell(new Phrase(((Label)grdkardexProveedor.Rows[i].FindControl("lblMotivoGRDDETKARDEX")).Text, LetraContenido));
                    celd4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd4Det);

                    PdfPCell celd5Det = new PdfPCell(new Phrase(((Label)grdkardexProveedor.Rows[i].FindControl("lblDocumentoGRDDETKARDEX")).Text, LetraContenido));
                    celd5Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInfo.AddCell(celd5Det);

                    PdfPCell celd6Det = new PdfPCell(new Phrase(((Label)grdkardexProveedor.Rows[i].FindControl("lblDebitoGRDDETKARDEX")).Text, LetraContenido));
                    celd6Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd6Det);

                    PdfPCell celd7Det = new PdfPCell(new Phrase(((Label)grdkardexProveedor.Rows[i].FindControl("lblCreditoGRDDETKARDEX")).Text, LetraContenido));
                    celd7Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd7Det);

                    PdfPCell celd8Det = new PdfPCell(new Phrase(((Label)grdkardexProveedor.Rows[i].FindControl("lblSaldoGRDDETKARDEX")).Text, LetraContenido));
                    celd8Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfo.AddCell(celd8Det);
                }

                PdfPCell celda = new PdfPCell((tDetInfo));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);

            }
            catch (Exception ex)
            {
                Doc.Close();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE DATOS PAGO PROVEEDORES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE DATOS PAGO PROVEEDORES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //**********************************FIN INFORMACION DETALLE KARDEX****************************



            //************************************SALDO******************************************
            try
            {
                Font LetraSaldo = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font LetraFecha = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);

                PdfPTable tSaldo = new PdfPTable(1);
                tSaldo.WidthPercentage = 100;
                tSaldo.TotalWidth = page.Width - 120;
                tSaldo.HorizontalAlignment = 0;
                float[] widthstFirmas = new float[] { .2f };
                tSaldo.SetWidths(widthstFirmas);
                tSaldo.SpacingBefore = 10f;

                PdfPCell celdSaldo1 = new PdfPCell(new Phrase("SALDO TOTAL: " + lblSaldoTotal.Text, LetraSaldo));
                celdSaldo1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdSaldo1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tSaldo.AddCell(celdSaldo1);

                Doc.Add(tSaldo);
            }
            catch (Exception ex)
            {
          
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SALDO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SALDO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************************FIN SALDO******************************************



            //************************************FIRMAS******************************************
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                Font LetraFecha = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);

                PdfPTable tFirmas = new PdfPTable(1);
                tFirmas.WidthPercentage = 100;
                tFirmas.TotalWidth = page.Width - 120;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirmas = new float[] { .2f };
                tFirmas.SetWidths(widthstFirmas);
                tFirmas.SpacingBefore = 10f;

                PdfPCell celdFirm1 = new PdfPCell(new Phrase("\n\n\n" + "______________________________________" + "\n\n" + 
                                                                       "Elaborado por: " + ((objUsario)Session["usuarios"]).SNomApe, LetraFirmas));
                celdFirm1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm1.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmas.AddCell(celdFirm1);

                PdfPCell celdFirm2 = new PdfPCell(new Phrase("\n\n" + "Fecha de Impresión: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), LetraFecha));
                celdFirm2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdFirm2.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmas.AddCell(celdFirm2);

                Doc.Add(tFirmas);
            }
            catch (Exception ex)
            {
             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            //************************************FIN FIRMAS******************************************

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
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR KARDEX", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR KARDEX");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sPV_Error;
        try
        {
            if (txtCodigoProveedor.Text.Length == 0 || lblProveedor.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que recuperar la información de un Proveedor para Generar el Kardex...");
                return;
            }

            if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
            {

                string sValidaFecha = new clsValidacion().ValidaFecha("2", txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError);
                if (sMensajeError.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHAS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                if (Convert.ToDateTime(txtFechaInicial.Text) > Convert.ToDateTime(txtFechaFinal.Text))
                {
                    OKMessageBox1.ShowMessage("La Fecha Incial no puede ser mayor a la Fecha Final.");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la Fecha Incial y la Fecha Final...");
                return;
            }


            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).GenerarKardexProveedor(txtCodigoProveedor.Text,txtFechaInicial.Text,txtFechaFinal.Text,((objUsario)Session["usuarios"]).SCodigoUser, 
                                                                                                   ((objUsario)Session["usuarios"]).SCodigoEmp,chkPendientes.Checked ? "S" : "N",out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblSaldoAnterior.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["SALDO_ANTERIOR"].ToString()).ToString("###,##0.00");
                    lblNumeroFacturas.Text = ds.Tables[0].Rows[0]["NUM_FACTURAS"].ToString();
                    lblSaldoTotal.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["SALDO_DEUDA"].ToString()).ToString("###,##0.00");

                    grdkardexProveedor.DataSource = ds.Tables[1];
                    grdkardexProveedor.DataBind();

                    for (int i = 0; i < grdkardexProveedor.Rows.Count; i++)
                    {
                       
                        if (Convert.ToDecimal(((Label)grdkardexProveedor.Rows[i].FindControl("lblTipoGRDDETKARDEX")).Text) == 0)
                        {
                            grdkardexProveedor.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFF99");
                        }
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR KARDEX", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR KARDEX");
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
            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR KARDEX", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR KARDEX");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }
        catch(Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR KARDEX", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR KARDEX");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void grdkardexProveedor_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "comprobante")
        {
            try
            {
                string periodo, sCodSucursal;

                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sAsientoContable = ((LinkButton)row.FindControl("lnkBtnComprobante")).Text;

                if (sAsientoContable != "CONTABILIZADO")
                {
                    if (sAsientoContable != "Sin Conta")
                    {
                        sCodSucursal = ((Label)row.FindControl("lblCodigoSucursalGRDDETKARDEX")).Text;
                        periodo = Convert.ToDateTime(((Label)row.FindControl("lblFechaGRDDETKARDEX")).Text).ToString("yyyy");

                        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTES", "NuevaPestanaContabilidad('" + sAsientoContable + "','" + sCodSucursal + "','" + periodo + "');", true);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No existe el Asiento Contale...");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existe el Asiento Contale...");
                }
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR COMPROBANTE");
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