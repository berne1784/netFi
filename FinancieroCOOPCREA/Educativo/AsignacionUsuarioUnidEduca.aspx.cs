using CapaDatosObjetos;
using CapaDeDatosColegios;
using CapaDeDatosSeguridades;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Educativo_AsignacionUsuarioUnidEduca : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "MAN_USUARIO_EDUCA";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (!IsPostBack)
        {
            ListarUsuarios();
            CargarInstitucionEducativa();
            ListaUsuariosEduca();
        }
    }

    void ListarUsuarios()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListadoUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdUsuarios.DataSource = dt.Tables[0];
                    grdUsuarios.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError);
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR USUARIOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR USUARIOS");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR USUARIOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarInstitucionEducativa()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).ListarInstitucion(((objUsario)Session["usuarios"]).SCodigoUser, out sError);
            ddlInstitucion.DataTextField = "NOMBRE";
            ddlInstitucion.DataValueField = "CODIGO_UNID_EDUCA";
            ddlInstitucion.DataSource = ds.Tables[0];
            ddlInstitucion.DataBind();
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR INSTITUCION EDUCATIVA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR INSTITUCION EDUCATIVA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListaUsuariosEduca()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet ds = (new clsColegios(objGen)).ListaUsuariosUnidEduca(ddlInstitucion.SelectedValue,out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdUsuUnidEduca.DataSource = ds.Tables[0];
                    grdUsuUnidEduca.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA USUARIOS EDUCA.", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA USUARIOS EDUCA.");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA USUARIOS EDUCA.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA USUARIOS EDUCA.");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA USUARIOS EDUCA.", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA USUARIOS EDUCA.");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarUsuariosEduca()
    {
        try
        {
            if ((new clsColegios((objGeneral)Session["servidor"])).MantUsuariosUnidEduca(lblAccion.Text,ddlInstitucion.SelectedValue,lblCodigoUsuario.Text,"N",
                                                                                        out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblAccion.Text == "GRABAR")
                    {
                        ListaUsuariosEduca();
                        lblCodigoUsuario.Text = null;
                        lblNomUsuario.Text = null;
                        omb_NO1ButtonPressed(null, null);
                        OKMessageBox1.ShowMessage("La Información se Ingresos Exitosamente...");
                    }
                    else
                    {
                        ListaUsuariosEduca();
                        lblCodigoUsuario.Text = null;
                        lblNomUsuario.Text = null;
                        omb_NO1ButtonPressed(null, null);
                        OKMessageBox1.ShowMessage("La Información se Elimino Exitosamente...");
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINNAR USUARIOS EDUCA.", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINNAR USUARIOS EDUCA.");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINNAR USUARIOS EDUCA.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINNAR USUARIOS EDUCA.");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINNAR USUARIOS EDUCA.", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINNAR USUARIOS EDUCA.");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdUsuarios.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodigoUsuario.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblCodigoUsuarioGRD")).Text;
            lblNomUsuario.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblNombresUsuarioGRD")).Text;
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs e)
    {
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";

        GuardarUsuariosEduca();
    }
    void omb_NO1ButtonPressed(object sender, EventArgs e)
    {
        lblAccion.Text = null;
        lblCodigoUsuario.Text = null;
        lblNomUsuario.Text = null;
        ddlInstitucion.SelectedIndex = 0;
    }

    protected void ddlInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {
        ListaUsuariosEduca();
    }

    protected void imgBtnNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/Educativo/AsignacionUsuarioUnidEduca.aspx");
    }

    protected void imgBtnGuardar_Click(object sender, ImageClickEventArgs e)
    {
        if (lblCodigoUsuario.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Usuario...");
            return;
        }

        if (ddlInstitucion.SelectedValue.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se ha seleccionado ninguna Unidad Educativa...");
            return;
        }

        lblAccion.Text = null;
        lblAccion.Text = "GRABAR";

        GuardarUsuariosEduca();
    }

    protected void grdUsuUnidEduca_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdUsuUnidEduca.Rows[index];

                for (int i = 0; i < grdUsuUnidEduca.Rows.Count; i++)
                    grdUsuUnidEduca.Rows[i].BackColor = System.Drawing.Color.White;

                grdUsuUnidEduca.Rows[index].BackColor = System.Drawing.Color.Yellow;

                lblCodigoUsuario.Text = ((Label)grdUsuUnidEduca.Rows[index].FindControl("lblUsuCodigoGRDUSUUNIDEDUCA")).Text;
                lblNomUsuario.Text = ((Label)grdUsuUnidEduca.Rows[index].FindControl("lblNomUsuarioGRDUSUUNIDEDUCA")).Text;
                ddlInstitucion.SelectedValue = ((Label)grdUsuUnidEduca.Rows[index].FindControl("lblCodUnidEducaGRDUSUUNIDEDUCA")).Text;
            }
            catch(Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIOS UNID.", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIOS UNID.");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdUsuUnidEduca.Rows[index];

                for (int i = 0; i < grdUsuUnidEduca.Rows.Count; i++)
                    grdUsuUnidEduca.Rows[i].BackColor = System.Drawing.Color.White;

                grdUsuUnidEduca.Rows[index].BackColor = System.Drawing.Color.Red;

                lblCodigoUsuario.Text = ((Label)grdUsuUnidEduca.Rows[index].FindControl("lblUsuCodigoGRDUSUUNIDEDUCA")).Text;
                ddlInstitucion.SelectedValue = ((Label)grdUsuUnidEduca.Rows[index].FindControl("lblCodUnidEducaGRDUSUUNIDEDUCA")).Text;

                SINOMessageBox1.ShowMessage("¿Esta seguro de **ELIMINAR** al usuario?");
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELEC. ELIMINA USUARIOS UNID.", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELEC. ELIMINA USUARIOS UNID.");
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