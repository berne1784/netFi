using CapaDatosObjetos;
using CapaDeDatosAdministracionTarjetas;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AdministracionTarjetas_AdminRecepDevCintasDestruccion : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADMIN_RECEP_CINT_DES";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, mensajeError;

        try
        {
            if (rblTipoBusqueda.SelectedValue == "CO")
            {
                if (txtCodigoBusqueda.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el código.");
                    return;
                }
            }

            if (rblTipoBusqueda.SelectedValue == "FE")
            {
                (new clsValidacion()).ValidaFecha("2", txtFechaInicial.Text, txtFechaFinal.Text, out mensajeError);
                if (mensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHAS");
                    return;
                }
            }

            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).ListaSoliDev(rblTipoBusqueda.SelectedValue, txtCodigoBusqueda.Text.Length==0 ? "0" : txtCodigoBusqueda.Text, 
                                                                                          txtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdSolicitudes.DataSource = ds.Tables[0];
                    grdSolicitudes.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR SOLICITUD", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR SOLICITUD");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR SOLICITUD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR SOLICITUD");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SOLICITUD");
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
        txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtCodigoBusqueda.Text = "";
        txtCodigoBusqueda.Enabled = false;

        txtFechaInicial.Enabled = false;
        txtFechaFinal.Enabled = false;
        ImgFecInicial.Visible = false;
        ImgFecFinal.Visible = false;

        if (rblTipoBusqueda.SelectedValue == "FE")
        {
            txtFechaInicial.Enabled = true;
            txtFechaFinal.Enabled = true;
            ImgFecInicial.Visible = true;
            ImgFecFinal.Visible = true;
        }

        if (rblTipoBusqueda.SelectedValue == "CO")
            txtCodigoBusqueda.Enabled = true;
    }

    protected void grdSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sPv_Error, sError, outAdmCodigoDev, fecha, sucursalDev, numeroCintas, observaciones, codigoDevolucion, estado;

        if (e.CommandName == "guardar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());

            try
            {
                if (((TextBox)grdSolicitudes.Rows[rowNum].FindControl("txtObservacionesGRDSOLI")).Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                    return;
                }

                if (((DropDownList)grdSolicitudes.Rows[rowNum].FindControl("ddlEstadosGRDSOLI")).SelectedValue.Length != 0)
                {
                    if (((DropDownList)grdSolicitudes.Rows[rowNum].FindControl("ddlEstadosGRDSOLI")).SelectedValue == "0")
                    {
                        OKMessageBox1.ShowMessage("Tiene que seleccionar un estado");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existe el código del estado");
                    return;
                }

                fecha = ((Label)grdSolicitudes.Rows[rowNum].FindControl("lblFechaSoliGRDSOLI")).Text;
                sucursalDev = ((Label)grdSolicitudes.Rows[rowNum].FindControl("lblCodigoSucSoliGRDSOLI")).Text;
                numeroCintas = ((Label)grdSolicitudes.Rows[rowNum].FindControl("lblNumeroCintasGRDSOLI")).Text;
                observaciones = ((TextBox)grdSolicitudes.Rows[rowNum].FindControl("txtObservacionesGRDSOLI")).Text;
                codigoDevolucion = ((Label)grdSolicitudes.Rows[rowNum].FindControl("lblCodigoSoliGRDSOLI")).Text;
                estado = ((DropDownList)grdSolicitudes.Rows[rowNum].FindControl("ddlEstadosGRDSOLI")).SelectedValue;

                if ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).guardaSolicitudDevolucion("RECEPCION", fecha, sucursalDev, numeroCintas, observaciones,
                                                                                     estado, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge, 
                                                                                     ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                     ((objUsario)Session["usuarios"]).SNombreMaquina, codigoDevolucion, out outAdmCodigoDev, out sPv_Error, out sError))
                {
                    if (sPv_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La información se guardo exitosamente");
                        btnBuscar_Click(null, null);
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : RECEPCIÓN DEVOLUCIÓN CINTAS", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : RECEPCIÓN DEVOLUCIÓN CINTAS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECEPCIÓN DEVOLUCIÓN CINTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DEVOLUCIÓN CINTAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECEPCIÓN DEVOLUCIÓN CINTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECEPCIÓN DEVOLUCIÓN CINTAS");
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