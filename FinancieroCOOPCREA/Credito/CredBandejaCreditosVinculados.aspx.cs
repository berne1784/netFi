using CapaDatosExtremeMediator.Modelos;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_CredBandejaCreditosVinculados : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_BAND_VIN_GER";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            TabContainer1.ActiveTabIndex = 0;

            listaCreditosVinculados(out mensajeError, out etiqueta);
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

    private void listaCreditosVinculados(out string mensajeError, out string etiqueta)
    {
        string sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).listaCreditosVinculados(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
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

    protected void btNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("CredBandejaCreditosVinculados.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, mensajeError, etiqueta;
        DataTable dt = new DataTable();

        try
        {
            dt.Columns.Add("numero_operacion");
            dt.Columns.Add("codigo_socio");
            dt.Columns.Add("obs_recomendaciones");
            dt.Columns.Add("estadoBandeja");

            for (int i = 0; i < grdCreditosVinculados.Rows.Count; i++)
            {
                if (((CheckBox)grdCreditosVinculados.Rows[i].FindControl("chkSeleccionaGRDCREDVIN")).Checked == true)
                {
                    if (((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtObservacionesGRDVIN")).Text.Trim().Length != 0)
                    {
                        DataRow dw = dt.NewRow();

                        dw["numero_operacion"] = ((Label)grdCreditosVinculados.Rows[i].FindControl("lblNumeroCreditoGRDVIN")).Text;
                        dw["codigo_socio"] = ((Label)grdCreditosVinculados.Rows[i].FindControl("lblCodigoSocioGRDVIN")).Text;
                        dw["obs_recomendaciones"] = ((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtObservacionesGRDVIN")).Text;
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

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).guardarVinculadosGerente(((objUsario)Session["usuarios"]).SCodigoEmp, dt, "CR",out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

                    listaCreditosVinculados(out mensajeError, out etiqueta);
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
    }

    protected void btnGuardarTarVin_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, mensajeError, etiqueta;
        DataTable dt = new DataTable();

        try
        {
            dt.Columns.Add("numero_operacion");
            dt.Columns.Add("codigo_socio");
            dt.Columns.Add("obs_recomendaciones");
            dt.Columns.Add("estadoBandeja");

            for (int i = 0; i < grdTarjetasVinculadas.Rows.Count; i++)
            {
                if (((CheckBox)grdTarjetasVinculadas.Rows[i].FindControl("chkSeleccionaGRDTARVIN")).Checked == true)
                {
                    if (((TextBox)grdTarjetasVinculadas.Rows[i].FindControl("txtObservacionesGRDTARVIN")).Text.Trim().Length != 0)
                    {
                        DataRow dw = dt.NewRow();

                        dw["numero_operacion"] = ((Label)grdTarjetasVinculadas.Rows[i].FindControl("lblNumeroSolicitudGRDTARVIN")).Text;
                        dw["codigo_socio"] = ((Label)grdTarjetasVinculadas.Rows[i].FindControl("lblCodigoSocioGRDTARVIN")).Text;
                        dw["obs_recomendaciones"] = ((TextBox)grdTarjetasVinculadas.Rows[i].FindControl("txtObservacionesGRDTARVIN")).Text;
                        dw["estadoBandeja"] = ((DropDownList)grdTarjetasVinculadas.Rows[i].FindControl("cmbEstadoVIN")).SelectedValue;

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
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun crédito");
                return;
            }

            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).guardarVinculadosGerente(((objUsario)Session["usuarios"]).SCodigoEmp, dt, "TC",out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

                    listaCreditosVinculados(out mensajeError, out etiqueta);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CRÉDITOS VINCULADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void chkSeleccionaGRDCREDVIN_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdCreditosVinculados.Rows.Count; i++)
        {
            if (((CheckBox)grdCreditosVinculados.Rows[i].FindControl("chkSeleccionaGRDCREDVIN")).Checked == true)
            {
                ((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).Enabled = true;
                ((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtObservacionesGRDVIN")).Enabled = true;
            }
            else
            {
                ((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).Enabled = false;
                ((DropDownList)grdCreditosVinculados.Rows[i].FindControl("cmbEstado")).SelectedIndex = 0;
                ((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtObservacionesGRDVIN")).Enabled = false;
                ((TextBox)grdCreditosVinculados.Rows[i].FindControl("txtObservacionesGRDVIN")).Text = "";
            }
        }
    }

    protected void chkSeleccionaGRDTARVIN_CheckedChanged1(object sender, EventArgs e)
    {
        for (int i = 0; i < grdTarjetasVinculadas.Rows.Count; i++)
        {
            if (((CheckBox)grdTarjetasVinculadas.Rows[i].FindControl("chkSeleccionaGRDTARVIN")).Checked == true)
            {
                ((DropDownList)grdTarjetasVinculadas.Rows[i].FindControl("cmbEstadoVIN")).Enabled = true;
                ((TextBox)grdTarjetasVinculadas.Rows[i].FindControl("txtObservacionesGRDTARVIN")).Enabled = true;
            }
            else
            {
                ((DropDownList)grdTarjetasVinculadas.Rows[i].FindControl("cmbEstadoVIN")).Enabled = false;
                ((DropDownList)grdTarjetasVinculadas.Rows[i].FindControl("cmbEstadoVIN")).SelectedIndex = 0;
                ((TextBox)grdTarjetasVinculadas.Rows[i].FindControl("txtObservacionesGRDTARVIN")).Enabled = false;
                ((TextBox)grdTarjetasVinculadas.Rows[i].FindControl("txtObservacionesGRDTARVIN")).Text = "";
            }
        }
    }
}