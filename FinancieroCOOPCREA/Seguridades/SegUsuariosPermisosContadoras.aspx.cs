using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosSeguridades;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Seguridades_SegUsuariosPermisosContadoras : System.Web.UI.Page
{
    string sError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "K_SEG_USU_CONTA";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string etiqueta, mensajeError;

            sucursales(out etiqueta, out mensajeError);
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

            usuariosRegistrados(out etiqueta, out mensajeError);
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

    private void sucursales(out string etiqueta, out string mensajeError)
    {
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

    private void usuarios(string codigoSucursal, out string etiqueta, out string mensajeError)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosAgencia(((objUsario)Session["usuarios"]).SCodigoEmp, codigoSucursal, "F", out sError);
            if (sError.Length == 0)
            {
                ddlUsuarios.DataTextField = "nombres";
                ddlUsuarios.DataValueField = "codigo_usuario";
                ddlUsuarios.DataSource = dt.Tables[1];
                ddlUsuarios.DataBind();

                ddlUsuarios_SelectedIndexChanged(null, null);
            }
            else
            {
                etiqueta = "ERROR: LISTA USUARIOS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: LISTA USUARIOS";
            mensajeError = "" + ex;
        }
    }

    private void usuariosRegistrados(out string etiqueta, out string mensajeError)
    {
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"])).listaUsuContadoras("TOD","-1","",out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdUsuarios.DataSource = ds.Tables[0];
                    grdUsuarios.DataBind();
                }
                else
                {
                    etiqueta = "MENSAJE_BD: LISTA USU. REG. CONTADORAS";
                    mensajeError = sError;
                }
            }
            else
            {
                etiqueta = "ERROR: LISTA USU. REG. CONTADORAS";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: LISTA USU. REG. CONTADORAS";
            mensajeError = "" + ex;
        }
    }

    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        string etiqueta, mensajeError;

        txtCodigoSucursal.Text = ddlSucursales.SelectedValue;

        usuarios(txtCodigoSucursal.Text, out etiqueta, out mensajeError);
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

    protected void ddlUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoUsuario.Text = ddlUsuarios.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SegUsuariosPermisosContadoras.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string outCodigoContadora, sPV_Error, sError, etiqueta, mensajeError;

        try
        {
            if (txtIpContadora.Text.Trim().Length == 0 || ddlUsuarios.SelectedValue.Length == 0 ||
                ddlSucursales.SelectedValue.Length == 0 || ddlEstado.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la infomación.");
                return;
            }

            if ((new clsSeguridad((objGeneral)Session["servidor"])).guardarUsuContadora("GRABAR", txtIpContadora.Text, ddlUsuarios.SelectedValue,
                                                                   ddlSucursales.SelectedValue, ddlEstado.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                   ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                   ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                   lblCodigoRegConta.Text.Length == 0 ? "-1" : lblCodigoRegConta.Text, out outCodigoContadora, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblCodigoRegConta.Text = outCodigoContadora;
                    OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

                    usuariosRegistrados(out etiqueta, out mensajeError);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR INFORMACION", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR INFORMACION");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GIUARDAR INFORMACION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR INFORMACION");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR INFORMACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR INFORMACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdUsuarios.Rows.Count; i++)
                    grdUsuarios.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdUsuarios.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoRegConta.Text = ((Label)grdUsuarios.Rows[rowNum].FindControl("lblCodigoRegistroGRD")).Text;
                txtIpContadora.Text = ((Label)grdUsuarios.Rows[rowNum].FindControl("lblIpContadoraGRD")).Text;
                ddlSucursales.SelectedValue = ((Label)grdUsuarios.Rows[rowNum].FindControl("lblCodigoSucContadoaGRD")).Text;
                ddlSucursales_SelectedIndexChanged(null, null);
                ddlUsuarios.SelectedValue = ((Label)grdUsuarios.Rows[rowNum].FindControl("lblCodigoUsuarioGRD")).Text;
                ddlUsuarios_SelectedIndexChanged(null, null);
                ddlEstado.SelectedValue = ((Label)grdUsuarios.Rows[rowNum].FindControl("lblCodigoEstadoGRD")).Text;

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INFORMACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INFORMACION");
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