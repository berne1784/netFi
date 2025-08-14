
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDatosFacturacion;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Globalization;
using Neodynamic.SDK.Web;
using CapaDeDatosCredito;
using CapaDeValidacion;

//20/10/2015
public partial class Credito_Asignacion : System.Web.UI.Page
{
    string sError, Mensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    const string CODIGO_OPCION = "B26_F_CAJ_PERMISOS_50";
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

    /***********************************************************************************
     *************************************CARGA LOS USUARIO*****************************
     ************************************************************************************/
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
    /***************************************************************************************
     ***************************************************************************************/

    void CargarUsuariosPermisos()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsSolicitudCredito(objGen)).CargarUsuariosPermisosDesbloqCred("1",((objUsario)Session["usuarios"]).SCodigoUser, "0", "CONSULTAR", out Mensaje, out sError);
            if (sError.Length == 0)
            {
                grdAsignacion.DataSource = dt.Tables[0];
                grdAsignacion.DataBind();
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
            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardarEliPermisosDesbloqCred(objUse.SCodigoEmp, objUse.SCodigoUser, lblCodUsuario.Text, lblAccion.Text, out sMensaje, out sError))
            {
                if (sError.Length == 0)
                {
                    //OKMessageBox1.ShowMessage(sMensaje);
                    Cargar_Usuarios();
                    CargarUsuariosPermisos();

                    lblCodUsuario.Text = null;
                    lblNombres.Text = null;
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : PERMISOS DESBLOQUEA CREDITO", sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PERMISOS DESBLOQUEA CREDITO");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : PERMISOS DESBLOQUEA CREDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PERMISOS DESBLOQUEA CREDITO");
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PERMISOS DESBLOQUEA CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PERMISOS DESBLOQUEA CREDITO");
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
            lblAccion.Text = null;
            grdUsuarios.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;
            lblCodUsuario.Text = grdUsuarios.SelectedRow.Cells[0].Text;
            lblNombres.Text = grdUsuarios.SelectedRow.Cells[1].Text;

            btnEliminar.Enabled = false;
            btnGuardar.Enabled = true;
        }
        catch (Exception ex)
        {
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdAsignacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdAsignacion.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodUsuario.Text = ((Label)grdAsignacion.SelectedRow.FindControl("lblCodigoGRD")).Text;
            lblNombres.Text = ((Label)grdAsignacion.SelectedRow.FindControl("lblNombresGRD")).Text;

            btnEliminar.Enabled = true;
            btnGuardar.Enabled = false;
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ASIGNACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ASIGNACION");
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