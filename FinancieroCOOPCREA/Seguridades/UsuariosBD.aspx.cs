using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosSeguridades;
using CapaDeValidacion;

public partial class Seguridades_UsuariosBD : System.Web.UI.Page
{
    string sError, sPVError,Mensajes, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "K3_B04";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {            
            ListarUsuariosBD();

            lblCodigoOpcion.Text = "K3_B04";
            lblDescripcionOpcion.Text = "Definición de Usuarios de B.D.";
        }
    }

    public void Auditoria(string sCodOpcion, string sDescripOpcioc, string sAccion)
    {
        try
        {
            if ((new clsAuditoria((objGeneral)Session["servidor"])).GuardarAuditoria(((objUsario)Session["usuarios"]).SCodigoUser, sCodOpcion, sDescripOpcioc,
                                                                                                        sAccion, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : AUDITORIA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : AUDITORIA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : AUDITORIA");
        }
    }

    void ListarUsuariosBD()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarUsuariosBD(out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdUsuariosBD.DataSource = dt.Tables[0];
                    grdUsuariosBD.DataBind();
                }
                else
                {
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
    
    void GuardarEliminarUsuariosBD()
    {
        try
        {
            string sClave = clsEncryptAES.EncryptStringAES(txtClave.Text);

            if ((new clsSeguridad((objGeneral)Session["servidor"])).GuardarUsuariosBD(((objUsario)Session["usuarios"]).SCodigoUser, txtCodUsuarioBD.Text, txtApellidos.Text, txtNombres.Text, sClave, lblAccion.Text, out Mensajes, out sPVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        if (lblAccion.Text == "GRABAR")
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR");
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR");
                        }
                        OKMessageBox1.ShowMessage(Mensajes);
                        ListarUsuariosBD();
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR USUARIOS BD", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR USUARIOS BD");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR USUARIOS BD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR USUARIOS BD");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR USUARIOS BD", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR USUARIOS BD");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINAR USUARIOS BD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINAR USUARIOS BD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        if (txtCodUsuarioBD.Text.Length != 0 && txtApellidos.Text.Length != 0 && txtNombres.Text.Length != 0)
        {
            lblAccion.Text = null;
            lblActivaElimina.Text = null;
            lblAccion.Text = "ELIMINAR";
            GuardarEliminarUsuariosBD();

            btnNuevo_Click(null, null);
        }
        else
        {
            OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro para la Eliminación...");
        }
    }

    protected void grdUsuariosBD_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdUsuariosBD.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            txtCodUsuarioBD.Text = ((Label)grdUsuariosBD.SelectedRow.FindControl("lblCodigoUsuarioGRD")).Text;
            txtApellidos.Text = ((Label)grdUsuariosBD.SelectedRow.FindControl("lblApellidoUsuarioGRD")).Text;
            txtNombres.Text = ((Label)grdUsuariosBD.SelectedRow.FindControl("lblNombreUsuarioGRD")).Text;

            txtClave.Text = "";
            try
            {
                if (((Label)grdUsuariosBD.SelectedRow.FindControl("lblClaveGRD")).Text.Length != 0)
                {
                    txtClave.Text = clsEncryptAES.DecryptStringAES(((Label)grdUsuariosBD.SelectedRow.FindControl("lblClaveGRD")).Text);
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existe la clave por favor actualice la infomación...");

                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de recuperar la clave: " + ""+ex.Message + "<br>" +  
                                          "Puede ser que no exista la clave. Por favor actualice la información... ");
            }

            btnEliminar.Enabled = true;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIOS BD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIOS BD");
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
        txtCodUsuarioBD.Text = null;
        txtApellidos.Text = null;
        txtNombres.Text = null;

        lblAccion.Text = null;
        lblActivaElimina.Text = null;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (txtCodUsuarioBD.Text.Length != 0 && txtApellidos.Text.Length != 0 && txtNombres.Text.Length != 0 && txtClave.Text.Length != 0)
        {
            lblAccion.Text = null;
            lblAccion.Text = "GRABAR";
            GuardarEliminarUsuariosBD();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que llenar Todos los Campos...");
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar el Registro...");
    }
}