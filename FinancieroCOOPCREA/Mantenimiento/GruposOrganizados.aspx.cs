using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDeDatosMantenimiento;
using CapaDatosObjetos;
using System.Data;
using CapaDeValidacion;

public partial class Mantenimiento_GruposOrganizados : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B9_F_PAR09";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            Listado("T", "");
        }
    }

    void Listado(string sTipoConsulta, string sFiltro)
    {
        try
        {
            string sPV_Error;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsMantenimiento((objGeneral)Session["servidor"])).ListaGruposOrganizados(sTipoConsulta, sFiltro, out sPV_Error,out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdGruposOrganizados.DataSource = dt.Tables[0];
                    grdGruposOrganizados.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTADO", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTADO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTADO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarEliminar(string sAccion)
    {
        string sCodigoGrupoOrgOutput, sMensaje, sPVError;
        try
        {
            if ((new clsMantenimiento((objGeneral)Session["servidor"])).GuardarGruposOrganizados(((objUsario)Session["usuarios"]).SCodigoUser,sAccion, ((objUsario)Session["usuarios"]).SCodigoEmp, txtCodGrupoOrganizado.Text,
                                                                        txtNombreGrupoOrganizado.Text, txtDireccion.Text, txtTelefono.Text, txtEmail.Text, txtObservaciones.Text,
                                                                        out sCodigoGrupoOrgOutput, out sMensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if(sAccion=="GRABAR")
                        txtCodGrupoOrganizado.Text = sCodigoGrupoOrgOutput;


                    OKMessageBox1.ShowMessage(sMensaje);
                    Listado("T", "");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR GRUPOS ORGANIZADOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR GRUPOS ORGANIZADOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR GRUPOS ORGANIZADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR GRUPOS ORGANIZADOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR GRUPOS ORGANIZADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR GRUPOS ORGANIZADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Nuevo()
    {
        txtCodGrupoOrganizado.Text = null;
        txtNombreGrupoOrganizado.Text = null;
        txtDireccion.Text = null;
        txtTelefono.Text = null;
        txtEmail.Text = null;
        txtObservaciones.Text = null;
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        if (txtCodGrupoOrganizado.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se ha seleccionado ningun registro para la Eliminación...");
            return;
        }
        GuardarEliminar("ELIMINAR");
        Nuevo();
    }
    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (txtNombreGrupoOrganizado.Text.Length == 0 || txtDireccion.Text.Length == 0 || txtTelefono.Text.Length == 0 || txtEmail.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Completar los Datos...");
            return;
        }
        GuardarEliminar("GRABAR");
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Desea Elminar el Registro Seleccionado?");
    }

    protected void grdGruposOrganizados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdGruposOrganizados.Rows.Count; i++)
                    grdGruposOrganizados.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdGruposOrganizados.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodGrupoOrganizado.Text = ((Label)grdGruposOrganizados.Rows[rowNum].FindControl("lblCodigoGRDGRUPORG")).Text;
                txtNombreGrupoOrganizado.Text = ((Label)grdGruposOrganizados.Rows[rowNum].FindControl("lblNombreGRDGRUPORG")).Text;
                txtDireccion.Text = ((Label)grdGruposOrganizados.Rows[rowNum].FindControl("lblDireccionGRDGRUPORG")).Text;
                txtTelefono.Text = ((Label)grdGruposOrganizados.Rows[rowNum].FindControl("lblTelefonoGRDGRUPORG")).Text;
                txtEmail.Text = ((Label)grdGruposOrganizados.Rows[rowNum].FindControl("lblmailGRDGRUPORG")).Text;
                txtObservaciones.Text = ((Label)grdGruposOrganizados.Rows[rowNum].FindControl("lblObservacionesGRDGRUPORG")).Text;
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        Listado(rblTipoBusqueda.SelectedValue, txtFiltro.Text);
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("GruposOrganizados.aspx");
    }
}