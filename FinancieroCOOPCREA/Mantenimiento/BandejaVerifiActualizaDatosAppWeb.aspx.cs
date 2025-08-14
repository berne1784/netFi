using CapaDatosExtremeMediator.Modelos;
using CapaDatosObjetos;
using CapaDeDatosCompras;
using CapaDeDatosMantenimiento;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Mantenimiento_BandejaVerifiActualizaDatosAppWeb : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BANJ_ACTUALICION_DATOS_APPWEB";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TabContainer1.ActiveTabIndex = 0;

            rblTipoBusqueda_SelectedIndexChanged(null, null);
            rblTipoBusquedaCtaVeri_SelectedIndexChanged(null, null);
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        ddlEstados.SelectedIndex = 0;

        divFechaInicial.Visible = false;
        divFechaFinal.Visible = false;
        divEstados.Visible = false;
        divCanal.Visible = false;

        if (rblTipoBusqueda.SelectedValue == "FE")
        {
            divFechaInicial.Visible = true;
            divFechaFinal.Visible = true;
        }

        if (rblTipoBusqueda.SelectedValue == "ES")
        {
            divFechaInicial.Visible = true;
            divFechaFinal.Visible = true;
            divEstados.Visible = true;
        }
        
        if (rblTipoBusqueda.SelectedValue == "CA")
        {
            divFechaInicial.Visible = true;
            divFechaFinal.Visible = true;
            divCanal.Visible = true;
        }
    }

    protected void btnBuscarCuentas_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        try
        {
            DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).busquedaBanjDatosXVerificar(rblTipoBusqueda.SelectedValue, TxtFechaInicial.Text,
                                                                                  txtFechaFinal.Text, ddlEstados.SelectedValue, ddlCanal.SelectedValue, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCuentasVerificar.DataSource = ds.Tables[0];
                    grdCuentasVerificar.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSQUEDA CUENTAS APERTURAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSQUEDA CUENTAS APERTURAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA CUENTAS APERTURAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA CUENTAS APERTURAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA CUENTAS APERTURAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA CUENTAS APERTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCuentasVerificar_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ingreSocio")
        {
            try
            {
                for (int i = 0; i < grdCuentasVerificar.Rows.Count; i++)
                    grdCuentasVerificar.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());
                grdCuentasVerificar.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INGRESO SOCIOS", "NuevaPestanaIngresoSocios('" + ((Label)grdCuentasVerificar.Rows[numRow].FindControl("lblCodigoSocioGRDVERI")).Text + "');", true);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INGRESO SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INGRESO SOCIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "infoSocio")
        {
            try
            {
                for (int i = 0; i < grdCuentasVerificar.Rows.Count; i++)
                    grdCuentasVerificar.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());
                grdCuentasVerificar.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INFORMACION SOCIOS", "NuevaPestanaInformacionSocios('" + ((Label)grdCuentasVerificar.Rows[numRow].FindControl("lblCodigoSocioGRDVERI")).Text + "');", true);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INFORMACIÓN SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INFORMACIÓN SOCIOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "creaCuentas")
        {
            try
            {
                for (int i = 0; i < grdCuentasVerificar.Rows.Count; i++)
                    grdCuentasVerificar.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());
                grdCuentasVerificar.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                string url = HttpContext.Current.Request.Url.AbsoluteUri;
                string[] urlSplit = url.Split('/');
                string host = HttpContext.Current.Request.Url.Host;
                string sPagPersonas = "/vimacoop/mantenimiento/personas?codigo=";

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "CREACION DE PERSONAS", "NuevaPestanaCreacionPersonas('"+ urlSplit[0] + "//" + urlSplit[2] + "','" + sPagPersonas + "','" +((Label)grdCuentasVerificar.Rows[numRow].FindControl("lblCodigoSocioGRDVERI")).Text + "');", true);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CREACIÓN CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CREACIÓN CUENTAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "observaciones")
        {
            string codigoSocio, codigoProducto, cuenNumeroCuenta, sPV_Error, sError;

            try
            {
                for (int i = 0; i < grdCuentasVerificar.Rows.Count; i++)
                    grdCuentasVerificar.Rows[i].BackColor = System.Drawing.Color.White;

                
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                
                codigoSocio = ((Label)row.FindControl("lblCodigoSocioGRDVERI")).Text;

                DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).observacionesVerifiActDatos(codigoSocio,out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        grdObservaciones.DataSource = ds.Tables[0];
                        grdObservaciones.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSQUEDA OBSERVACIONES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSQUEDA OBSERVACIONES");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA OBSERVACIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA OBSERVACIONES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }


                ModalPopupExtender13.Show();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OBSERVACIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OBSERVACIONES");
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sPVError, sError;
        int aux = 0;
        try
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("CODIGO_SOCIO");
            dt.Columns.Add("CODIGO_PRODUCTO");
            dt.Columns.Add("CUEN_NUMERO_CUENTA");
            dt.Columns.Add("OBSERVACIONES");
            dt.Columns.Add("ESTADO");
            dt.Columns.Add("CANAL");

            for (int i = 0; i < grdCuentasVerificar.Rows.Count; i++)
            {
                if (((CheckBox)grdCuentasVerificar.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    if (((TextBox)grdCuentasVerificar.Rows[i].FindControl("txtObservacionesGRDVERI")).Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones. Código Socio: " + ((Label)grdCuentasVerificar.Rows[i].FindControl("lblCodigoSocioGRDVERI")).Text);
                        return;
                    }

                    DataRow dw = dt.NewRow();

                    dw["CODIGO_SOCIO"] = ((Label)grdCuentasVerificar.Rows[i].FindControl("lblCodigoSocioGRDVERI")).Text;
                    dw["CODIGO_PRODUCTO"] = ((Label)grdCuentasVerificar.Rows[i].FindControl("lblCodigoProductoGRDVERI")).Text;
                    dw["CUEN_NUMERO_CUENTA"] = ((Label)grdCuentasVerificar.Rows[i].FindControl("lblCuentaGRDVERI")).Text;
                    dw["OBSERVACIONES"] = ((TextBox)grdCuentasVerificar.Rows[i].FindControl("txtObservacionesGRDVERI")).Text;
                    dw["ESTADO"] = ((DropDownList)grdCuentasVerificar.Rows[i].FindControl("ddlEstadosGRDVERI")).SelectedValue;
                    dw["CANAL"] = ((Label)grdCuentasVerificar.Rows[i].FindControl("lblCanalGRDVERI")).Text;

                    dt.Rows.Add(dw);

                    aux = aux + 1;
                }
            }

            if (aux == 0)
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun registro.");
                return;
            }

            if ((new clsMantenimiento((objGeneral)Session["servidor"])).guardaVerificacionActFormulario("GRABAR", dt, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardo existosamente");
                    btnBuscarCuentas_Click(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblTipoBusquedaCtaVeri_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtFechaIniVeri.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinVeri.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        divFechaIniBusqueda.Visible = false;
        divFechaFinBusqueda.Visible = false;
        divCanalVerificados.Visible = false;

        if (rblTipoBusquedaCtaVeri.SelectedValue == "FE")
        {
            divFechaIniBusqueda.Visible = true;
            divFechaFinBusqueda.Visible = true;
        }

        if (rblTipoBusquedaCtaVeri.SelectedValue == "CA")
        {
            divFechaIniBusqueda.Visible = true;
            divFechaFinBusqueda.Visible = true;
            divCanalVerificados.Visible = true;
        }

        
    }

    protected void btnBusqueda_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError;

        try
        {
            DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).busquedaBanjDatosVerificados(rblTipoBusquedaCtaVeri.SelectedValue, txtFechaIniVeri.Text,
                                                                                  txtFechaFinVeri.Text, ddlCanalVerificado.SelectedValue, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCuentasVerificadas.DataSource = ds.Tables[0];
                    grdCuentasVerificadas.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSQUEDA CUENTAS VERIFICADAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSQUEDA CUENTAS VERIFICADAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA CUENTAS VERIFICADAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA CUENTAS VERIFICADAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSQUEDA CUENTAS VERIFICADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSQUEDA CUENTAS VERIFICADAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCuentasVerificadas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "observaciones")
        {
            string codigoSocio, codigoProducto, cuenNumeroCuenta, sPV_Error, sError;

            try
            {
                for (int i = 0; i < grdCuentasVerificadas.Rows.Count; i++)
                    grdCuentasVerificadas.Rows[i].BackColor = System.Drawing.Color.White;


                for (int i = 0; i < grdCuentasVerificadas.Rows.Count; i++)
                    grdCuentasVerificadas.Rows[i].BackColor = System.Drawing.Color.White;

                int numRow = int.Parse(e.CommandArgument.ToString());
                grdCuentasVerificadas.Rows[numRow].BackColor = System.Drawing.Color.Yellow;

                codigoSocio = ((Label)grdCuentasVerificadas.Rows[numRow].FindControl("lblCodigoSocioGRDCTA")).Text;


                DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).observacionesVerifiActDatos(codigoSocio, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length == 0)
                    {
                        grdObservaciones.DataSource = ds.Tables[0];
                        grdObservaciones.DataBind();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : BUSQUEDA OBSERVACIONES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSQUEDA OBSERVACIONES");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSQUEDA OBSERVACIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSQUEDA OBSERVACIONES");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }


                ModalPopupExtender13.Show();
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OBSERVACIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OBSERVACIONES");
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

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        int i = int.Parse(txtNumeroRegistro.Text);

        ((TextBox)grdCuentasVerificar.Rows[i].FindControl("txtObservacionesGRDVERI")).Enabled = false;
        ((DropDownList)grdCuentasVerificar.Rows[i].FindControl("ddlEstadosGRDVERI")).Enabled = false;
        ((DropDownList)grdCuentasVerificar.Rows[i].FindControl("ddlEstadosGRDVERI")).SelectedIndex = 0;

        if (((CheckBox)grdCuentasVerificar.Rows[i].FindControl("chkSelecciona")).Checked == true)
        {
            ((TextBox)grdCuentasVerificar.Rows[i].FindControl("txtObservacionesGRDVERI")).Enabled = true;
            ((DropDownList)grdCuentasVerificar.Rows[i].FindControl("ddlEstadosGRDVERI")).Enabled = true;
        }
        
    }

    protected void grdCuentasVerificar_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }
}