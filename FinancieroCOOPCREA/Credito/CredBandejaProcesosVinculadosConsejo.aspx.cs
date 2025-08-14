using CapaDatosExtremeMediator.Modelos.Generales;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_CredBandejaProcesosVinculadosConsejo : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_BAND_VIN_OPE";
    r2d2 r = new r2d2();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            TabContainer1.ActiveTabIndex = 0;
            btnImprimir.Enabled = false;
            //btnImprimirVinTarjetas.Enabled = false;

            listaOperacionesVinculados(out mensajeError, out etiqueta);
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

    private void listaOperacionesVinculados(out string mensajeError, out string etiqueta)
    {
        string sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).listaOpeVinculadosConsejo(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdCreditosVinculados.DataSource = ds.Tables[0];
                grdCreditosVinculados.DataBind();

                grdTarjetasVinculadas.DataSource = ds.Tables[1];
                grdTarjetasVinculadas.DataBind();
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

    private void secuenciaVin(out string secuencia, out string mensajeError, out string etiqueta)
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
            dt.Columns.Add("obs_recomendaciones");
            dt.Columns.Add("estadoBandeja");

            for (int i = 0; i < grdCreditosVinculados.Rows.Count; i++)
            {
                if (((CheckBox)grdCreditosVinculados.Rows[i].FindControl("chkSeleccionaGRDTARVIN")).Checked == true)
                {
                    if (((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtRecomendacionesGRDCREDVIN")).Text.Trim().Length != 0)
                    {
                        if (((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).SelectedValue == "0")
                        {
                            OKMessageBox1.ShowMessage("Tiene que seleccionar un estado para procesar la información. Crédito Nro.: " + ((Label)grdCreditosVinculados.Rows[i].FindControl("lblNumeroCreditoGRDVIN")).Text);
                            return;
                        }

                        DataRow dw = dt.NewRow();

                        dw["numero_operacion"] = ((Label)grdCreditosVinculados.Rows[i].FindControl("lblNumeroCreditoGRDVIN")).Text;
                        dw["codigo_socio"] = ((Label)grdCreditosVinculados.Rows[i].FindControl("lblCodigoSocioGRDVIN")).Text;
                        dw["obs_recomendaciones"] = ((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtRecomendacionesGRDCREDVIN")).Text;
                        dw["estadoBandeja"] = ((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).SelectedValue;

                        dt.Rows.Add(dw);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones", "CRÉDITOS");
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

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).guardarVinculadosConsejo(((objUsario)Session["usuarios"]).SCodigoEmp, dt,
                                                                           ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, "CR",
                                                                           secuencia, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, CODIGO_OPCION,
                                                                           out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                    lblSecuencia.Text = secuencia;
                    btnImprimir.Enabled = true;

                    listaOperacionesVinculados(out mensajeError, out etiqueta);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CRÉDITOS VINCULADOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CRÉDITOS VINCULADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CRÉDITOS VINCULADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CRÉDITOS VINCULADOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CRÉDITOS VINCULADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CRÉDITOS VINCULADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        /*string sPv_Error, mensajeError, etiqueta, sError;

        DataTable dt = new DataTable("flujoefectivo");

        try
        {
            dt.Columns.Add("Pn_numero_credito");
            dt.Columns.Add("Pn_estado_cred");

            DataTable dtActCred = new DataTable("ActCred");

            dtActCred.Columns.Add("Pn_Numero_credito");
            dtActCred.Columns.Add("Pv_estado_cred");
            dtActCred.Columns.Add("Pv_observaciones");
            dtActCred.Columns.Add("Pv_estado_nuevo");
            dtActCred.Columns.Add("pd_fecha_tent_liquidacion");

            for (int i = 0; i < grdCreditosVinculados.Rows.Count; i++)
            {
                if (((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString() != "0")
                {
                    DataRow dw = dt.NewRow();
                    dw["Pn_numero_credito"] = ((Label)grdCreditosVinculados.Rows[i].FindControl("lblNumeroCreditoGRDVIN")).Text;
                    dw["Pn_estado_cred"] = ((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();

                    dt.Rows.Add(dw);

                    if (((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).SelectedValue != "R")
                    {
                        DataRow drAC = dtActCred.NewRow();
                        drAC["Pn_Numero_credito"] = ((Label)grdCreditosVinculados.Rows[i].FindControl("lblNumeroCreditoGRDVIN")).Text;
                        drAC["Pv_estado_cred"] = "R";
                        drAC["Pv_observaciones"] = ((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtRecomendacionesGRDCREDVIN")).Text;
                        drAC["Pv_estado_nuevo"] = ((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).SelectedValue.ToString();
                        drAC["pd_fecha_tent_liquidacion"] = System.DateTime.Now.AddDays(1); //((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtFechaTentativaLiquidacionGRDDAT")).Text.Length == 0 ? "01/01/1900" : ((TextBox)grdDatos.Rows[i].FindControl("txtFechaTentativaLiquidacionGRDDAT")).Text;

                        dtActCred.Rows.Add(drAC);
                    }
                }
            }

            if (dtActCred.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun crédito.");
                return;
            }

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_ACTUALIZA_APROBCRED(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                ((objUsario)Session["usuarios"]).SNombreMaquina, dt, dtActCred, out sPv_Error, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPv_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Se Grabo Correctamente");
                        listaOperacionesVinculados(out mensajeError, out etiqueta);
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
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR BANDEJA", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR BANDEJA");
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
                    OKMessageBox1.ShowMessage(sError, "ERROR");
                    return;
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR BANDEJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR BANDEJA");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR BANDEJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR BANDEJA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        */
    }

    protected void grdCreditosVinculados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
    }
    protected void grdTarjetasVinculadas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "procesar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                if (((Label)grdTarjetasVinculadas.Rows[rowNum].FindControl("lblCodigoEstadoGRDTARVIN")).Text != "F")
                {
                    string codigoSocio = ((Label)grdTarjetasVinculadas.Rows[rowNum].FindControl("lblCodigoSocioGRDTARVIN")).Text;
                    string codigoSolicitud = ((Label)grdTarjetasVinculadas.Rows[rowNum].FindControl("lblNumeroSolicitudGRDTARVIN")).Text;

                    string url = "../TarjetasCredito/TCAprobacionTarjetaCredito.aspx?codigoSocio=" + codigoSocio + "&codigoSolicitud=" + codigoSolicitud + "&estadoSolicitud=V" + "&modulo=CO";
                    Iframe2.Attributes["src"] = url;
                    ModalPopupExtenderConozca.OnCancelScript = "Cancelari()";
                    ModalPopupExtenderConozca.OnOkScript = "Cancelari()";
                    ModalPopupExtenderConozca.Show();
                }
                else
                {
                    OKMessageBox1.ShowMessage("La solicitud ya fue procesada.");
                }
            }
            catch (Exception ex)
            {


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR NUMERO DE SOLICITUD TARJETA CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR NUMERO DE SOLICITUD TARJETA CREDITO");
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

    protected void btnConsultas_Click1(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        listaOperacionesVinculados(out mensajeError, out etiqueta);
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

    protected void chkSeleccionaGRDTARVIN_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdCreditosVinculados.Rows.Count; i++)
        {
            if (((CheckBox)grdCreditosVinculados.Rows[i].FindControl("chkSeleccionaGRDTARVIN")).Checked == true)
            {
                ((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).Enabled = true;
                ((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtRecomendacionesGRDCREDVIN")).Enabled = true;
            }
            else
            {
                ((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).Enabled = false;
                ((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).SelectedIndex = 0;
                ((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtRecomendacionesGRDCREDVIN")).Enabled = false;
                ((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtRecomendacionesGRDCREDVIN")).Text = "";
            }
        }
    }

    private void imprimirOficio(string secuencia, string tipoProceso)
    {
        string sPV_Error, sError;

        try
        {
            if (secuencia.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la secuencia de creditos vinculados.");
                return;
            }

            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).listaCreditosVinculadosImp(secuencia, tipoProceso, out sPV_Error, out sError);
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
            string fics = r.pathTemp + @"temp\OfiConsejo_" + sIP + ".pdf";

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

            c1 = new PdfPCell(new Phrase("Patricia Pillacela C.", letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            tcAut.AddCell(c1);

            c1 = new PdfPCell(new Phrase("GERENTE GENERAL", letraNormal));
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

            c1 = new PdfPCell(new Phrase("\nAsunto: Resolución de operaciones de crédito vinculadas", letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_LEFT;
            tcAut.AddCell(c1);

            c1 = new PdfPCell(new Phrase("\nDe nuestras consideraciones:\n\n" +
                                         "Por medio del presente me permito comunicar la resolución de las operaciones de crédito vinculadas, aprobadas por el Consejo de Administración.\n" +
                                         "Se adjunta el respectivo listado de operaciones con la correspondiente resolución:", letraNormal));
            c1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            c1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
            tcAut.AddCell(c1);

            Doc.Add(tcAut);
            #endregion

            #region DETALLE
            PdfPTable tabDet = new PdfPTable(6);
            tabDet.WidthPercentage = 100;
            tabDet.TotalWidth = page.Width - 90;
            tabDet.HorizontalAlignment = 0;
            float[] widthstabDet = new float[] { .3f, .1f, .1f, .2f, .2f, .2f, };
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

            det1 = new PdfPCell(new Phrase("Resolución", letraTitDet));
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

                if (tipoProceso == "CR")
                {
                    det1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["nombre_usu_dir_cred"].ToString(), letraDet));
                    det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    det1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tabDet.AddCell(det1);
                }
                else
                {
                    det1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["nombre_usu_dir_tc"].ToString(), letraDet));
                    det1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    det1.HorizontalAlignment = Element.ALIGN_JUSTIFIED;
                    tabDet.AddCell(det1);
                }

                det1 = new PdfPCell(new Phrase(ds.Tables[0].Rows[i]["estado"].ToString(), letraDet));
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
                                                  "Eco. Patricia Pillacela C.\n" +
                                                  "GERENTE GENERAL\n" +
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

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        imprimirOficio(lblSecuencia.Text, "CR");
    }

    protected void btnGuardarVinTarjetas_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, mensajeError, etiqueta, secuencia = "";
        DataTable dt = new DataTable();

        try
        {
            dt.Columns.Add("numero_operacion");
            dt.Columns.Add("codigo_socio");
            dt.Columns.Add("obs_recomendaciones");
            dt.Columns.Add("estadoBandeja");

            for (int i = 0; i < grdTarjetasVinculadas.Rows.Count; i++)
            {
                if (((CheckBox)grdTarjetasVinculadas.Rows[i].FindControl("chkSeleccionaGRDTC")).Checked == true)
                {
                    if (((TextBox)grdTarjetasVinculadas.Rows[i].FindControl("txtRecomendacionesGRDTC")).Text.Trim().Length != 0)
                    {
                        if (((DropDownList)grdTarjetasVinculadas.Rows[i].FindControl("cmbEstadoGRDTC")).SelectedValue == "0")
                        {
                            OKMessageBox1.ShowMessage("Tiene que seleccionar un estado para procesar la información. Solicitud Nro.: " + ((Label)grdTarjetasVinculadas.Rows[i].FindControl("lblNumeroSolicitudGRDTARVIN")).Text);
                            return;
                        }

                        DataRow dw = dt.NewRow();

                        dw["numero_operacion"] = ((Label)grdTarjetasVinculadas.Rows[i].FindControl("lblNumeroSolicitudGRDTARVIN")).Text;
                        dw["codigo_socio"] = ((Label)grdTarjetasVinculadas.Rows[i].FindControl("lblCodigoSocioGRDTARVIN")).Text;
                        dw["obs_recomendaciones"] = ((TextBox)grdTarjetasVinculadas.Rows[i].FindControl("txtRecomendacionesGRDTC")).Text;
                        dw["estadoBandeja"] = ((DropDownList)grdTarjetasVinculadas.Rows[i].FindControl("cmbEstadoGRDTC")).SelectedValue;

                        dt.Rows.Add(dw);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones", "TARJETAS");
                        return;
                    }
                }
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna tarjeta de crédito");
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

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).guardarVinculadosConsejo(((objUsario)Session["usuarios"]).SCodigoEmp, dt,
                                                                           ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, "TC",
                                                                           secuencia, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina, CODIGO_OPCION,
                                                                           out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");
                    lblSecuenciaVinTC.Text = secuencia;
                    btnImprimirVinTarjetas.Enabled = true;

                    listaOperacionesVinculados(out mensajeError, out etiqueta);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR TARJETAS VINCULADOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR TARJETAS VINCULADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR TARJETAS VINCULADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR TARJETAS VINCULADOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR TARJETAS VINCULADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR TARJETAS VINCULADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void actualizaOpeVinTarjetas(out string mensajeError,out string etiqueta)
    {
        string sPV_Error, sError, secuencia = "";
        DataTable dt = new DataTable();
        
        etiqueta = "";
        mensajeError = "";

        try
        {
            dt.Columns.Add("numero_operacion");
            dt.Columns.Add("codigo_socio");
            
            for (int i = 0; i < grdTarjetasVinculadas.Rows.Count; i++)
            {
                if (((Label)grdTarjetasVinculadas.Rows[i].FindControl("lblCodigoEstadoGRDTARVIN")).Text == "F")
                {
                    DataRow dw = dt.NewRow();

                    dw["numero_operacion"] = ((Label)grdTarjetasVinculadas.Rows[i].FindControl("lblNumeroSolicitudGRDTARVIN")).Text;
                    dw["codigo_socio"] = ((Label)grdTarjetasVinculadas.Rows[i].FindControl("lblCodigoSocioGRDTARVIN")).Text;
                   
                    dt.Rows.Add(dw);
                }
            }

            if (dt.Rows.Count == 0)
            {
                etiqueta = "MENSAJE";
                mensajeError = "No existen registro para realizar la impresión.";
                return;
            }

            secuenciaVin(out secuencia, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
                return;
            
            lblSecuenciaVinTC.Text = secuencia;
            
            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).actualizaVinculadosConsejo(dt, secuencia, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    listaOperacionesVinculados(out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
                        return;
                }
                else
                {
                    etiqueta = "MENSAJE_BD : ACTUALIZA TARJETAS VINCULADOS";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR : ACTUALIZA TARJETAS VINCULADOS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception : ACTUALIZA TARJETAS VINCULADOS";
            mensajeError = "" + ex;
        }
    }

    protected void btnImprimirVinTarjetas_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        actualizaOpeVinTarjetas(out mensajeError, out etiqueta);
        if (mensajeError.Length != 0)
        {
            if (etiqueta == "MENSAJE")
            {
                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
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

        imprimirOficio(lblSecuenciaVinTC.Text, "TC");
    }

    protected void chkSeleccionaGRDTC_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdTarjetasVinculadas.Rows.Count; i++)
        {
            if (((CheckBox)grdTarjetasVinculadas.Rows[i].FindControl("chkSeleccionaGRDTC")).Checked == true)
            {
                ((DropDownList)grdTarjetasVinculadas.Rows[i].FindControl("cmbEstadoGRDTC")).Enabled = true;
                ((TextBox)grdTarjetasVinculadas.Rows[i].FindControl("txtRecomendacionesGRDTC")).Enabled = true;
            }
            else
            {
                ((DropDownList)grdTarjetasVinculadas.Rows[i].FindControl("cmbEstadoGRDTC")).Enabled = false;
                ((DropDownList)grdTarjetasVinculadas.Rows[i].FindControl("cmbEstadoGRDTC")).SelectedIndex = 0;
                ((TextBox)grdTarjetasVinculadas.Rows[i].FindControl("txtRecomendacionesGRDTC")).Enabled = false;
                ((TextBox)grdTarjetasVinculadas.Rows[i].FindControl("txtRecomendacionesGRDTC")).Text = "";
            }
        }
    }
}