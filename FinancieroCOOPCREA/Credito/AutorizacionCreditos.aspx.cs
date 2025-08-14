using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeDatosSeguridades;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_AutorizacionCreditos : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B17_F_CAJ_AUTORIZA_LIQUIDA_CRE";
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
        }
    }

    public void ListarUsuarios(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).CargarListadoUsuarios(((objUsario)Session["usuarios"]).SCodigoEmp, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlUsuarios.DataValueField = "CODIGO_USUARIO";
                    ddlUsuarios.DataTextField = "NOMBRE_USUARIO";

                    ddlUsuarios.DataSource = dt.Tables[0];
                    ddlUsuarios.DataBind();

                    ddlUsuarios_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA USUARIOS";
                    sMensaje = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA USUARIOS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTAR USUARIOS ";
            sMensaje = "" + ex;
        }
    }

    public void ListarCredAutorizados(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        try
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargarCreditosAutorizados(((objUsario)Session["usuarios"]).SCodigoEmp,txtNumeroCredito.Text, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdAutorizacion.DataSource = dt.Tables[0];
                    grdAutorizacion.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA CREDITOS AUTORIZADOS";
                    sMensaje = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CREDITOS AUTORIZADOS";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTAR CREDITOS AUTORIZADOS ";
            sMensaje = "" + ex;
        }
    }

    void GuardarEliminar()
    {
        string sMensaje, sEtiqueta;
        try
        {
            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GuardarAutorizaiconCredito(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtNumeroCredito.Text, 
                                                                                                      ((objUsario)Session["usuarios"]).SCodigoUser,ddlUsuarios.SelectedValue,
                                                                                                      ddlEstadoCred.SelectedValue,lblAccion.Text,txtObservaciones.Text, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblAccion.Text == "GRABAR")
                    {
                        OKMessageBox1.ShowMessage("La información se ingreso Exitosamente...");
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Registro Eliminado Exitosamente...");
                    }

                    ListarCredAutorizados(out sMensaje, out sEtiqueta);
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
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ELIMINAR AUTORIZACIÓN", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ELIMINAR AUTORIZACIÓN");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ELIMINAR AUTORIZACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ELIMINAR AUTORIZACIÓN");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ELIMINAR AUTORIZACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ELIMINAR AUTORIZACIÓN");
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
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        GuardarEliminar();
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        /*txtNumeroCredito.Text = null;
        txtCodSocio.Text = null;
        txtNomSocio.Text = null;
        txtFecha.Text = null;
        txtObservaciones.Text = null;*/
        ddlUsuarios.SelectedIndex = 0;
        ddlUsuarios_SelectedIndexChanged(null, null);
    }

    protected void cmdBuscaCredito_Click(object sender, EventArgs e)
    {
        try
        {
            string sNotificacion, sEstadoNot, sMensaje, sEtiqueta;
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).CargaP_DATOS_SOCIO(((objUsario)Session["usuarios"]).SCodigoEmp,
                                    txtNumeroCredito.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sNotificacion, out sEstadoNot, out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows.Count != 0)
                {
                    txtFecha.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha"].ToString()).ToString("dd/MM/yyyy");
                    txtCodSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
                    txtNomSocio.Text = dt.Tables[0].Rows[0]["socio"].ToString();
                    txtMontoCredito.Text = dt.Tables[0].Rows[0]["CANT_SOLI"].ToString();

                    ListarCredAutorizados(out sMensaje, out sEtiqueta);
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
                else
                {
                    txtFecha.Text = null;
                    txtCodSocio.Text = null;
                    txtNomSocio.Text = null;
                    txtMontoCredito.Text = null;

                    OKMessageBox1.ShowMessage("No existe ningun crédito con el Número ingresado...");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS CRÉDITO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS CRÉDITO");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS CRÉDITO");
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
        txtCodUsuario.Text = ddlUsuarios.SelectedValue;
    }

    protected void grdAutorizacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdAutorizacion.Rows.Count; i++)
                    grdAutorizacion.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdAutorizacion.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                //txtNumeroCredito.Text= ((Label)grdAutorizacion.Rows[rowNum].FindControl("lblNumCreditoGRDAUTO")).Text;
                ddlUsuarios.SelectedValue = ((Label)grdAutorizacion.Rows[rowNum].FindControl("lblCodUsuarioGRDAUTO")).Text;
                ddlUsuarios_SelectedIndexChanged(null, null);

                SINOMessageBox1.ShowMessage("Esta seguro de ELIMINAR el registro?");
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR AUTORIZACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR AUTORIZACION");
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("AutorizacionCreditos.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (txtNumeroCredito.Text.Length != 0)
        {
            if (txtMontoCredito.Text.Length != 0)
            {
                lblAccion.Text = null;
                lblAccion.Text = "GRABAR";
                GuardarEliminar();
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar el Monto de Credito...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el numero de Credito...");
        }
    }
}