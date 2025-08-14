using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using CapaDeValidacion;

public partial class Mantenimiento_UsuariosPolizasCambiaTasa : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B25_F_PAR_PERMISOS_CERTDEP";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            Cargar_Usuarios();
            CargarUsuariosPermisos();
        }
    }

    void Cargar_Usuarios()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsInformacion(objGen)).CargarUsuarios(out sError);
            if (sError.Length == 0)
            {
                grdUsuarios.DataSource = dt.Tables[0];
                grdUsuarios.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR USUARIOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void CargarUsuariosPermisos()
    {
        try
        {
            string Mensaje;
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsInformacion(objGen)).CargarUsuariosPermisos("CONSULTAR", ((objUsario)Session["usuarios"]).SCodigoUser, "1", "0", out Mensaje, out sError);
            if (sError.Length == 0)
            {
                grdUsuariosAsignados.DataSource = dt.Tables[0];
                grdUsuariosAsignados.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR USUARIOS PERMISOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR USUARIOS PERMISOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR USUARIOS PERMISOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR USUARIOS PERMISOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void GuardarDatosUsuarios()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            string sMensaje;
            if ((new clsInformacion((objGeneral)Session["servidor"])).GuardarEliminarTasas(lblAccion.Text, objUse.SCodigoUser, objUse.SCodigoEmp, lblCodUsuario.Text,out sMensaje,out sError))
            {
                if (sError.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                    Cargar_Usuarios();
                    CargarUsuariosPermisos();

                    lblCodUsuario.Text = null;
                    lblNombres.Text = null;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS USUARIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS USUARIO");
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS USUARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    //protected void grdUsuarios_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    grdUsuarios.PageIndex = e.NewPageIndex;
    //    Cargar_Usuarios();   
    //}
    protected void grdUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            //lblAccion.Text = null;
            grdUsuarios.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;
            lblCodUsuario.Text = grdUsuarios.SelectedRow.Cells[0].Text;
            lblNombres.Text = grdUsuarios.SelectedRow.Cells[1].Text;

            btnEliminar.Enabled = false;
            btnGuardar.Enabled = true;
        }
        catch(Exception ex) 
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
    
    protected void grdUsuariosAsignados_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdUsuariosAsignados.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodUsuario.Text = ((Label)grdUsuariosAsignados.SelectedRow.FindControl("lblCodigoGRD")).Text;
            lblNombres.Text = ((Label)grdUsuariosAsignados.SelectedRow.FindControl("lblNombresGRD")).Text;

            btnEliminar.Enabled = true;
            btnGuardar.Enabled = false;
        }
        catch (Exception ex)
        {
        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIOS ASIGNADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIOS ASIGNADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (lblCodUsuario.Text.Length != 0 && lblNombres.Text.Length != 0)
        {
            lblAccion.Text = null;
            lblAccion.Text = "GRABAR";

            GuardarDatosUsuarios();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un **USUARIO**...", "ATENCIÓN");
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        if (lblCodUsuario.Text.Length != 0 && lblNombres.Text.Length != 0)
        {
            lblAccion.Text = null;
            lblAccion.Text = "ELIMINAR";

            GuardarDatosUsuarios();

            btnEliminar.Enabled = false;
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un **USUARIO** del Listado de Usuarios Con Permisos...", "ATENCIÓN");
        }
    }
}