using AjaxControlToolkit;
using CapaDatosObjetos;
using CapaDeDatosCredito;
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

public partial class Credito_CredBandejaCredVinDirector : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_BAND_VIN_DIR";
    r2d2 r = new r2d2();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;
            btnImprimir.Enabled = false;
            listaCredVinculadosDirec(out mensajeError, out etiqueta);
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
        }
    }

    private void listaCredVinculadosDirec(out string mensajeError, out string etiqueta)
    {
        string sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).listaCredVinculadosDirector(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            if (sError.Length == 0)
            {
                grdDatos.DataSource = ds.Tables[0];
                grdDatos.DataBind();

                /*grdTarjetasVinculadas.DataSource = ds.Tables[0];
                grdTarjetasVinculadas.DataBind();*/
            }
            else
            {
                etiqueta = "ERROR: LISTA";
                mensajeError = sError;
            }

        }
        catch (Exception ex)
        {
            etiqueta = "Exception: LISTA";
            mensajeError = "" + ex;
        }
    }

    private void secuenciaVin(out string secuencia,out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError;

        secuencia = "";
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).secuenciaVinculado(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    secuencia = ds.Tables[0].Rows[0]["secuencia"].ToString();
                }
                else
                {
                    etiqueta = "MENSAJE_BD: SECUENCIA";
                    mensajeError = sError;
                }
            }
            else
            {
                etiqueta = "ERROR: SECUENCIA";
                mensajeError = sError;
            }

        }
        catch (Exception ex)
        {
            etiqueta = "Exception: SECUENCIA";
            mensajeError = "" + ex;
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, mensajeError, etiqueta, secuencia = "";
        DataTable dt = new DataTable();

        try
        {
            dt.Columns.Add("numero_operacion");
            dt.Columns.Add("codigo_socio");
            dt.Columns.Add("tipo_proceso");
            dt.Columns.Add("obs_recomendaciones");
            dt.Columns.Add("estadoBandeja");

            for (int i = 0; i < grdDatos.Rows.Count; i++)
            {
                if (((CheckBox)grdDatos.Rows[i].FindControl("chkSeleccionaGRDTARVIN")).Checked == true)
                {
                    if (((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRDTARVIN")).Text.Trim().Length != 0)
                    {
                        if (((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedValue == "V")
                        {
                            OKMessageBox1.ShowMessage("El estado seleccionado no es valido, por favor seleccione un estado diferenta a VINCULADO. Crédito Nro.: " + ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text);
                            return;
                        }

                        DataRow dw = dt.NewRow();

                        dw["numero_operacion"] = ((Label)grdDatos.Rows[i].FindControl("lblNumCredito")).Text;
                        dw["codigo_socio"] = ((Label)grdDatos.Rows[i].FindControl("lblCodigoSocioGRD")).Text;
                        dw["obs_recomendaciones"] = ((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRDTARVIN")).Text.Trim();
                        dw["tipo_proceso"] = "CR";
                        dw["estadoBandeja"] = ((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedValue;

                        dt.Rows.Add(dw);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones", "TARJETAS CRÉDITO");
                        return;
                    }
                }
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun crédito");
                return;
            }

            secuenciaVin(out secuencia, out mensajeError, out etiqueta);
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

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).guardarProcesosVinculados(((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                            secuencia, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, 
                                                                            ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, 
                                                                            CODIGO_OPCION,dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblSecuencia.Text = secuencia;
                    btnImprimir.Enabled = true;
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

                    listaCredVinculadosDirec(out mensajeError, out etiqueta);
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
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CREDITOS VINCULADOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CREDITOS VINCULADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CREDITOS VINCULADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CREDITOS VINCULADOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CREDITOS VINCULADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CREDITOS VINCULADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSeleccionaGRDTARVIN_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdDatos.Rows.Count; i++)
        {
            if (((CheckBox)grdDatos.Rows[i].FindControl("chkSeleccionaGRDTARVIN")).Checked == true)
            {
                ((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).Enabled = true;
                ((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRDTARVIN")).Enabled = true;
            }
            else
            {
                ((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).Enabled = false;
                ((DropDownList)grdDatos.Rows[i].FindControl("cmbEstado")).SelectedIndex = 0;
                ((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRDTARVIN")).Enabled = false;
                ((TextBox)grdDatos.Rows[i].FindControl("txtObservacionesGRDTARVIN")).Text = "";
            }
        }
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        try
        {
            if (lblSecuencia.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la secuencia de creditos vinculados.");
                return;
            }

            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).listaCreditosVinculadosImp(lblSecuencia.Text,"CR",out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA CREDITOS VINCULADOS IMP.", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA CREDITOS VINCULADOS IMP.");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA CREDITOS VINCULADOS IMP.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA CREDITOS VINCULADOS IMP.");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sIP = DateTime.Now.Ticks.ToString();
            string fics = r.pathTemp + @"temp\OfiDirector_" + sIP + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4);

            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins( 15.0f, 05.0f, 10.0f, 50);
            Doc.SetMargins(40, 30, 60, 30);
            PdfWriter.GetInstance(Doc, new FileStream(fics, FileMode.Create));
            Doc.Open();

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            BaseFont bfTimes = BaseFont.CreateFont(BaseFont.TIMES_ROMAN, BaseFont.CP1252, false);
            Font letraNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL, BaseColor.BLACK);
            Font letraTitDet = FontFactory.GetFont(FontFactory.TIMES, 08, Font.BOLD, BaseColor.BLACK);
            Font letraDet = FontFactory.GetFont(FontFactory.TIMES, 08, Font.NORMAL, BaseColor.BLACK);
            Font letravalorblanco = FontFactory.GetFont(FontFactory.HELVETICA, 09, Font.BOLD, BaseColor.WHITE);

            #region CABECERA
            PdfPTable tcAut = new PdfPTable(1);
            tcAut.WidthPercentage = 100;
            tcAut.TotalWidth = page.Width - 90;
            tcAut.HorizontalAlignment = 0;
            float[] widthstcAut = new float[] { .3f, };
            tcAut.SetWidths(widthstcAut);

            PdfPCell c1 = new PdfPCell(new Phrase("Cuenca, " + DateTime.Now.ToString("dd") + " de " + DateTime.Now.ToString("MMMM") + " de " + DateTime.Now.ToString("yyyy"), letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_RIGHT;
            tcAut.AddCell(c1);

            c1 = new PdfPCell(new Phrase("Economista.", letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            tcAut.AddCell(c1);

            c1 = new PdfPCell(new Phrase("Carlos Tenempaguay", letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            tcAut.AddCell(c1);

            c1 = new PdfPCell(new Phrase("PRESIDENTE CONSEJO DE ADMINISTRACIÓN", letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            tcAut.AddCell(c1);

            c1 = new PdfPCell(new Phrase("COOPERATIVA DE AHORRO Y CRÉDITO " + ((objUsario)Session["usuarios"]).SNomEmp, letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            tcAut.AddCell(c1);

            c1 = new PdfPCell(new Phrase("Presente", letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            tcAut.AddCell(c1);

            c1 = new PdfPCell(new Phrase("\nAsunto: Informes de operaciones de crédito vinculadas para aprobación", letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            tcAut.AddCell(c1);

            c1 = new PdfPCell(new Phrase("\nDe nuestras consideraciones:\n\n" +
                                         "Tengo el agrado de dirigirme a usted para saludarle cordialmente y a su vez para dar a conocer las operaciones de crédito y tarjetas de crédito vinculadas para la correspondiente resolución.\n\n" +
                                         "Para lo cual se adjunta el respectivo listado de operaciones con la correspondiente recomendación por parte de las Direcciones encargadas:", letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tcAut.AddCell(c1);

            Doc.Add(tcAut);
            #endregion

            #region DETALLE
            PdfPTable tabDet = new PdfPTable(5);
            tabDet.WidthPercentage = 100;
            tabDet.TotalWidth = page.Width - 90;
            tabDet.HorizontalAlignment = 0;
            float[] widthstabDet = new float[] { .3f, .1f, .1f, .2f, .2f, };
            tabDet.SpacingBefore = 20;
            tabDet.SetWidths(widthstabDet);

            PdfPCell det1 = new PdfPCell(new Phrase("Nombres del vinculado", letraTitDet));
            det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            det1.HorizontalAlignment = Element.ALIGN_CENTER;
            tabDet.AddCell(det1);

            det1 = new PdfPCell(new Phrase("Numero Operación", letraTitDet));
            det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            det1.HorizontalAlignment = Element.ALIGN_CENTER;
            tabDet.AddCell(det1);

            det1 = new PdfPCell(new Phrase("Monto/Cupo", letraTitDet));
            det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            det1.HorizontalAlignment = Element.ALIGN_CENTER;
            tabDet.AddCell(det1);

            det1 = new PdfPCell(new Phrase("Recomendación", letraTitDet));
            det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            det1.HorizontalAlignment = Element.ALIGN_CENTER;
            tabDet.AddCell(det1);

            det1 = new PdfPCell(new Phrase("Responsable Recomendación", letraTitDet));
            det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            det1.HorizontalAlignment = Element.ALIGN_CENTER;
            tabDet.AddCell(det1);

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                det1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["nombre_socio"].ToString(), letraDet));
                det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                det1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tabDet.AddCell(det1);

                det1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["numero_operacion"].ToString(), letraDet));
                det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                det1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tabDet.AddCell(det1);

                det1 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[0].Rows[i]["cant_soli"].ToString()).ToString("#####0.00"), letraDet));
                det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                det1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tabDet.AddCell(det1);

                det1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["observaciones"].ToString(), letraDet));
                det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                det1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tabDet.AddCell(det1);

                det1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["nombre_usuario"].ToString(), letraDet));
                det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                det1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                tabDet.AddCell(det1);
            }

            Doc.Add(tabDet);
            #endregion

            #region PIE PAGINA
            PdfPTable tabPiePag = new PdfPTable(1);
            tabPiePag.WidthPercentage = 100;
            tabPiePag.TotalWidth = page.Width - 90;
            tabPiePag.HorizontalAlignment = 0;
            float[] widthstabPiePag = new float[] { .3f, };
            tabPiePag.SpacingBefore = 20;
            tabPiePag.SetWidths(widthstabPiePag);

            PdfPCell p1 = new PdfPCell(new Phrase("Sin otro particular por el momento, suscribo.\n\n" +
                                                  "Atentamente,\n\n\n\n" +
                                                  "Mgst. Tatiana Astudillo G.\n" +
                                                  "Director de Negocios\n" +
                                                  "COOPERATIVA DE AHORRO Y CRÉDITO CREA LTDA.", letraNormal));
            p1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            p1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tabPiePag.AddCell(p1);

            Doc.Add(tabPiePag);
            #endregion

            Doc.Close();
            string path = fics;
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CREDITOS VINCULADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR CREDITOS VINCULADOS");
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