using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosSeguridades;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeValidacion;

public partial class Seguridades_UsuariosPermisosCampos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "K16_USU_PERMISOS";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            MaintainScrollPositionOnPostBack = true;

            string sMensaje, sEtiqueta;
            ListarUsuarios(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            ListarOpcionesSistema(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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

    public void ListarUsuarios(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListadoUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, out sError, out PV_Error);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    grdUsuarios.DataSource = dt.Tables[0];
                    grdUsuarios.DataBind();                    
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR USUARIOS";
                    sMensaje = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR USUARIOS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: LISTAR USUARIOS";
            sMensaje = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }

    void ListarOpcionesSistema(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string sPVError;
        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListaOpcionesSistema("", out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdOpciones.DataSource = ds.Tables[0];
                    grdOpciones.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR OPCIONES SISTEMA";
                    sMensaje = sError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR OPCIONES SISTEMA";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTAR OPCIONES SISTEMA";
            sMensaje = "" + ex + "ERROR : " + sError;
        }
    }

    void ListarUsuariosCampos(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = "";
        sEtiqueta = "";
        string sPV_Error;
        try
        {
            DataSet ds = (new clsSeguridad((objGeneral)Session["servidor"])).ListaUsuariosPermisosCampos(lblCodigoUsuario.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdUsuariosPermisos.DataSource = ds.Tables[0];
                    grdUsuariosPermisos.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR OPCIONES USUARIOS CONTROL";
                    sMensaje = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR OPCIONES USUARIOS CONTROL";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTAR OPCIONES USUARIOS CONTROL";
            sMensaje = "" + ex + "ERROR : " + sError;
        }
    }

    public void GuardarEliminar()
    {
        string sMensaje, Pv_Error, sMensajeError, sEtiqueta;
        try
        {
            if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarUsuariosCampos(lblSolicitud.Text, ((objUsario)Session["usuarios"]).SCodigoUser, lblCodigoUsuario.Text, lblCodigoOpcion.Text,
                                                                                         ddlNuevo.SelectedValue, ddlBuscar.SelectedValue, ddlGrabar.SelectedValue,
                                                                                         ddlEliminar.SelectedValue, ddlEditar.SelectedValue, ddlImprimir.SelectedValue,
                                                                                         ddlHabilitar.SelectedValue, ddlCausalVinculacion.SelectedValue,
                                                                                         out sMensaje, out Pv_Error, out sError))
            {
                if (Pv_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                    ListarUsuariosCampos(out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    lblCodigoOpcion.Text = null;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR", Pv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMNIAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMNIAR");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINAR");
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
        lblCodigoOpcion.Text = null;
        ddlGrabar.SelectedIndex = 0;
        ddlEliminar.SelectedIndex = 0;
        ddlNuevo.SelectedIndex = 0;
        ddlImprimir.SelectedIndex = 0;
        ddlEditar.SelectedIndex = 0;
        ddlBuscar.SelectedIndex = 0;
        ddlHabilitar.SelectedIndex = 0;
        ddlCausalVinculacion.SelectedIndex = 0;
    }
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblSolicitud.Text = null;
        lblSolicitud.Text = "ELIMINAR";
        GuardarEliminar();
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        Nuevo();
    }
    protected void grdUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        try
        {
            grdUsuarios.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodigoUsuario.Text = ((Label)grdUsuarios.SelectedRow.FindControl("lblCodigoUsuarioGRD")).Text;

            ListarUsuariosCampos(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdOpciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdOpciones.Rows.Count; i++)
                    grdOpciones.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdOpciones.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoOpcion.Text = ((Label)grdOpciones.Rows[rowNum].FindControl("lblCodOpGRDOP")).Text;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR OPCIONES DEL SISTEMA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR OPCIONES DEL SISTEMA");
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
        if (lblCodigoUsuario.Text.Length != 0)
        {
            if (lblCodigoOpcion.Text.Length != 0)
            {
                lblSolicitud.Text = null;
                lblSolicitud.Text = "GRABAR";
                GuardarEliminar();
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar una de las Opciones para asignar los permisos...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar un Usuario para asignar los permisos...");
        }
    }
    protected void grdUsuariosPermisos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdUsuariosPermisos.Rows.Count; i++)
                    grdUsuariosPermisos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdUsuariosPermisos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoUsuario.Text = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblCodigoUsuarioGRDUSUPERMISOS")).Text;
                lblCodigoOpcion.Text = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblCodigoOpGRDUSUPERMISOS")).Text;
                ddlGrabar.SelectedValue = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblGrabarGRDUSUPERMISOS")).Text;
                ddlEliminar.SelectedValue = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblElimiarGRDUSUPERMISOS")).Text;
                ddlNuevo.SelectedValue = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblNuevoGRDUSUPERMISOS")).Text;
                ddlImprimir.SelectedValue = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblImprimirGRDUSUPERMISOS")).Text;
                ddlEditar.SelectedValue = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblEditarGRDUSUPERMISOS")).Text;
                ddlBuscar.SelectedValue = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblBuscarGRDUSUPERMISOS")).Text;
                ddlHabilitar.SelectedValue = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblHabilitarGRDUSUPERMISOS")).Text;
                ddlCausalVinculacion.SelectedValue = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblModCausalVinGRDUSUPERMISOS")).Text;
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIOS PERMISOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIOS PERMISOS");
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
                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblCodigoUsuario.Text = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblCodigoUsuarioGRDUSUPERMISOS")).Text;
                lblCodigoOpcion.Text = ((Label)grdUsuariosPermisos.Rows[rowNum].FindControl("lblCodigoOpGRDUSUPERMISOS")).Text;

                SINOMessageBox1.ShowMessage("¿Esta seguro de ***ELIMINAR*** el perimiso del usuario?");
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR USUARIOS PERMISOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR USUARIOS PERMISOS");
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


    protected void Button1_Click(object sender, EventArgs e)
    {
        if (txtCodigoUsuarioIni.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Ingresar Codigo de usuario");
            return;
        }
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select  u.usu_apellidos    || ' ' ||USU_NOMBRES  AS NOMBRES  from sifv_usuarios_sistema u WHERE codigo_usuario= " + txtCodigoUsuarioIni.Text, out sError));
            if(sError.Length>0)
            {
                OKMessageBox1.ShowMessage("USUARIO NO ENCONTRADO");
            }
            if (ds.Tables[0].Rows.Count == 0)                
            OKMessageBox1.ShowMessage("USUARIO NO ENCONTRADO");
            else
                txtNombreUsuIni.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString().Trim();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        if (txtCodigoUsuarioFin.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Ingresar Codigo de usuario Destino");
            return;
        }
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet ds = ((new clsInformacion(objGen)).CargarDatosSql("select  u.usu_apellidos    || ' ' ||USU_NOMBRES  AS NOMBRES  from sifv_usuarios_sistema u WHERE codigo_usuario= " + txtCodigoUsuarioFin.Text, out sError));
            if (sError.Length > 0)
            {
                OKMessageBox1.ShowMessage("USUARIO NO ENCONTRADO");
            }
            if (ds.Tables[0].Rows.Count == 0)
                OKMessageBox1.ShowMessage("USUARIO NO ENCONTRADO");
            else
                txtNombreUsuFin.Text = ds.Tables[0].Rows[0]["NOMBRES"].ToString().Trim();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btncopiarpermisos_Click(object sender, EventArgs e)
    {
        if ((txtNombreUsuIni.Text.Length != 0) && (txtNombreUsuFin.Text.Length != 0))
        {
            lblSolicitud.Text = "GRABAR";

            string sMensaje, Pv_Error;
            try
            {
                if ((new clsSeguridad((objGeneral)Session["servidor"])).GrabarCamposCopiar(lblSolicitud.Text, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodigoUsuarioIni.Text, txtCodigoUsuarioFin.Text,
                                                                                             out sMensaje, out Pv_Error, out sError))
                {
                    if (Pv_Error.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensaje);
                        lblCodigoOpcion.Text = null;
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CAMPOS COPIAR", Pv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CAMPOS COPIAR");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CAMPOS COPIAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CAMPOS COPIAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : COPIAR PERMISOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : COPIAR PERMISOS");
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