using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeValidacion;
using CapaDeDatosAdministracionTarjetas;
using iTextSharp.text.pdf.codec.wmf;

public partial class AdministracionTarjetas_SumDevolucionCintasDestruccion : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ADMIN_DEV_CINT_DES";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            txtfechaDev.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            listaSucursales(out mensajeError, out etiqueta);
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
            else
            {
                ddlSucursales.SelectedValue = ((objUsario)Session["usuarios"]).SCodSuc;
                ddlSucursales_SelectedIndexChanged(null, null);
            }

            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    private void listaSucursales(out string mensajeError, out string etiqueta)
    {
        string sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursales.DataTextField = "descripcion";
                ddlSucursales.DataValueField = "codigo_sucursal";
                ddlSucursales.DataSource = dt.Tables[0];
                ddlSucursales.DataBind();

                ddlSucursales_SelectedIndexChanged(null, null);
            }
            else
            {
                etiqueta = "ERROR: LISTA SUCURSALES";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: LISTA SUCURSALES";
            mensajeError = "" + ex;
        }
    }

    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        txtCodigoSucursal.Text = ddlSucursales.SelectedValue;
        txtStock.Text = "0";
        try
        {
            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).buscaSoliDev("ST", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                          txtCodigoSucursal.Text, "01/01/1900","01/01/1900", out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                        txtStock.Text = ds.Tables[0].Rows[0]["cantidad"].ToString();
                    else
                        txtStock.Text = "0";
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSCAR STOCK", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR STOCK");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR STOCK", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR STOCK");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR STOCK", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR STOCK");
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
        Response.Redirect("AdminDevolucionCintasDestruccion.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPv_Error, sError, outAdmCodigoDev, mensajeError;

        try
        {
            (new clsValidacion()).ValidaFecha("1", txtfechaDev.Text, "", out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHA");
                return;
            }

            if (ddlSucursales.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe código de la sucursal");
                return;
            }

            if (txtNumeroCintasDev.Text.Length != 0)
            {
                if (Convert.ToDecimal(txtNumeroCintasDev.Text) <= 0)
                {
                    OKMessageBox1.ShowMessage("El numero de cintas tiene que ser mayor a cero(0).");
                    return;
                }

                if (Convert.ToDecimal(txtNumeroCintasDev.Text) > Convert.ToDecimal(txtStock.Text))
                {
                    OKMessageBox1.ShowMessage("El numero de cintas a devolver no puede ser mayor al stock.");
                    return;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el número de cintas a devolver.");
                return;
            }

            if (txtObservaciones.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                return;
            }

            if ((new clsAdministracionTarjetas((objGeneral)Session["servidor"])).guardaSolicitudDevolucion("GRABAR", txtfechaDev.Text, ddlSucursales.SelectedValue, txtNumeroCintasDev.Text, txtObservaciones.Text,
                                                                                 "P", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                 ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoDevolucion.Text.Length == 0 ? "-1" : lblCodigoDevolucion.Text, out outAdmCodigoDev, out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    lblCodigoDevolucion.Text = outAdmCodigoDev;
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente");
                    btnGuardar.Enabled = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DEVOLUCIÓN CINTAS", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DEVOLUCIÓN CINTAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DEVOLUCIÓN CINTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DEVOLUCIÓN CINTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DEVOLUCIÓN CINTAS");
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
        lblEtiquetaCodigo.Visible = false;
        txtCodigoBusqueda.Visible = false;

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
        {
            lblEtiquetaCodigo.Visible = true;
            txtCodigoBusqueda.Visible = true;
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

            DataSet ds = (new clsAdministracionTarjetas((objGeneral)Session["servidor"])).buscaSoliDev(rblTipoBusqueda.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                          txtCodigoBusqueda.Text.Length == 0 ? "0" : txtCodigoBusqueda.Text, txtFechaInicial.Text,
                                                                                          txtFechaFinal.Text, out sPV_Error, out sError);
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

    protected void grdSolicitudes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdSolicitudes.Rows.Count; i++)
                    grdSolicitudes.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdSolicitudes.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoDevolucion.Text = ((Label)grdSolicitudes.Rows[rowNum].FindControl("lblCodigoSoliGRDSOLI")).Text;
                txtfechaDev.Text = ((Label)grdSolicitudes.Rows[rowNum].FindControl("lblFechaSoliGRDSOLI")).Text;
                ddlSucursales.SelectedValue = ((Label)grdSolicitudes.Rows[rowNum].FindControl("lblCodigoSucSoliGRDSOLI")).Text;
                ddlSucursales_SelectedIndexChanged(null, null);
                txtNumeroCintasDev.Text = ((Label)grdSolicitudes.Rows[rowNum].FindControl("lblNumeroCintasGRDSOLI")).Text;
                txtObservaciones.Text = ((Label)grdSolicitudes.Rows[rowNum].FindControl("lblObservacionesGRDSOLI")).Text;

                if (((Label)grdSolicitudes.Rows[rowNum].FindControl("lblCodigoEstadoGRDSOLI")).Text == "P")
                    btnGuardar.Enabled = true;
                else
                    btnGuardar.Enabled = false;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SOLICITUD");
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